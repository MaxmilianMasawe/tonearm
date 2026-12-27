"""Measures the real engine output (offline mode, same code path as live playback)."""
import ctypes as C, os, sys, time, glob
from concurrent.futures import ProcessPoolExecutor
import numpy as np
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
BIN = os.path.join(ROOT, "native", "bin"); MUS = os.path.join(ROOT, ".tools", "testmusic")

class State(C.Structure):
    _fields_ = [("status", C.c_int), ("track", C.c_int), ("pos", C.c_double), ("dur", C.c_double),
                ("err", C.c_int), ("dev", C.c_int), ("busy", C.c_int), ("rate", C.c_int)]

def lib():
    os.add_dll_directory(BIN)
    L = C.CDLL(os.path.join(BIN, "tonearm_engine.dll"))
    L.mp_load.argtypes = [C.c_char_p, C.c_int, C.c_double, C.c_int]; L.mp_seek.argtypes = [C.c_double]
    L.mp_set_speed.argtypes = [C.c_double]; L.mp_set_pitch.argtypes = [C.c_double]
    L.mp_set_next.argtypes = [C.c_char_p, C.c_int]; L.mp_pull.argtypes = [C.c_void_p, C.c_int]
    L.mp_shutdown(); L.mp_init(1); return L   # fresh engine per test
def st(L): s = State(); L.mp_get_state(C.byref(s)); return s
def f(n): return os.path.join(MUS, n).encode()

def pull(L, n, on=None, block=480):
    """Pull n frames (or until the end if n is None), waiting for the DSP so nothing underruns."""
    out = []; got = 0; b = np.zeros(block * 2, np.float32); t0 = time.time()
    while n is None or got < n:
        while L.mp_buffered() < block or st(L).busy:
            s = st(L)
            if s.status in (3, 4) and not s.busy: return cat(out)
            if s.status == 1 and L.mp_buffered() > 0 and time.time() - t0 > 0.3: break
            if time.time() - t0 > 20: raise RuntimeError("stalled")
            time.sleep(0.0003)
        t0 = time.time()
        L.mp_pull(b.ctypes.data, block); out.append(b.copy()); got += block
        if on: on(got, st(L))
    return cat(out)
def cat(o): return np.concatenate(o).reshape(-1, 2) if o else np.zeros((0, 2), np.float32)

def freq(x, rate):
    x = x[:, 0] * np.hanning(len(x)); n = 1 << 18
    m = np.abs(np.fft.rfft(x, n)); k = int(np.argmax(m[8:])) + 8
    a, b, c = np.log(m[k-1:k+2] + 1e-12); return (k + 0.5 * (a - c) / (a - 2*b + c)) * rate / n

def t_format(name):
    L = lib(); L.mp_load(f(name), 1, 0, 1); x = pull(L, None); s = st(L)
    if len(x) < 1000: return f"FORMAT {name}", False, "no audio"
    fr = freq(x[len(x)//4:len(x)//4 + 48000], s.rate); d = len(x) / s.rate
    ok = abs(fr - 440) < 1.5 and abs(d - 12) < 0.15 and s.status == 3 and abs(s.dur - 12) < (6 if name[-3:] in ("aac", "amr") else .15)  # raw streams: header only estimates
    return f"FORMAT {name}", ok, f"{fr:.1f} Hz, {d:.2f}s, reported {s.dur:.2f}s"

def t_ratio(a):
    sp, pi = a; L = lib(); L.mp_set_speed(sp / 100); L.mp_set_pitch(pi / 100)
    L.mp_load(f("ref.wav"), 1, 0, 1); x = pull(L, None); s = st(L); d = len(x) / s.rate
    fr = freq(x[len(x)//4:len(x)//4 + 48000], s.rate)
    ef, ed = 440 * pi / 100, 12 / (sp / 100)
    ok = abs(fr / ef - 1) < 0.004 and abs(d - ed) < 0.12 + ed * .004
    return f"SPEED {sp}% PITCH {pi}%", ok, f"{fr:.1f} Hz (want {ef:.1f}), {d:.2f}s (want {ed:.2f})"

def t_seek(name):
    L = lib(); L.mp_load(f(name), 1, 0, 1); pull(L, 4800); worst = 0; rep = 0
    for t in (20.0, 3.0, 27.5, 11.25, 0.0):
        L.mp_seek(t); time.sleep(0.002); x = pull(L, 9600); s = st(L)
        w = x[4800:9600]; mid = 7200 / s.rate           # chirp: f = 200 + 100 t
        worst = max(worst, abs((freq(w, s.rate) - 200) / 100 - (t + mid))); rep = max(rep, abs(s.pos - (t + 9600 / s.rate)))
    return f"SEEK {name}", worst < 0.06 and rep < 0.06, f"audio off by {worst*1000:.0f} ms, clock off by {rep*1000:.0f} ms"

def t_track(a):
    sp, pi = a; L = lib(); L.mp_set_speed(sp / 100); L.mp_set_pitch(pi / 100)
    L.mp_load(f("chirp.wav"), 1, 5, 1); errs = []
    for _ in range(6):
        p0 = None; x = pull(L, 9600); s = st(L)
        w = x[-4800:]; src = (freq(w, s.rate) / (pi / 100) - 200) / 100
        errs.append(abs(src - (s.pos - 2400 / s.rate * sp / 100)))
    return f"CLOCK {sp}/{pi}", max(errs) < 0.08, f"lyrics clock vs audio: {max(errs)*1000:.0f} ms"

def t_live(_):
    """Wild slider moves mid-song: no clicks, no clock drift."""
    L = lib(); L.mp_load(f("chirp.wav"), 1, 1, 1); pull(L, 24000); rng = np.random.default_rng(1)
    for _ in range(60):
        L.mp_set_speed(rng.uniform(.3, 1.6)); L.mp_set_pitch(rng.uniform(.4, 1.8)); pull(L, 2400)
    L.mp_set_speed(.5); L.mp_set_pitch(1.0); pull(L, 24000); x = pull(L, 9600); s = st(L)
    src = (freq(x[-4800:], s.rate) - 200) / 100; e = abs(src - (s.pos - 2400 / s.rate * .5))
    return "LIVE CHANGES", e < 0.09, f"clock drift after 60 changes: {e*1000:.0f} ms, peak {np.abs(x).max():.2f}"

def t_engage(_):
    L = lib(); L.mp_load(f("ref.wav"), 1, 1, 1); a = pull(L, 24000); L.mp_set_speed(.99); b = pull(L, 48000)
    x = np.concatenate([a, b])[4000:, 0]; j = np.abs(np.diff(x)).max(); clean = np.abs(np.diff(a[4000:, 0])).max()
    return "ENGAGE MID-SONG", j < clean * 1.6, f"largest sample step {j:.4f} (clean tone {clean:.4f})"

def t_gapless(_):
    L = lib(); L.mp_load(f("gapA.flac"), 1, 0, 1); L.mp_set_next(f("gapB.flac"), 2); ids = []
    x = pull(L, None, lambda g, s: ids.append((g, s.track, s.pos)))
    sw = next(g for g, t, _ in ids if t == 2); r = st(L).rate; d = len(x) / r
    seg = x[int(r*4.9):int(r*5.1), 0]; j = np.abs(np.diff(seg)).max(); c = np.abs(np.diff(x[r:2*r, 0])).max()
    return "GAPLESS", abs(d - 10) < .02 and abs(sw / r - 5) < .02 and j < c * 1.3, f"{d:.3f}s total, switch at {sw/r:.3f}s, join step {j:.4f} vs {c:.4f}"

def t_next_change(_):
    L = lib(); L.mp_load(f("gapA.flac"), 1, 3.0, 1); L.mp_set_next(f("gapB.flac"), 2); time.sleep(.2); pull(L, 4800); time.sleep(.2)
    L.mp_set_next(f("chirp.flac"), 3); ids = set(); pull(L, 48000 * 3, lambda g, s: ids.add(s.track)); s = st(L)
    return "NEXT CHANGED LATE", ids == {1, 3} and s.track == 3, f"played tracks {sorted(ids)}"

def t_back(_):
    """Rewind after the next track has been buffered must stay on the current track."""
    L = lib(); L.mp_load(f("gapA.flac"), 1, 3.5, 1); L.mp_set_next(f("gapB.flac"), 2); time.sleep(.2); pull(L, 4800)
    L.mp_seek(1.0); time.sleep(.05); pull(L, 9600); s = st(L)
    return "REWIND NEAR END", s.track == 1 and abs(s.pos - 1.2) < .05 and L.mp_next_id() == 0, f"track {s.track} at {s.pos:.2f}s"

def t_bad(_):
    p = os.path.join(MUS, "broken.mp3"); open(p, "wb").write(b"not music" * 500)
    L = lib(); L.mp_load(p.encode(), 7, 0, 1); time.sleep(.3); s = st(L); a = (s.status, s.err)
    L.mp_load(f("ref.wav"), 8, 0, 1); x = pull(L, 4800); s = st(L)
    return "BAD FILE", a == (4, 7) and s.status == 1 and s.track == 8, f"status {a}, then recovers"

def t_scan(name):
    L = lib(); pk = (C.c_float * 400)(); d = C.c_double(); L.mp_waveform.argtypes = [C.c_char_p, C.c_void_p, C.c_int, C.c_void_p, C.c_void_p]
    r = L.mp_waveform(f(name), pk, 400, C.byref(d), None)
    return f"SCAN {name}", r == 1 and abs(d.value - 12) < .06 and .99 < max(pk) <= 1, f"exact duration {d.value:.2f}s"

def t_exact(_):
    """100/100 must be bit-transparent when no resampling is needed."""
    import wave
    r = np.random.default_rng(2); d = (r.uniform(-.5, .5, (48000 * 2, 2)) * 32767).astype(np.int16)
    p = os.path.join(MUS, "noise48.wav"); w = wave.open(p, "wb"); w.setparams((2, 2, 48000, 0, "NONE", "")); w.writeframes(d.tobytes()); w.close()
    L = lib(); L.mp_load(p.encode(), 1, 0, 1); x = pull(L, None); n = 48000
    return "UNTOUCHED AT 100", bool(np.array_equal(x[2000:n], (d[2000:n] / 32768).astype(np.float32))), "bit-exact" 

def run(j):
    try: return globals()[j[0]](j[1])
    except Exception as e: return f"{j[0]} {j[1]}", False, repr(e)

if __name__ == "__main__":
    t0 = time.time()
    jobs = [("t_format", os.path.basename(p)) for p in sorted(glob.glob(MUS + "/fmt.*"))]
    jobs += [("t_ratio", r) for r in [(100,100),(99,100),(100,99),(38,100),(100,38),(36,100),(100,36),(36,38),(150,75),(10,100),(100,10),(400,100),(100,400),(50,200)]]
    jobs += [("t_seek", os.path.basename(p)) for p in sorted(glob.glob(MUS + "/chirp.*"))]
    jobs += [("t_track", r) for r in [(100,100),(99,100),(50,100),(36,38),(150,120),(200,100),(100,50)]]
    jobs += [(n, 0) for n in ("t_live","t_engage","t_gapless","t_next_change","t_back","t_bad","t_exact")]
    jobs += [("t_scan", n) for n in ("fmt.aac", "fmt.amr", "fmt.mp3", "fmt.wma")]
    bad = 0
    with ProcessPoolExecutor(max(2, (os.cpu_count() or 4) // 2)) as ex:
        for n, ok, d in ex.map(run, jobs): bad += not ok; print("ok  " if ok else "FAIL", f"{n:28}", d)
    print(f"\n{len(jobs)-bad}/{len(jobs)} passed in {time.time()-t0:.0f}s"); sys.exit(bad > 0)
