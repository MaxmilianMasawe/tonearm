using System.IO;
using System.Text.Json;

namespace Tonearm.Core;

public class Settings
{
    public List<string> Folders { get; set; } = [];
    public double Volume { get; set; } = 0.8;
    public double Speed { get; set; } = 100;
    public double Pitch { get; set; } = 100;
    public bool Linked { get; set; }
    public bool KeepVoice { get; set; }
    public bool Shuffle { get; set; }
    public string Repeat { get; set; } = "Off";
    public int SeekStep { get; set; } = 10;
    public string? Device { get; set; }
    public bool AutoLyrics { get; set; } = true;
    public bool SaveLrcFiles { get; set; }
    /// <summary>Show lyrics as a still page instead of following the song.</summary>
    public bool ReadLyrics { get; set; }
    public string SortBy { get; set; } = "Title";
    public bool SortDescending { get; set; }
    public List<long> Queue { get; set; } = [];
    public int QueueIndex { get; set; } = -1;
    public double Position { get; set; }
    public double[]? Window { get; set; }
    public bool Maximized { get; set; }

    /// <summary>Where the library, covers and settings live. TONEARM_DATA overrides it (used by tests).</summary>
    public static readonly string Dir = Environment.GetEnvironmentVariable("TONEARM_DATA") is { Length: > 0 } d ? d
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Tonearm");
    static string FilePath => Path.Combine(Dir, "settings.json");
    static readonly JsonSerializerOptions Opt = new() { WriteIndented = true };

    public static Settings Load()
    {
        try { if (File.Exists(FilePath)) return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new(); }
        catch (Exception e) when (e is JsonException or IOException)
        { try { File.Copy(FilePath, FilePath + ".bad", true); } catch (IOException) { } }
        return new();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Dir);
            var tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(this, Opt));
            File.Move(tmp, FilePath, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Log.Write("settings", e); }
    }
}

public static class Log
{
    static readonly Lock gate = new();
    public static void Write(string where, Exception e)
    {
        try
        {
            lock (gate)
            {
                Directory.CreateDirectory(Settings.Dir);
                var f = Path.Combine(Settings.Dir, "log.txt");
                if (File.Exists(f) && new FileInfo(f).Length > 1_000_000) File.Delete(f);
                File.AppendAllText(f, $"{DateTime.Now:u} [{where}] {e}\n");
            }
        }
        catch (IOException) { }
    }
}
