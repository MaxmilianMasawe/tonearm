// Tonearm audio engine.
//
//   decode thread --(source FIFO, ~3 s)--> DSP thread --(ring, ~170 ms)--> device callback
//
// Speed and pitch are independent. At 100 % / 100 % samples pass through untouched;
// otherwise Rubber Band (R3 "finer" engine) does the stretching.
#include <algorithm>
#include <atomic>
#include <chrono>
#include <cmath>
#include <condition_variable>
#include <cstring>
#include <deque>
#include <map>
#include <memory>
#include <mutex>
#include <string>
#include <thread>
#include <vector>

#define WIN32_LEAN_AND_MEAN
#ifndef NOMINMAX
#define NOMINMAX
#endif
#include <windows.h>
#include <mmdeviceapi.h>
#include <csignal>
#include <exception>

extern "C" {
#include <libavcodec/avcodec.h>
#include <libavformat/avformat.h>
#include <libavutil/channel_layout.h>
#include <libavutil/opt.h>
#include <libswresample/swresample.h>
}

#define MA_NO_DECODING
#define MA_NO_ENCODING
#define MA_NO_GENERATION
#define MA_NO_ENGINE
#define MA_NO_NODE_GRAPH
#define MA_NO_RESOURCE_MANAGER
#include "vendor/miniaudio/miniaudio.h"
#include "vendor/rubberband/rubberband/RubberBandStretcher.h"

#define API extern "C" __declspec(dllexport)

using RubberBand::RubberBandStretcher;

namespace {

constexpr double kMinRatio = 0.10, kMaxRatio = 4.0;

// ───────────────────────── Decoder ─────────────────────────

struct Decoder {
    AVFormatContext *fmt = nullptr;
    AVCodecContext *cc = nullptr;
    SwrContext *swr = nullptr;
    AVPacket *pkt = nullptr;
    AVFrame *frame = nullptr;
    int stream = -1;
    int outRate = 0;
    double duration = 0;
    double startTime = 0;
    int64_t pos = 0;           // position (in output-rate frames) of the next frame returned
    bool draining = false, finished = false;
    bool resync = false;       // after a seek: take position from the next timestamp
    int64_t discardUntil = -1; // after a seek: drop everything before this frame
    std::string path;

    int inRate = 0, inFmt = -1;
    AVChannelLayout inLayout{};

    ~Decoder() { close(); }

    void close() {
        if (swr) swr_free(&swr);
        if (cc) avcodec_free_context(&cc);
        if (fmt) avformat_close_input(&fmt);
        if (pkt) av_packet_free(&pkt);
        if (frame) av_frame_free(&frame);
        av_channel_layout_uninit(&inLayout);
        inFmt = -1;
    }

    bool open(const std::string &p, int rate, std::string &err) {
        close();
        path = p;
        int r = avformat_open_input(&fmt, p.c_str(), nullptr, nullptr);
        if (r < 0) { err = "Can't open this file: " + msg(r); return false; }
        r = avformat_find_stream_info(fmt, nullptr);
        if (r < 0) { err = "Can't read this file: " + msg(r); return false; }
        const AVCodec *codec = nullptr;
        stream = av_find_best_stream(fmt, AVMEDIA_TYPE_AUDIO, -1, -1, &codec, 0);
        if (stream < 0 || !codec) { err = "No playable audio in this file"; return false; }
        for (unsigned i = 0; i < fmt->nb_streams; i++)
            if ((int)i != stream) fmt->streams[i]->discard = AVDISCARD_ALL;
        AVStream *st = fmt->streams[stream];
        cc = avcodec_alloc_context3(codec);
        avcodec_parameters_to_context(cc, st->codecpar);
        cc->pkt_timebase = st->time_base;
        r = avcodec_open2(cc, codec, nullptr);
        if (r < 0) { err = "Can't decode this file: " + msg(r); return false; }
        outRate = rate > 0 ? rate : cc->sample_rate;
        if (outRate <= 0) { err = "Unknown sample rate"; return false; }
        duration = durationOf(fmt, st);
        if (st->start_time != AV_NOPTS_VALUE) startTime = st->start_time * av_q2d(st->time_base);
        else startTime = 0;
        pkt = av_packet_alloc();
        frame = av_frame_alloc();
        pos = 0; draining = finished = false; resync = false; discardUntil = -1;
        return true;
    }

    static double durationOf(AVFormatContext *f, AVStream *st) {
        if (st->duration > 0 && st->duration != AV_NOPTS_VALUE) return st->duration * av_q2d(st->time_base);
        if (f->duration > 0 && f->duration != AV_NOPTS_VALUE) return f->duration / (double)AV_TIME_BASE;
        return 0;
    }

    static std::string msg(int e) { char b[128]; av_strerror(e, b, sizeof b); return b; }

    bool ensureSwr() {
        int rate = frame->sample_rate > 0 ? frame->sample_rate : cc->sample_rate;
        if (swr && rate == inRate && frame->format == inFmt &&
            av_channel_layout_compare(&inLayout, &frame->ch_layout) == 0) return true;
        if (swr) swr_free(&swr);
        inRate = rate; inFmt = frame->format;
        av_channel_layout_uninit(&inLayout);
        av_channel_layout_copy(&inLayout, &frame->ch_layout);
        AVChannelLayout src{};
        if (frame->ch_layout.order == AV_CHANNEL_ORDER_UNSPEC)
            av_channel_layout_default(&src, frame->ch_layout.nb_channels);
        else av_channel_layout_copy(&src, &frame->ch_layout);
        AVChannelLayout st = AV_CHANNEL_LAYOUT_STEREO;
        int r = swr_alloc_set_opts2(&swr, &st, AV_SAMPLE_FMT_FLT, outRate, &src,
                                    (AVSampleFormat)frame->format, rate, 0, nullptr);
        av_channel_layout_uninit(&src);
        if (r < 0 || !swr) return false;
        if (rate != outRate) { av_opt_set_int(swr, "filter_size", 64, 0); av_opt_set_double(swr, "cutoff", 0.97, 0); }
        if (swr_init(swr) >= 0) return true;
        swr_free(&swr); // a half-made converter must not be used for the next frame
        return false;
    }

    // Appends interleaved stereo to `out`. Returns frames appended; 0 with finished=true at the end.
    int read(std::vector<float> &out) {
        size_t before = out.size();
        while (!finished && out.size() == before) {
            int r = avcodec_receive_frame(cc, frame);
            if (r == 0) {
                if (ensureSwr()) convert(out);
                av_frame_unref(frame);
                continue;
            }
            if (r == AVERROR_EOF) { flushSwr(out); finished = true; break; }
            if (r != AVERROR(EAGAIN)) { finished = true; break; }
            if (draining) { finished = true; break; }
            r = av_read_frame(fmt, pkt);
            if (r < 0) { draining = true; avcodec_send_packet(cc, nullptr); continue; }
            if (pkt->stream_index == stream) avcodec_send_packet(cc, pkt); // damaged packets are skipped
            av_packet_unref(pkt);
        }
        return (int)((out.size() - before) / 2);
    }

    void convert(std::vector<float> &out) {
        if (resync) {
            int64_t ts = frame->best_effort_timestamp;
            if (ts != AV_NOPTS_VALUE) {
                double t = ts * av_q2d(fmt->streams[stream]->time_base) - startTime;
                pos = std::max<int64_t>(0, llround(t * outRate));
            }
            resync = false;
        }
        int cap = swr_get_out_samples(swr, frame->nb_samples);
        if (cap <= 0) return;
        size_t base = out.size();
        out.resize(base + (size_t)cap * 2);
        uint8_t *o[1] = {(uint8_t *)(out.data() + base)};
        int n = swr_convert(swr, o, cap, (const uint8_t **)frame->extended_data, frame->nb_samples);
        out.resize(base + (size_t)std::max(n, 0) * 2);
        trim(out, base, std::max(n, 0));
    }

    void flushSwr(std::vector<float> &out) {
        if (!swr) return;
        int cap = swr_get_out_samples(swr, 0);
        if (cap <= 0) return;
        size_t base = out.size();
        out.resize(base + (size_t)cap * 2);
        uint8_t *o[1] = {(uint8_t *)(out.data() + base)};
        int n = swr_convert(swr, o, cap, nullptr, 0);
        out.resize(base + (size_t)std::max(n, 0) * 2);
        trim(out, base, std::max(n, 0));
    }

    void trim(std::vector<float> &out, size_t base, int n) {
        int64_t start = pos;
        pos += n;
        if (discardUntil < 0) return;
        if (pos <= discardUntil) { out.resize(base); return; }
        int64_t drop = std::max<int64_t>(0, discardUntil - start);
        out.erase(out.begin() + base, out.begin() + base + drop * 2);
        discardUntil = -1;
    }

    bool seek(double sec) {
        sec = std::max(0.0, sec);
        int64_t target = llround(sec * outRate);
        AVStream *st = fmt->streams[stream];
        double to = std::max(0.0, sec - 0.15) + startTime; // small run-up so codecs settle
        int64_t ts = llround(to / av_q2d(st->time_base));
        int r = av_seek_frame(fmt, stream, ts, AVSEEK_FLAG_BACKWARD);
        if (r < 0) {
            // Not seekable: start over and skip forward.
            std::string e, p = path; int rate = outRate;
            if (!open(p, rate, e)) return false;
        } else {
            avcodec_flush_buffers(cc);
            if (swr) swr_free(&swr);
            inFmt = -1;
            resync = true;
        }
        draining = finished = false;
        discardUntil = target;
        return true;
    }
};

// ───────────────────────── Engine ─────────────────────────

// Hears from Windows that the default output changed. It only raises a flag: the DSP thread is the one
// place that opens, starts and closes the device while playing. (miniaudio's own re-routing swaps the
// stream from Windows' thread, and crashes when the device is restarted at the same moment.)
struct OutputWatch : IMMNotificationClient {
    std::atomic<bool> changed{false};
    IMMDeviceEnumerator *list = nullptr;

    void start() {
        if (FAILED(CoCreateInstance(__uuidof(MMDeviceEnumerator), nullptr, CLSCTX_ALL, __uuidof(IMMDeviceEnumerator), (void **)&list))) { list = nullptr; return; }
        if (FAILED(list->RegisterEndpointNotificationCallback(this))) { list->Release(); list = nullptr; }
    }
    void stop() { if (list) { list->UnregisterEndpointNotificationCallback(this); list->Release(); list = nullptr; } }

    HRESULT STDMETHODCALLTYPE OnDefaultDeviceChanged(EDataFlow flow, ERole role, LPCWSTR) override {
        if (flow == eRender && role == eConsole) changed = true;
        return S_OK;
    }
    HRESULT STDMETHODCALLTYPE OnDeviceStateChanged(LPCWSTR, DWORD) override { return S_OK; }
    HRESULT STDMETHODCALLTYPE OnDeviceAdded(LPCWSTR) override { return S_OK; }
    HRESULT STDMETHODCALLTYPE OnDeviceRemoved(LPCWSTR) override { return S_OK; }
    HRESULT STDMETHODCALLTYPE OnPropertyValueChanged(LPCWSTR, const PROPERTYKEY) override { return S_OK; }
    // Lives as long as the engine, so it is not counted.
    ULONG STDMETHODCALLTYPE AddRef() override { return 1; }
    ULONG STDMETHODCALLTYPE Release() override { return 1; }
    HRESULT STDMETHODCALLTYPE QueryInterface(REFIID id, void **out) override {
        if (id == __uuidof(IUnknown) || id == __uuidof(IMMNotificationClient)) { *out = this; return S_OK; }
        *out = nullptr; return E_NOINTERFACE;
    }
};

struct Chunk { int track; int64_t pos; std::vector<float> data; size_t off = 0; bool eof = false; };
struct Segment { double at; int track; double pos; };           // stream time -> track + track position
struct Marker { int64_t out; double at; double rate; };         // ring index -> stream time
struct TrackInfo { std::string path; double duration; };

struct Engine {
    int rate = 48000;
    bool offline = false;

    // command (guarded by m)
    std::mutex m;
    std::condition_variable cv;
    struct Cmd { bool load = false; std::string path; int id = 0; double sec = 0; } cmd;
    uint64_t cmdGen = 0;      // last command issued
    uint64_t fifoGen = 0;     // command the FIFO contents belong to
    uint64_t dspGen = 0;      // command the ring contents belong to
    bool haveTrack = false;
    std::string nextPath; int nextId = 0;
    int decTrack = 0;
    int errorTrack = 0; std::string errorText;
    std::map<int, TrackInfo> tracks;

    std::deque<Chunk> fifo; int64_t fifoFrames = 0;

    // timeline (guarded by tm)
    std::mutex tm;
    std::deque<Segment> segs;
    std::deque<Marker> marks;
    int64_t endAt = -1;       // ring index at which playback is over

    // ring: single producer (DSP), single consumer (callback)
    static constexpr int64_t kRing = 16384;
    int64_t target = 8192;
    std::vector<float> ring = std::vector<float>(kRing * 2);
    std::atomic<int64_t> w{0}, r{0}, flushTo{0};

    // parameters
    std::atomic<double> speed{1}, pitch{1};
    std::atomic<bool> formant{false}, playing{false}, quit{false};
    std::atomic<float> volume{1};

    // callback state
    float gain = 0, vol = 1;
    std::vector<float> tail = std::vector<float>(512); int tailPos = 256; int fadeIn = 256;

    // spectrum tap
    static constexpr int kTap = 8192;
    std::vector<float> tap = std::vector<float>(kTap);
    std::atomic<uint32_t> tapW{0};
    std::vector<float> bandState;

    // device
    std::mutex dm;
    ma_context ctx{}; bool ctxOk = false;
    ma_device dev{}; bool devOk = false;
    bool useDefault = true; ma_device_id devId{};
    std::vector<ma_device_info> devices;
    OutputWatch watch;

    std::thread decThread, dspThread;

    // ── control ──

    void start(bool off) {
        offline = off;
        if (!offline) {
            ctxOk = ma_context_init(nullptr, 0, nullptr, &ctx) == MA_SUCCESS;
            openDevice(true);
        }
        // An exception leaving a thread would end the whole app without a word.
        decThread = std::thread([this] { while (!quit) try { decodeLoop(); } catch (...) { decodeFailed(); } });
        dspThread = std::thread([this] {
            bool com = SUCCEEDED(CoInitializeEx(nullptr, COINIT_MULTITHREADED));
            if (!offline) watch.start();
            while (!quit) try { dspLoop(); } catch (...) { rb.reset(); stretching = false; Sleep(50); }
            watch.stop();
            if (com) CoUninitialize();
        });
    }

    void stopAll() {
        quit = true; cv.notify_all();
        decThread.join(); dspThread.join();
        if (devOk) ma_device_uninit(&dev);
        if (ctxOk) ma_context_uninit(&ctx);
    }

    static void callback(ma_device *d, void *out, const void *, ma_uint32 n) {
        ((Engine *)d->pUserData)->pull((float *)out, (int)n);
    }

    bool openDevice(bool first) { // dm held by caller, except during start()
        if (!ctxOk) return false;
        if (devOk) { ma_device_uninit(&dev); devOk = false; }
        ma_device_config c = ma_device_config_init(ma_device_type_playback);
        c.playback.format = ma_format_f32;
        c.playback.channels = 2;
        c.playback.pDeviceID = useDefault ? nullptr : &devId;
        c.sampleRate = first ? 0 : rate; // first time: take whatever the device runs at
        c.dataCallback = callback;
        c.pUserData = this;
        c.periodSizeInMilliseconds = 10;
        c.wasapi.noAutoStreamRouting = MA_TRUE; // see OutputWatch
        if (ma_device_init(&ctx, &c, &dev) != MA_SUCCESS) return false;
        devOk = true;
        if (first) {
            rate = (int)dev.sampleRate;
            if (rate > 96000) { rate = 96000; return openDevice(false); }
        }
        return true;
    }

    void issue(Cmd c) {
        { std::lock_guard<std::mutex> l(m); cmd = std::move(c); cmdGen++; }
        cv.notify_all();
    }

    void load(const std::string &p, int id, double sec) {
        {
            std::lock_guard<std::mutex> l(m);
            nextPath.clear(); nextId = 0; errorTrack = 0;
        }
        issue({true, p, id, sec});
    }

    // ── decode thread ──

    uint64_t decGen = 0;      // command the decode thread is carrying out

    // Something went badly wrong, e.g. no memory: report the song as unplayable and wait for the next command.
    void decodeFailed() {
        std::lock_guard<std::mutex> l(m);
        int t = 0; double s; { std::lock_guard<std::mutex> k(tm); where(t, s); }
        errorTrack = cmd.load && cmdGen != fifoGen ? cmd.id : t ? t : decTrack;
        errorText = "This file could not be decoded";
        fifo.clear(); fifoFrames = 0; haveTrack = false; decTrack = 0;
        decGen = fifoGen = cmdGen;
        cv.notify_all();
    }

    void decodeLoop() {
        std::unique_ptr<Decoder> d;
        std::vector<float> buf;
        uint64_t &gen = decGen;
        bool eofSent = true;
        int cur = 0;
        std::unique_lock<std::mutex> l(m);
        while (!quit) {
            if (cmdGen != gen) {
                gen = cmdGen;
                Cmd c = cmd;
                l.unlock();
                std::string err; bool ok = true;
                if (c.load || !d) {
                    auto nd = std::make_unique<Decoder>();
                    ok = !c.path.empty() && nd->open(c.path, rate, err);
                    if (ok && c.sec > 0) ok = nd->seek(c.sec);
                    if (ok) d = std::move(nd); else d.reset();
                } else ok = d->seek(c.sec);
                l.lock();
                if (gen != cmdGen) { if (c.load && ok) tracks[c.id] = {c.path, d->duration}; continue_seek(c); continue; }
                fifo.clear(); fifoFrames = 0; fifoGen = gen;
                if (c.load) cur = c.id;
                decTrack = cur;
                if (ok) {
                    tracks[cur] = {d->path, d->duration};
                    haveTrack = true; eofSent = false;
                    fifo.push_back({cur, llround(c.sec * rate), {}, 0, false});
                } else {
                    haveTrack = false; eofSent = true;
                    if (!c.path.empty()) { errorTrack = c.id; errorText = err.empty() ? "Can't play this file" : err; }
                    decTrack = 0;
                }
                cv.notify_all();
                continue;
            }
            if (!d || eofSent || fifoFrames > (int64_t)rate * 3) {
                cv.wait_for(l, std::chrono::milliseconds(eofSent ? 200 : 40));
                continue;
            }
            l.unlock();
            buf.clear();
            int64_t want = -1;
            int n = 0;
            while (n < 4096 && !d->finished) {
                int k = d->read(buf);
                if (k > 0 && want < 0) want = d->pos - k;
                n += k;
            }
            bool fin = d->finished;
            l.lock();
            if (gen != cmdGen) continue;
            if (n > 0) {
                fifo.push_back({cur, want, buf, 0, false});
                fifoFrames += n;
            }
            if (fin) {
                bool chained = false;
                if (nextId) {
                    std::string p = nextPath; int id = nextId;
                    l.unlock();
                    std::string e; auto nd = std::make_unique<Decoder>();
                    bool ok = nd->open(p, rate, e);
                    l.lock();
                    if (gen != cmdGen) continue;
                    if (nextId != id) { // changed while opening; try again with the new one
                        continue;
                    }
                    nextId = 0; nextPath.clear();
                    if (ok) {
                        d = std::move(nd); cur = id; decTrack = id;
                        tracks[id] = {p, d->duration};
                        fifo.push_back({id, 0, {}, 0, false});
                        chained = true;
                    }
                }
                if (!chained) { fifo.push_back({cur, 0, {}, 0, true}); eofSent = true; }
            }
            cv.notify_all();
        }
    }
    // A newer command arrived while an older one was being carried out. If the older one was a
    // load and the newer is only a seek, the seek must still apply to the freshly loaded track.
    void continue_seek(const Cmd &old) {
        if (old.load && !cmd.load) { cmd.load = true; cmd.path = old.path; cmd.id = old.id; }
    }

    // ── DSP thread ──

    std::unique_ptr<RubberBandStretcher> rb;
    bool stretching = false, sawEof = false, finalSent = false;
    int64_t toDiscard = 0;
    double inAt = 0;   // stream time of the next frame taken from the FIFO
    double outAt = 0;  // stream time of the next frame written to the ring
    std::vector<float> tmpL, tmpR, inter, xfade; int xfadePos = 0;

    // Takes up to n frames from the FIFO. Call with m held.
    int take(float *dst, int n) {
        int got = 0;
        while (got < n && !fifo.empty()) {
            Chunk &c = fifo.front();
            if (c.eof) { sawEof = true; break; }
            if (c.off == 0) {
                std::lock_guard<std::mutex> t(tm);
                if (c.data.empty() || segs.empty() || segs.back().track != c.track)
                    segs.push_back({inAt, c.track, (double)c.pos});
            }
            size_t have = c.data.size() / 2 - c.off;
            size_t k = std::min<size_t>(have, n - got);
            if (k) memcpy(dst + got * 2, c.data.data() + c.off * 2, k * 2 * sizeof(float));
            c.off += k; got += (int)k; inAt += (double)k; fifoFrames -= (int64_t)k;
            if (c.off >= c.data.size() / 2) fifo.pop_front();
        }
        return got;
    }

    int peek(float *dst, int n) {
        int got = 0;
        for (auto &c : fifo) {
            if (c.eof || got >= n) break;
            size_t k = std::min<size_t>(c.data.size() / 2 - c.off, n - got);
            if (k) memcpy(dst + got * 2, c.data.data() + c.off * 2, k * 2 * sizeof(float));
            got += (int)k;
        }
        return got;
    }

    void feed(const float *src, int n, bool final) {
        tmpL.resize(std::max(n, 1)); tmpR.resize(std::max(n, 1));
        for (int i = 0; i < n; i++) { tmpL[i] = src ? src[i * 2] : 0; tmpR[i] = src ? src[i * 2 + 1] : 0; }
        const float *p[2] = {tmpL.data(), tmpR.data()};
        rb->process(p, n, final);
    }

    void startStretcher(double sp, double pi) {
        if (!rb) {
            rb = std::make_unique<RubberBandStretcher>(rate, 2,
                RubberBandStretcher::OptionProcessRealTime | RubberBandStretcher::OptionEngineFiner |
                RubberBandStretcher::OptionPitchHighConsistency | RubberBandStretcher::OptionChannelsTogether);
            rb->setMaxProcessSize(1024);
        } else rb->reset();
        applyParams(sp, pi);
        size_t pad = rb->getPreferredStartPad();
        toDiscard = (int64_t)rb->getStartDelay();
        while (pad > 0) { int k = (int)std::min<size_t>(pad, 1024); feed(nullptr, k, false); pad -= k; }
        stretching = true; finalSent = false;
    }

    void applyParams(double sp, double pi) {
        rb->setTimeRatio(1.0 / sp);
        rb->setPitchScale(pi);
        rb->setFormantOption(formant ? RubberBandStretcher::OptionFormantPreserved : RubberBandStretcher::OptionFormantShifted);
    }

    void write(const float *src, int n, double perFrame) {
        int64_t at = w.load(std::memory_order_relaxed);
        {
            std::lock_guard<std::mutex> t(tm);
            if (marks.empty() || marks.back().rate != perFrame ||
                std::fabs(marks.back().at + (at - marks.back().out) * marks.back().rate - outAt) > 0.5)
                marks.push_back({at, outAt, perFrame});
            int64_t rd = std::max(r.load(), flushTo.load());
            while (marks.size() > 1 && marks[1].out <= rd) marks.pop_front();
            double now = marks.front().at + std::max<int64_t>(0, rd - marks.front().out) * marks.front().rate;
            while (segs.size() > 1 && segs[1].at <= now) segs.pop_front();
        }
        for (int i = 0; i < n; i++) {
            size_t k = (size_t)((at + i) & (kRing - 1)) * 2;
            ring[k] = src[i * 2]; ring[k + 1] = src[i * 2 + 1];
        }
        outAt += n * perFrame;
        w.store(at + n, std::memory_order_release);
    }

    void dspLoop() {
        SetThreadPriority(GetCurrentThread(), THREAD_PRIORITY_HIGHEST);
        std::vector<float> in(4096 * 2);
        auto lastPlay = std::chrono::steady_clock::now(), lastTry = lastPlay;
        while (!quit) {
            auto now = std::chrono::steady_clock::now();
            if (playing) lastPlay = now;
            if (!offline) manageDevice(now, lastPlay, lastTry);

            std::unique_lock<std::mutex> l(m);
            if (fifoGen != dspGen) {
                dspGen = fifoGen;
                sawEof = finalSent = false; stretching = false; xfade.clear();
                std::lock_guard<std::mutex> t(tm);
                segs.clear(); marks.clear(); endAt = -1;
                inAt = outAt = 0;
                flushTo.store(w.load());
                marks.push_back({w.load(), 0, 1});
            }
            int64_t space = target - (w.load() - std::max(r.load(), flushTo.load()));
            if (!haveTrack || endAt >= 0 || space < 256 || (fifo.empty() && !sawEof)) {
                cv.wait_for(l, std::chrono::milliseconds(offline ? 1 : (playing ? 5 : 50)));
                continue;
            }
            double sp = speed, pi = pitch;
            if (!stretching && (sp != 1.0 || pi != 1.0) && !sawEof) {
                // Engage the stretcher here; blend over from the untouched signal.
                xfade.assign(480 * 2, 0); xfadePos = 0;
                int k = peek(xfade.data(), 480);
                if (outAt == 0) k = 0; // nothing has played yet: no blend needed
                xfade.resize((size_t)k * 2);
                l.unlock();
                startStretcher(sp, pi);
                continue;
            }
            if (!stretching) {
                int n = take(in.data(), (int)std::min<int64_t>(space, 1024));
                l.unlock();
                if (n > 0) write(in.data(), n, 1.0);
                else if (sawEof) { std::lock_guard<std::mutex> t(tm); endAt = w.load(); }
                continue;
            }

            int avail = rb->available();
            if (avail <= 0 && !finalSent) {
                int need = (int)std::min<size_t>(std::max<size_t>(rb->getSamplesRequired(), 1), 1024);
                int n = take(in.data(), need);
                bool eof = sawEof;
                l.unlock();
                applyParams(sp, pi);
                if (n > 0) feed(in.data(), n, false);
                else if (eof) { feed(nullptr, 0, true); finalSent = true; }
                continue;
            }
            l.unlock();
            if (avail > 0) {
                int n = (int)std::min<int64_t>({(int64_t)avail, toDiscard > 0 ? 4096 : space, 4096});
                tmpL.resize(n); tmpR.resize(n); inter.resize((size_t)n * 2);
                float *p[2] = {tmpL.data(), tmpR.data()};
                n = (int)rb->retrieve(p, n);
                int skip = (int)std::min<int64_t>(toDiscard, n);
                toDiscard -= skip;
                if (n - skip > space) skip = n - (int)space;
                for (int i = skip; i < n; i++) { inter[(i - skip) * 2] = tmpL[i]; inter[(i - skip) * 2 + 1] = tmpR[i]; }
                n -= skip;
                int xf = (int)xfade.size() / 2;
                for (int i = 0; i < n && xfadePos < xf; i++, xfadePos++) {
                    float a = (float)(xfadePos + 1) / (xf + 1);
                    inter[i * 2] = inter[i * 2] * a + xfade[xfadePos * 2] * (1 - a);
                    inter[i * 2 + 1] = inter[i * 2 + 1] * a + xfade[xfadePos * 2 + 1] * (1 - a);
                }
                // After the last input the stretcher also emits its own padding; stop at the real end.
                bool over = false;
                if (finalSent && outAt + n * sp >= inAt) { n = (int)std::max(0.0, std::ceil((inAt - outAt) / sp)); over = true; }
                if (n > 0) write(inter.data(), n, sp);
                if (over) { std::lock_guard<std::mutex> t(tm); endAt = w.load(); }
            } else if (finalSent) {
                std::lock_guard<std::mutex> t(tm); endAt = w.load();
            }
        }
    }

    void manageDevice(std::chrono::steady_clock::time_point now, std::chrono::steady_clock::time_point lastPlay,
                      std::chrono::steady_clock::time_point &lastTry) {
        std::unique_lock<std::mutex> g(dm, std::try_to_lock);
        if (!g) return;
        if (watch.changed.exchange(false) && useDefault) openDevice(false); // follow the new default; started again below
        bool running = devOk && ma_device_get_state(&dev) == ma_device_state_started;
        if (playing && !running && now - lastTry > std::chrono::milliseconds(running ? 0 : 300)) {
            lastTry = now;
            if (!devOk || ma_device_start(&dev) != MA_SUCCESS) {
                // Device went away: fall back to the system default.
                if (!openDevice(false)) { useDefault = true; openDevice(false); }
                if (devOk) ma_device_start(&dev);
            }
        } else if (!playing && running && now - lastPlay > std::chrono::seconds(4)) {
            ma_device_stop(&dev); // let the PC sleep while paused
        }
    }

    // ── audio callback ──

    void pull(float *out, int n) {
        int64_t rd = r.load(std::memory_order_relaxed), wr = w.load(std::memory_order_acquire);
        int64_t fl = flushTo.load(std::memory_order_acquire);
        bool play = playing;
        if (fl > rd) {
            // Jump: fade the old sound out quickly instead of cutting it.
            int have = gain > 0 ? (int)std::min<int64_t>(256, fl - rd) : 0;
            for (int i = 0; i < 256; i++) {
                float a = i < have ? 1.0f - (float)(i + 1) / have : 0;
                size_t k = (size_t)((rd + i) & (kRing - 1)) * 2;
                tail[i * 2] = a ? ring[k] * a : 0; tail[i * 2 + 1] = a ? ring[k + 1] * a : 0;
            }
            tailPos = 0; fadeIn = 0;
            rd = fl;
        }
        float vt = volume;
        const float step = 1.0f / (0.012f * rate), vs = 1.0f / (0.03f * rate);
        uint32_t tw = tapW.load(std::memory_order_relaxed);
        for (int i = 0; i < n; i++) {
            float L = 0, R = 0;
            if (play) gain = std::min(1.0f, gain + step); else gain = std::max(0.0f, gain - step);
            if (vol < vt) vol = std::min(vt, vol + vs); else vol = std::max(vt, vol - vs);
            if ((play || gain > 0) && rd < wr) {
                size_t k = (size_t)(rd & (kRing - 1)) * 2;
                L = ring[k]; R = ring[k + 1]; rd++;
                if (fadeIn < 256) { float a = (float)++fadeIn / 256; L *= a; R *= a; }
            }
            if (tailPos < 256) { L += tail[tailPos * 2]; R += tail[tailPos * 2 + 1]; tailPos++; }
            L *= gain; R *= gain;
            tap[tw++ & (kTap - 1)] = (L + R) * 0.5f;
            out[i * 2] = L * vol; out[i * 2 + 1] = R * vol;
        }
        tapW.store(tw, std::memory_order_release);
        r.store(rd, std::memory_order_release);
    }

    // Track and position at the read head. Call with tm held.
    bool where(int &track, double &sec) {
        if (marks.empty() || segs.empty()) return false;
        int64_t rd = std::max(r.load(), flushTo.load());
        const Marker *k = &marks.front();
        for (auto &x : marks) { if (x.out <= rd) k = &x; else break; }
        double at = k->at + std::max<int64_t>(0, std::min(rd, w.load()) - k->out) * k->rate;
        const Segment *s = &segs.front();
        for (auto &x : segs) { if (x.at <= at + 1e-6) s = &x; else break; }
        track = s->track; sec = (s->pos + (at - s->at)) / rate;
        return true;
    }
};

Engine *g = nullptr;

void fft(std::vector<float> &re, std::vector<float> &im) {
    size_t n = re.size();
    for (size_t i = 1, j = 0; i < n; i++) {
        size_t bit = n >> 1;
        for (; j & bit; bit >>= 1) j ^= bit;
        j ^= bit;
        if (i < j) { std::swap(re[i], re[j]); std::swap(im[i], im[j]); }
    }
    for (size_t len = 2; len <= n; len <<= 1) {
        double ang = -2 * 3.14159265358979 / len;
        float wr = (float)cos(ang), wi = (float)sin(ang);
        for (size_t i = 0; i < n; i += len) {
            float cr = 1, ci = 0;
            for (size_t k = 0; k < len / 2; k++) {
                size_t a = i + k, b = a + len / 2;
                float xr = re[b] * cr - im[b] * ci, xi = re[b] * ci + im[b] * cr;
                re[b] = re[a] - xr; im[b] = im[a] - xi; re[a] += xr; im[a] += xi;
                float t = cr * wr - ci * wi; ci = cr * wi + ci * wr; cr = t;
            }
        }
    }
}

} // namespace

// ───────────────────────── C API ─────────────────────────

struct MpState {
    int status;      // 0 idle, 1 playing, 2 paused, 3 ended, 4 error
    int trackId;
    double position;
    double duration;
    int errorTrackId;
    int deviceOk;
    int busy;        // a load or seek is still in flight
    int sampleRate;
};

API int mp_init(int offline) {
    av_log_set_level(AV_LOG_QUIET);
    if (g) return 0;
    g = new Engine();
    g->start(offline != 0);
    return g->offline || g->devOk ? 1 : 0;
}
API void mp_shutdown() { if (!g) return; g->playing = false; g->stopAll(); delete g; g = nullptr; }

API void mp_load(const char *path, int id, double startSec, int play) {
    g->load(path, id, startSec);
    g->playing = play != 0; g->cv.notify_all();
}
API void mp_play() { g->playing = true; g->cv.notify_all(); }
API void mp_pause() { g->playing = false; }
API void mp_stop() { g->playing = false; g->load("", 0, 0); }
API void mp_seek(double sec) {
    std::string p; int id = 0;
    {
        std::lock_guard<std::mutex> l(g->m);
        if (g->cmdGen != g->dspGen && g->cmd.load && g->cmdGen != g->fifoGen) { // still loading: adjust the start point
            g->cmd.sec = sec; g->cmdGen++; g->cv.notify_all(); return;
        }
        // If the decoder has already moved on to the next track, go back to the one being heard.
        double s; int t = 0; { std::lock_guard<std::mutex> k(g->tm); g->where(t, s); }
        if (t && t != g->decTrack && g->tracks.count(t)) {
            p = g->tracks[t].path; id = t;
        } else if (!g->haveTrack) return;
    }
    // The queued-next track has been consumed; the caller re-queues it when it sees nextQueued == 0.
    if (id) g->issue({true, p, id, sec}); else g->issue({false, "", 0, sec});
}
API void mp_set_next(const char *path, int id) {
    bool redo = false; std::string p; int t = 0; double s = 0;
    {
        std::lock_guard<std::mutex> l(g->m);
        g->nextPath = path ? path : ""; g->nextId = g->nextPath.empty() ? 0 : id;
        { std::lock_guard<std::mutex> k(g->tm); g->where(t, s); }
        if (t && g->cmdGen == g->dspGen && g->decTrack != t && g->decTrack != id && g->tracks.count(t)) {
            redo = true; p = g->tracks[t].path; // a stale next track is already buffered: rebuild
        }
    }
    if (redo) g->issue({true, p, t, s});
}
// Id of the next track the engine still knows about (queued or already buffered), 0 if none.
API int mp_next_id() {
    std::lock_guard<std::mutex> l(g->m);
    if (g->nextId) return g->nextId;
    int t = 0; double s; { std::lock_guard<std::mutex> k(g->tm); g->where(t, s); }
    return t && g->decTrack != t ? g->decTrack : 0;
}
API void mp_set_speed(double v) { g->speed = std::clamp(v, kMinRatio, kMaxRatio); }
API void mp_set_pitch(double v) { g->pitch = std::clamp(v, kMinRatio, kMaxRatio); }
API void mp_set_formant(int on) { g->formant = on != 0; }
API void mp_set_volume(float v) { g->volume = std::clamp(v, 0.0f, 1.0f); }

API void mp_get_state(MpState *s) {
    memset(s, 0, sizeof *s);
    std::lock_guard<std::mutex> l(g->m);
    s->sampleRate = g->rate;
    s->deviceOk = g->offline || g->devOk;
    s->errorTrackId = g->errorTrack;
    s->busy = g->cmdGen != g->dspGen;
    int t = 0; double sec = 0; bool ended = false;
    {
        std::lock_guard<std::mutex> k(g->tm);
        g->where(t, sec);
        ended = g->endAt >= 0 && std::max(g->r.load(), g->flushTo.load()) >= g->endAt;
    }
    if (s->busy) { // report where we are going, not where we were
        if (g->cmd.load) { t = g->cmd.id; }
        sec = g->cmd.sec; ended = false;
    }
    s->trackId = t; s->position = sec;
    auto it = g->tracks.find(t);
    if (it != g->tracks.end()) s->duration = it->second.duration;
    if (!s->busy && !g->haveTrack) s->status = g->errorTrack ? 4 : 0;
    else if (ended) s->status = 3;
    else s->status = g->playing ? 1 : 2;
    while (g->tracks.size() > 64) g->tracks.erase(g->tracks.begin()->first == t ? std::next(g->tracks.begin()) : g->tracks.begin());
}
API int mp_get_error(char *buf, int cap) {
    std::lock_guard<std::mutex> l(g->m);
    snprintf(buf, cap, "%s", g->errorText.c_str());
    return g->errorTrack;
}

// Offline mode only: run the audio callback by hand.
API void mp_pull(float *out, int frames) { if (g->offline) g->pull(out, frames); }
API int mp_buffered() { return (int)(g->w.load() - std::max(g->r.load(), g->flushTo.load())); }

API int mp_get_spectrum(float *bands, int count) {
    constexpr int N = 4096;
    std::vector<float> re(N), im(N, 0.0f);
    uint32_t e = g->tapW.load(std::memory_order_acquire);
    for (int i = 0; i < N; i++) {
        float win = 0.5f - 0.5f * (float)cos(2 * 3.14159265358979 * i / (N - 1));
        re[i] = g->tap[(e - N + i) & (Engine::kTap - 1)] * win;
    }
    fft(re, im);
    double lo = 40, hi = 14000, hz = (double)g->rate / N;
    for (int b = 0; b < count; b++) {
        double f0 = lo * pow(hi / lo, (double)b / count), f1 = lo * pow(hi / lo, (double)(b + 1) / count);
        int k0 = std::max(1, (int)(f0 / hz)), k1 = std::max(k0 + 1, (int)ceil(f1 / hz));
        float peak = 0;
        for (int k = k0; k < k1 && k < N / 2; k++) peak = std::max(peak, re[k] * re[k] + im[k] * im[k]);
        double db = 10 * log10(peak / ((N / 4.0) * (N / 4.0)) + 1e-12) + 3.0 * log2(sqrt(f0 * f1) / 1000.0) * 0.8;
        bands[b] = (float)std::clamp((db + 62) / 56, 0.0, 1.0);
    }
    return count;
}

// ── output devices ──

API int mp_device_refresh() {
    std::lock_guard<std::mutex> l(g->dm);
    g->devices.clear();
    if (!g->ctxOk) return 0;
    ma_device_info *info; ma_uint32 n;
    if (ma_context_get_devices(&g->ctx, &info, &n, nullptr, nullptr) != MA_SUCCESS) return 0;
    g->devices.assign(info, info + n);
    return (int)n;
}
API void mp_device_name(int i, char *buf, int cap) {
    std::lock_guard<std::mutex> l(g->dm);
    snprintf(buf, cap, "%s", i >= 0 && i < (int)g->devices.size() ? g->devices[i].name : "");
}
API int mp_device_select(int i) { // -1 = system default
    std::lock_guard<std::mutex> l(g->dm);
    if (i >= (int)g->devices.size()) return 0;
    g->useDefault = i < 0;
    if (i >= 0) g->devId = g->devices[i].id;
    bool ok = g->openDevice(false);
    if (ok && g->playing) ma_device_start(&g->dev);
    return ok;
}

// ── file inspection (independent of playback; any thread) ──

API void mp_free(void *p) { free(p); }

// ── last words ──
// Windows does not always record a crash in native code, so the engine writes it to the app's log itself.

static wchar_t crashLog[MAX_PATH * 2];
static LPTOP_LEVEL_EXCEPTION_FILTER earlierFilter;

static void lastWords(const char *what) {
    HANDLE f = CreateFileW(crashLog, FILE_APPEND_DATA, FILE_SHARE_READ | FILE_SHARE_WRITE, nullptr, OPEN_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr);
    if (f == INVALID_HANDLE_VALUE) return;
    SYSTEMTIME t; GetLocalTime(&t); char b[700]; DWORD n;
    int k = snprintf(b, sizeof b, "%04d-%02d-%02d %02d:%02d:%02dZ [crash] %s\n", t.wYear, t.wMonth, t.wDay, t.wHour, t.wMinute, t.wSecond, what);
    WriteFile(f, b, (DWORD)std::clamp(k, 0, (int)sizeof b - 1), &n, nullptr); CloseHandle(f);
}

static LONG WINAPI onCrash(EXCEPTION_POINTERS *x) {
    auto *r = x->ExceptionRecord;
    if (r->ExceptionCode != 0xE0434352) { // .NET errors are logged by the app
        char name[MAX_PATH] = "?", b[400]; HMODULE m = nullptr;
        if (GetModuleHandleExA(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT, (LPCSTR)r->ExceptionAddress, &m)) GetModuleFileNameA(m, name, sizeof name);
        const char *file = strrchr(name, '\\');
        snprintf(b, sizeof b, "exception 0x%08lX in %s+0x%llX, thread %lu", r->ExceptionCode, file ? file + 1 : name, (unsigned long long)((char *)r->ExceptionAddress - (char *)m), GetCurrentThreadId());
        lastWords(b);
    }
    return earlierFilter ? earlierFilter(x) : EXCEPTION_CONTINUE_SEARCH;
}

API void mp_crash_log(const wchar_t *path) {
    if (*crashLog) return;
    lstrcpynW(crashLog, path, MAX_PATH * 2);
    earlierFilter = SetUnhandledExceptionFilter(onCrash);
    signal(SIGABRT, [](int) { lastWords("the audio engine gave up (abort)"); });
    std::set_terminate([] {
        try { if (auto e = std::current_exception()) std::rethrow_exception(e); }
        catch (const std::exception &e) { char b[300]; snprintf(b, sizeof b, "uncaught engine error: %s", e.what()); lastWords(b); }
        catch (...) { lastWords("uncaught engine error"); }
        abort();
    });
}

static char *dup(const std::string &s) { char *p = (char *)malloc(s.size() + 1); memcpy(p, s.c_str(), s.size() + 1); return p; }

// Returns key \x1f value \x1e key \x1f value ... in UTF-8, or null if there is no audio in the file.
API char *mp_probe(const char *path) try {
    av_log_set_level(AV_LOG_QUIET);
    AVFormatContext *f = nullptr;
    if (avformat_open_input(&f, path, nullptr, nullptr) < 0) return nullptr;
    avformat_find_stream_info(f, nullptr);
    int si = av_find_best_stream(f, AVMEDIA_TYPE_AUDIO, -1, -1, nullptr, 0);
    if (si < 0) { avformat_close_input(&f); return nullptr; }
    AVStream *st = f->streams[si];
    std::string out;
    auto add = [&](std::string k, const std::string &v) {
        for (auto &c : k) c = (char)tolower((unsigned char)c);
        out += k + '\x1f' + v + '\x1e';
    };
    const AVDictionaryEntry *e = nullptr;
    while ((e = av_dict_iterate(st->metadata, e))) add(e->key, e->value);
    e = nullptr;
    while ((e = av_dict_iterate(f->metadata, e))) add(e->key, e->value);
    char b[64];
    snprintf(b, sizeof b, "%.4f", Decoder::durationOf(f, st)); add("#duration", b);
    add("#codec", avcodec_get_name(st->codecpar->codec_id));
    add("#rate", std::to_string(st->codecpar->sample_rate));
    add("#channels", std::to_string(st->codecpar->ch_layout.nb_channels));
    add("#bits", std::to_string(st->codecpar->bits_per_raw_sample ? st->codecpar->bits_per_raw_sample : 0));
    add("#bitrate", std::to_string(st->codecpar->bit_rate ? st->codecpar->bit_rate : f->bit_rate));
    bool cover = false;
    for (unsigned i = 0; i < f->nb_streams; i++)
        if ((f->streams[i]->disposition & AV_DISPOSITION_ATTACHED_PIC) && f->streams[i]->attached_pic.size > 0) cover = true;
    add("#cover", cover ? "1" : "0");
    avformat_close_input(&f);
    return dup(out);
} catch (...) { return nullptr; }

API unsigned char *mp_cover(const char *path, int *len) {
    *len = 0;
    AVFormatContext *f = nullptr;
    if (avformat_open_input(&f, path, nullptr, nullptr) < 0) return nullptr;
    avformat_find_stream_info(f, nullptr);
    AVStream *best = nullptr;
    for (unsigned i = 0; i < f->nb_streams; i++) {
        AVStream *s = f->streams[i];
        if (!(s->disposition & AV_DISPOSITION_ATTACHED_PIC) || s->attached_pic.size <= 0) continue;
        const AVDictionaryEntry *c = av_dict_get(s->metadata, "comment", nullptr, 0);
        if (!best || (c && !strcmp(c->value, "Cover (front)"))) best = s;
    }
    unsigned char *p = nullptr;
    if (best) {
        p = (unsigned char *)malloc(best->attached_pic.size);
        memcpy(p, best->attached_pic.data, best->attached_pic.size);
        *len = best->attached_pic.size;
    }
    avformat_close_input(&f);
    return p;
}

// Fills `n` loudness values (0..1) and the exact decoded duration. Returns 0 on failure or cancel.
API int mp_waveform(const char *path, float *peaks, int n, double *duration, const volatile int *cancel) try {
    Decoder d; std::string err;
    if (!d.open(path, 0, err)) return 0;
    std::vector<float> buf, blocks;
    double sum = 0; int cnt = 0; int64_t total = 0;
    constexpr int B = 1024;
    while (!d.finished) {
        if (cancel && *cancel) return 0;
        buf.clear();
        int k = d.read(buf);
        total += k;
        for (int i = 0; i < k; i++) {
            float s = (std::fabs(buf[i * 2]) + std::fabs(buf[i * 2 + 1])) * 0.5f;
            sum += s * s;
            if (++cnt == B) { blocks.push_back((float)sqrt(sum / B)); sum = 0; cnt = 0; }
        }
    }
    if (cnt) blocks.push_back((float)sqrt(sum / cnt));
    if (blocks.empty()) return 0;
    if (duration) *duration = (double)total / d.outRate;
    float mx = 1e-5f;
    for (int i = 0; i < n; i++) {
        size_t a = (size_t)((double)i * blocks.size() / n), b = std::max(a + 1, (size_t)((double)(i + 1) * blocks.size() / n));
        float v = 0; for (size_t k = a; k < b && k < blocks.size(); k++) v = std::max(v, blocks[k]);
        peaks[i] = v; mx = std::max(mx, v);
    }
    for (int i = 0; i < n; i++) peaks[i] /= mx;
    return 1;
} catch (...) { return 0; }
