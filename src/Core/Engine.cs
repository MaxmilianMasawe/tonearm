using System.Runtime.InteropServices;
using System.Text;

namespace Tonearm.Core;

public enum EngineStatus { Idle, Playing, Paused, Ended, Error }

[StructLayout(LayoutKind.Sequential)]
public struct EngineState
{
    public EngineStatus Status;
    public int TrackId;
    public double Position;
    public double Duration;
    public int ErrorTrackId;
    public int DeviceOk;
    public int Busy;
    public int SampleRate;
}

/// <summary>Thin wrapper over tonearm_engine.dll (native/engine.cpp).</summary>
public static class Engine
{
    const string Dll = "tonearm_engine";
    const CallingConvention CC = CallingConvention.Cdecl;

    [DllImport(Dll, CallingConvention = CC)] static extern int mp_init(int offline);
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_shutdown();
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_crash_log([MarshalAs(UnmanagedType.LPWStr)] string path);
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_load([MarshalAs(UnmanagedType.LPUTF8Str)] string path, int id, double start, int play);
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_play();
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_pause();
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_stop();
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_seek(double sec);
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_set_next([MarshalAs(UnmanagedType.LPUTF8Str)] string? path, int id);
    [DllImport(Dll, CallingConvention = CC)] static extern int mp_next_id();
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_set_speed(double v);
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_set_pitch(double v);
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_set_formant(int on);
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_set_volume(float v);
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_get_state(out EngineState s);
    [DllImport(Dll, CallingConvention = CC)] static extern int mp_get_error(byte[] buf, int cap);
    [DllImport(Dll, CallingConvention = CC)] static extern int mp_get_spectrum(float[] bands, int n);
    [DllImport(Dll, CallingConvention = CC)] static extern int mp_device_refresh();
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_device_name(int i, byte[] buf, int cap);
    [DllImport(Dll, CallingConvention = CC)] static extern int mp_device_select(int i);
    [DllImport(Dll, CallingConvention = CC)] static extern void mp_free(IntPtr p);
    [DllImport(Dll, CallingConvention = CC)] static extern IntPtr mp_probe([MarshalAs(UnmanagedType.LPUTF8Str)] string path);
    [DllImport(Dll, CallingConvention = CC)] static extern IntPtr mp_cover([MarshalAs(UnmanagedType.LPUTF8Str)] string path, out int len);
    [DllImport(Dll, CallingConvention = CC)] static extern int mp_waveform([MarshalAs(UnmanagedType.LPUTF8Str)] string path, float[] peaks, int n, out double duration, IntPtr cancel);

    /// <summary>Has crashes in native code written to this file; nothing else records them.</summary>
    public static void LogCrashes(string file) => mp_crash_log(file);
    public static bool Init() => mp_init(0) != 0;
    public static void Shutdown() => mp_shutdown();
    public static void Load(string path, int id, double start, bool play) => mp_load(path, id, start, play ? 1 : 0);
    public static void Play() => mp_play();
    public static void Pause() => mp_pause();
    public static void Stop() => mp_stop();
    public static void Seek(double sec) => mp_seek(sec);
    public static void SetNext(string? path, int id) => mp_set_next(path, id);
    public static int NextId() => mp_next_id();
    public static void SetSpeed(double percent) => mp_set_speed(percent / 100);
    public static void SetPitch(double percent) => mp_set_pitch(percent / 100);
    public static void SetKeepVoice(bool on) => mp_set_formant(on ? 1 : 0);
    public static void SetVolume(double v) => mp_set_volume((float)(v * v * v)); // perceptual curve
    public static EngineState State() { mp_get_state(out var s); return s; }
    public static void Spectrum(float[] bands) => mp_get_spectrum(bands, bands.Length);

    public static string LastError()
    {
        var b = new byte[512]; mp_get_error(b, b.Length); return Text(b);
    }

    public static List<string> Devices()
    {
        var list = new List<string>();
        int n = mp_device_refresh();
        for (int i = 0; i < n; i++) { var b = new byte[512]; mp_device_name(i, b, b.Length); list.Add(Text(b)); }
        return list;
    }

    /// <summary>Selects an output by name; null or an unknown name means the system default.</summary>
    public static bool SelectDevice(string? name) => mp_device_select(name == null ? -1 : Devices().IndexOf(name)) != 0;

    static string Text(byte[] b) => Encoding.UTF8.GetString(b, 0, Math.Max(0, Array.IndexOf(b, (byte)0)));

    /// <summary>Tags and stream facts (keys starting with #). Null when the file holds no audio.</summary>
    public static Dictionary<string, string>? Probe(string path)
    {
        var p = mp_probe(path);
        if (p == IntPtr.Zero) return null;
        try
        {
            var d = new Dictionary<string, string>();
            foreach (var pair in (Marshal.PtrToStringUTF8(p) ?? "").Replace("\uFEFF", "").Split('\x1e', StringSplitOptions.RemoveEmptyEntries))
            {
                int i = pair.IndexOf('\x1f');
                if (i > 0) d.TryAdd(pair[..i], pair[(i + 1)..].Trim());
            }
            return d;
        }
        finally { mp_free(p); }
    }

    public static byte[]? Cover(string path)
    {
        var p = mp_cover(path, out int len);
        if (p == IntPtr.Zero) return null;
        try { var b = new byte[len]; Marshal.Copy(p, b, 0, len); return b; }
        finally { mp_free(p); }
    }

    public static Task<(float[] peaks, double duration)?> Waveform(string path, int n, CancellationToken ct) => Task.Run(() =>
    {
        var flag = Marshal.AllocHGlobal(4);
        Marshal.WriteInt32(flag, 0);
        try
        {
            using var reg = ct.Register(() => Marshal.WriteInt32(flag, 1));
            var peaks = new float[n];
            return mp_waveform(path, peaks, n, out double dur, flag) != 0 ? (peaks, dur) : ((float[], double)?)null;
        }
        finally { Marshal.FreeHGlobal(flag); }
    });
}
