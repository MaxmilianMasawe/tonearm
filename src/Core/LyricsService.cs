using System.IO;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Tonearm.Core;

/// <summary>Stores lyrics, looks them up one song at a time or in bulk. UI thread; network work is async.</summary>
public partial class LyricsService(Database db, Settings settings) : ObservableObject
{
    const string Mark = "[re:Tonearm]";
    public LyricsFinder Finder { get; } = new();
    readonly HashSet<long> busy = [];
    CancellationTokenSource? bulk;

    [ObservableProperty] bool running;
    [ObservableProperty] int total, done, found, review, missing;
    [ObservableProperty] string status = "";
    /// <summary>Lyrics of this song changed.</summary>
    public event Action<Track>? Updated;

    public StoredLyrics? Get(Track t) => db.GetLyrics(t.Id);

    /// <summary>Searches for one song. Null when the song is already being looked up.</summary>
    public async Task<LyricsVerdict?> Find(Track t, CancellationToken ct = default)
    {
        if (!busy.Add(t.Id)) return null;
        t.LyricsActivity = "Searching…";
        try
        {
            var r = await Finder.Find(t.Title, t.Artist, t.Album, t.Duration, ct);
            t.TimingChecked = true; db.SetTimingChecked(t.Id);
            // Text we already have is only ever traded for timed lyrics, never for other text.
            if (r.Verdict == LyricsVerdict.Found && (r.UseSynced || t.Lyrics is not (LyricsState.Synced or LyricsState.Plain))) Apply(t, r.Hit!, r.UseSynced);
            else if (t.Lyrics is LyricsState.None or LyricsState.NotFound or LyricsState.Review) // never discard lyrics we already have
            {
                var s = r.Verdict == LyricsVerdict.Review ? LyricsState.Review : LyricsState.NotFound;
                db.SaveLyrics(t.Id, null, s); t.Lyrics = s; Updated?.Invoke(t);
            }
            return r.Verdict;
        }
        finally { busy.Remove(t.Id); t.LyricsActivity = ""; }
    }

    public void Apply(Track t, LyricsHit h, bool synced) =>
        Set(t, synced ? h.Synced : null, h.Plain ?? (h.Synced != null ? Lrc.ToPlain(h.Synced) : null), h.Source, h.Instrumental && h.Words.Length == 0);

    public void Set(Track t, string? synced, string? plain, string source, bool instrumental = false)
    {
        var state = synced != null ? LyricsState.Synced : instrumental ? LyricsState.Instrumental : !string.IsNullOrWhiteSpace(plain) ? LyricsState.Plain : LyricsState.None;
        db.SaveLyrics(t.Id, state == LyricsState.None ? null : new(synced, plain, source, 0), state);
        t.Lyrics = state; t.TimingChecked = true; db.SetTimingChecked(t.Id);
        if (settings.SaveLrcFiles && (synced ?? plain) is { Length: > 0 } text) WriteSidecar(t, text);
        Updated?.Invoke(t);
    }

    public void SetOffset(Track t, int ms) => db.SetLyricsOffset(t.Id, ms);

    static void WriteSidecar(Track t, string text)
    {
        try
        {
            var f = Path.ChangeExtension(t.Path, ".lrc");
            if (File.Exists(f) && !File.ReadAllText(f).StartsWith(Mark)) return; // someone else's file: leave it
            File.WriteAllText(f, Mark + "\n" + text + "\n", new UTF8Encoding(false));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Log.Write("lrc", e); }
    }

    public async Task FindMany(IReadOnlyList<Track> tracks)
    {
        if (Running || tracks.Count == 0) return;
        var cts = bulk = new CancellationTokenSource();
        Running = true; Total = tracks.Count; Done = Found = Review = Missing = 0; Status = "";
        var line = new Queue<Track>(tracks);
        foreach (var t in tracks) t.LyricsActivity = "Waiting";
        string? offline = null; int strikes = 0;
        async Task Work()
        {
            while (!cts.IsCancellationRequested && line.TryDequeue(out var t))
            {
                try
                {
                    switch (await Find(t, cts.Token))
                    {
                        case LyricsVerdict.Found: Found++; break;
                        case LyricsVerdict.Review: Review++; break;
                        case LyricsVerdict.NotFound: Missing++; break;
                    }
                    strikes = 0; Done++;
                }
                catch (OperationCanceledException) { }
                catch (LyricsOfflineException e) { Done++; if (++strikes >= 3) { offline = e.Message; cts.Cancel(); } }
                catch (Exception e) { Log.Write("lyrics " + t.Path, e); Done++; }
            }
        }
        await Task.WhenAll(Work(), Work(), Work()); // three at a time is brisk without hammering a free service
        foreach (var t in tracks) if (!busy.Contains(t.Id)) t.LyricsActivity = "";
        Running = false;
        var sum = $"{Found:N0} found" + (Review > 0 ? $", {Review:N0} to check" : "") + (Missing > 0 ? $", {Missing:N0} not available" : "");
        Status = offline != null ? $"{offline}. Stopped after {Done:N0} songs; the rest can be continued later." : cts.IsCancellationRequested ? $"Stopped: {sum}." : $"Done: {sum}.";
    }

    public void Stop() => bulk?.Cancel();
}
