using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

namespace Tonearm.Core;

/// <summary>
/// Explains sudden exits. Some of them (the process being ended from outside, Windows stopping it on the spot) leave the app no
/// chance to write anything, so a second small process waits for it and notes how it ended when it did not close normally.
/// </summary>
public static class Guard
{
    static string Marker => Path.Combine(Settings.Dir, "running");

    /// <summary>Set by Program, so that tests hosting the app do not start a watcher.</summary>
    public static bool Enabled;
    static bool started; // false in a second start that only hands its files over

    public static void Start()
    {
        if (!Enabled || Environment.ProcessPath is not { } exe) return;
        try
        {
            Directory.CreateDirectory(Settings.Dir); File.WriteAllText(Marker, Environment.ProcessId.ToString(CultureInfo.InvariantCulture)); started = true;
            Process.Start(new ProcessStartInfo(exe, ["--watch", Environment.ProcessId.ToString(CultureInfo.InvariantCulture)]) { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Settings.Dir })?.Dispose();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception) { Log.Write("guard", e); }
    }

    /// <summary>The app is closing the normal way.</summary>
    public static void Closing() { if (started) try { File.Delete(Marker); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { } }

    /// <summary>Runs in the second process until the app is gone.</summary>
    public static void Watch(int id)
    {
        var h = OpenProcess(0x00101000, false, id); if (h == 0) return; // may wait for it and ask how it ended
        try
        {
            using var p = Process.GetProcessById(id); var clock = Stopwatch.StartNew(); string last = "";
            while (WaitForSingleObject(h, 10_000) != 0)
                try { p.Refresh(); last = $"{p.PrivateMemorySize64 >> 20} MB, {p.HandleCount} handles, {p.Threads.Count} threads, {Free()}"; }
                catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception) { }
            if (!File.Exists(Marker) || File.ReadAllText(Marker) != id.ToString(CultureInfo.InvariantCulture)) return;
            File.Delete(Marker); GetExitCodeProcess(h, out uint code);
            Log.Note("closed", $"Tonearm ended without closing normally after {clock.Elapsed:h\\:mm\\:ss}. Exit code 0x{code:X8} ({Meaning(code)}). Last seen: {last}");
        }
        catch (Exception e) when (e is ArgumentException or IOException or UnauthorizedAccessException) { }
        finally { CloseHandle(h); }
    }

    static string Free() { var m = new MemoryStatus { Length = (uint)Marshal.SizeOf<MemoryStatus>() }; return GlobalMemoryStatusEx(ref m) ? $"{m.AvailPhys >> 20} MB memory free on this PC, {m.AvailCommit >> 20} MB with the page file" : ""; }

    static string Meaning(uint code) => code switch
    {
        0 => "ended by a plain exit call", 1 => "ended from outside, e.g. by Task Manager or another program", 3 => "abort in native code", 0x40010004 => "Windows was shutting down or logging off",
        0xC0000005 => "memory fault", 0xC0000409 => "stopped on the spot by a safety check", 0xC0000374 => "damaged memory", 0xC00000FD => "stack overflow", 0xE0434352 => ".NET error", 0xC000013A => "console closed", _ => "unknown",
    };

    [StructLayout(LayoutKind.Sequential)] struct MemoryStatus { public uint Length, Load; public ulong TotalPhys, AvailPhys, TotalCommit, AvailCommit, TotalVirtual, AvailVirtual, Extended; }
    [DllImport("kernel32")] static extern bool GlobalMemoryStatusEx(ref MemoryStatus m);
    [DllImport("kernel32")] static extern nint OpenProcess(uint access, bool inherit, int id);
    [DllImport("kernel32")] static extern uint WaitForSingleObject(nint h, uint ms);
    [DllImport("kernel32")] static extern bool GetExitCodeProcess(nint h, out uint code);
    [DllImport("kernel32")] static extern bool CloseHandle(nint h);
}
