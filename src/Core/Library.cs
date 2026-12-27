using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Tonearm.Core;

public class AlbumInfo
{
    public string Key = "";
    public string Name { get; set; } = ""; public string Line { get; set; } = "";
    public string? CoverKey { get; set; } public string Seed { get; set; } = "";
    public bool Round { get; set; }
    public List<Track> Tracks = [];
}

public partial class Library : ObservableObject
{
    public static readonly HashSet<string> Extensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp3", ".mp2", ".mp1", ".mpga", ".aac", ".m4a", ".m4b", ".m4p", ".m4r", ".mp4", ".m4v", ".mov", ".3gp", ".3g2", ".flac", ".fla", ".ogg", ".oga", ".ogv", ".ogx", ".opus", ".spx",
        ".wav", ".wave", ".bwf", ".w64", ".rf64", ".aif", ".aiff", ".aifc", ".caf", ".au", ".snd", ".voc", ".sf", ".wma", ".wmv", ".asf", ".ape", ".mac", ".wv", ".tta", ".tak", ".ofr", ".mpc", ".mp+", ".mpp",
        ".shn", ".la", ".ac3", ".eac3", ".ec3", ".dts", ".dtshd", ".thd", ".truehd", ".mlp", ".dsf", ".dff", ".amr", ".awb", ".gsm", ".ra", ".rm", ".rmvb", ".mka", ".mkv", ".webm", ".weba", ".avi", ".flv", ".f4a", ".f4v",
        ".aa", ".aax", ".oma", ".aa3", ".at3", ".at9", ".qcp", ".vqf", ".xm", ".mod", ".it", ".s3m", ".mptm", ".mtm", ".umx", ".stm", ".669", ".nsf", ".nsfe", ".spc", ".gbs", ".vgm", ".vgz", ".gym", ".hes", ".kss", ".sap", ".ay",
        ".adx", ".hca", ".brstm", ".bfstm", ".bcstm", ".xwma", ".wem", ".mpeg", ".mpg", ".ts", ".m2ts", ".sbc", ".aptx", ".lc3", ".nut",
    };

    readonly Database db;
    readonly Settings settings;
    readonly Dictionary<string, Track> byPath = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<long, Track> byId = [];
    readonly System.Windows.Threading.Dispatcher ui = System.Windows.Threading.Dispatcher.CurrentDispatcher;

    public ObservableCollection<Playlist> Playlists { get; } = [];
    [ObservableProperty] bool scanning;
    [ObservableProperty] string scanText = "";
    /// <summary>Songs were added, removed or changed. Raised on the UI thread.</summary>
    public event Action? Changed;

    public Library(Database db, Settings settings)
    {
        this.db = db; this.settings = settings;
        foreach (var t in db.LoadTracks()) { byPath[t.Path] = t; byId[t.Id] = t; }
        foreach (var p in db.LoadPlaylists()) Playlists.Add(p);
    }

    public IEnumerable<Track> Tracks => byId.Values.Where(t => t.Visible);
    public Track? Find(long id) => byId.GetValueOrDefault(id);
    public Track? Find(string path) => byPath.GetValueOrDefault(path);

    // ── scanning ──

    CancellationTokenSource? scan;
    Task current = Task.CompletedTask;

    public async Task AddFolder(string dir)
    {
        dir = Path.TrimEndingDirectorySeparator(Path.GetFullPath(dir));
        if (dir.EndsWith(':')) dir += "\\";
        if (!settings.Folders.Contains(dir, StringComparer.OrdinalIgnoreCase)) { settings.Folders.Add(dir); settings.Save(); }
        foreach (var t in byId.Values.Where(t => t.Hidden && Inside(t.Path, dir)).ToList()) Show(t); // asking for the folder again brings back removed songs
        await Scan();
    }

    public void RemoveFolder(string dir)
    {
        settings.Folders.RemoveAll(f => f.Equals(dir, StringComparison.OrdinalIgnoreCase)); settings.Save();
        foreach (var t in byId.Values.Where(t => Inside(t.Path, dir) && !settings.Folders.Any(f => Inside(t.Path, f))).ToList()) { t.Missing = true; db.SetMissing(t.Id, true); }
        Changed?.Invoke();
    }

    static bool Inside(string path, string dir) => path.StartsWith(dir.EndsWith('\\') ? dir : dir + "\\", StringComparison.OrdinalIgnoreCase);

    /// <summary>Brings the library in line with the music folders. Only new or changed files are read.</summary>
    public async Task Scan()
    {
        scan?.Cancel();
        try { await current; } catch (OperationCanceledException) { }
        var cts = scan = new CancellationTokenSource();
        await (current = ScanCore(cts.Token));
    }

    async Task ScanCore(CancellationToken ct)
    {
        Scanning = true; ScanText = "Looking for music…";
        Covers.ForgetFolders();
        try
        {
            var roots = settings.Folders.ToList();
            var known = byPath.ToDictionary(k => k.Key, v => (v.Value.Mtime, v.Value.Size, v.Value.Hidden), StringComparer.OrdinalIgnoreCase);
            var (todo, seen, live) = await Task.Run(() =>
            {
                var todo = new List<string>(); var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase); var live = new List<string>();
                var opt = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.System };
                foreach (var root in roots)
                {
                    if (!Directory.Exists(root)) continue; // unplugged drive: keep its songs
                    live.Add(root);
                    foreach (var f in new DirectoryInfo(root).EnumerateFiles("*", opt))
                    {
                        ct.ThrowIfCancellationRequested();
                        if (!Extensions.Contains(f.Extension) || !seen.Add(f.FullName)) continue;
                        if (known.TryGetValue(f.FullName, out var k) && k.Hidden) continue;
                        if (k.Mtime != f.LastWriteTimeUtc.Ticks || k.Size != f.Length) todo.Add(f.FullName);
                    }
                }
                return (todo, seen, live);
            }, ct);

            bool any = false;
            foreach (var t in byId.Values.Where(t => !t.Hidden))
            {
                bool gone = live.Any(r => Inside(t.Path, r)) ? !seen.Contains(t.Path) : t.Missing;
                if (gone != t.Missing) { t.Missing = gone; db.SetMissing(t.Id, gone); any = true; }
            }
            if (any) Changed?.Invoke();
            await Read(todo, ct);
        }
        finally { Scanning = false; ScanText = ""; }
    }

    /// <summary>Adds individual files (drag and drop, "Open with"). Returns the tracks in the given order.</summary>
    public async Task<List<Track>> AddFiles(IEnumerable<string> paths)
    {
        var files = paths.Select(Path.GetFullPath).Where(File.Exists).ToList();
        foreach (var f in files) if (byPath.TryGetValue(f, out var t) && !t.Visible) Show(t);
        await Read(files.Where(f => !byPath.ContainsKey(f)).ToList(), default);
        return [.. files.Select(f => byPath.GetValueOrDefault(f)).OfType<Track>()];
    }

    void Show(Track t) { t.Hidden = t.Missing = false; db.SetMissing(t.Id, false); }

    async Task Read(List<string> files, CancellationToken ct)
    {
        if (files.Count == 0) { Changed?.Invoke(); return; }
        int done = 0; var old = files.Where(byPath.ContainsKey).ToHashSet(StringComparer.OrdinalIgnoreCase); var fresh = new ConcurrentQueue<Track>();
        var work = Task.Run(() => Parallel.ForEachAsync(files, new ParallelOptions { MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount / 2, 2, 6), CancellationToken = ct }, (f, _) =>
        {
            try { if (ReadFile(f) is { } t) { Save(t, !old.Contains(f)); fresh.Enqueue(t); } }
            catch (Exception e) { Log.Write("scan " + f, e); }
            Interlocked.Increment(ref done);
            return ValueTask.CompletedTask;
        }), ct);
        while (true)
        {
            var fin = await Task.WhenAny(work, Task.Delay(700, CancellationToken.None)) == work;
            bool any = false;
            while (fresh.TryDequeue(out var t)) { Adopt(t); any = true; }
            ScanText = $"Reading songs: {done} of {files.Count}";
            if (any || fin) Changed?.Invoke();
            if (fin) break;
        }
        await work;
    }

    void Save(Track t, bool fresh)
    {
        db.SaveTrack(t);
        db.DropWaveform(t.Id);
        if (!fresh && db.GetLyrics(t.Id) is { Source: not "Song file" }) return; // keep what was found or edited
        if (LocalLyrics(t) is { } l) { t.Lyrics = Lrc.IsSynced(l) ? LyricsState.Synced : LyricsState.Plain; db.SaveLyrics(t.Id, new(Lrc.IsSynced(l) ? l : null, Lrc.ToPlain(l), "Song file", 0), t.Lyrics); }
    }

    void Adopt(Track t)
    {
        if (byId.TryGetValue(t.Id, out var old)) // re-read: keep the instance the UI and queue hold on to
        {
            (old.Title, old.Artist, old.Album, old.AlbumArtist, old.Genre, old.Year, old.TrackNo, old.DiscNo) = (t.Title, t.Artist, t.Album, t.AlbumArtist, t.Genre, t.Year, t.TrackNo, t.DiscNo);
            (old.Codec, old.Bitrate, old.SampleRate, old.Bits, old.CoverKey, old.Mtime, old.Size, old.Missing, old.Duration) = (t.Codec, t.Bitrate, t.SampleRate, t.Bits, t.CoverKey, t.Mtime, t.Size, false, t.Duration);
            if (t.Lyrics != LyricsState.None) old.Lyrics = t.Lyrics;
        }
        else { byId[t.Id] = t; byPath[t.Path] = t; }
    }

    readonly ConcurrentDictionary<string, string> embedded = new();

    Track? ReadFile(string path)
    {
        var tags = Engine.Probe(path);
        if (tags == null) return null;
        string G(params string[] keys) { foreach (var k in keys) if (tags.TryGetValue(k, out var v) && v.Length > 0) return v; return ""; }
        int I(string s) => int.TryParse(Regex.Match(s, @"\d+").Value, out var n) ? n : 0;
        var f = new FileInfo(path);
        var t = new Track
        {
            Path = path, Title = G("title", "icy-title"), Artist = G("artist", "author", "performer", "album_artist", "albumartist"), Album = G("album"), AlbumArtist = G("album_artist", "albumartist", "album artist"), Genre = G("genre"),
            Year = I(Regex.Match(G("date", "year", "originaldate", "tyer"), @"\d{4}").Value), TrackNo = I(G("track", "tracknumber")), DiscNo = I(G("disc", "discnumber")),
            Duration = double.TryParse(G("#duration"), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : 0, Codec = G("#codec"),
            Bitrate = (int)Math.Min(int.MaxValue, long.TryParse(G("#bitrate"), out var br) ? br : 0), SampleRate = I(G("#rate")), Bits = I(G("#bits")),
            AddedAt = DateTime.UtcNow.Ticks, Mtime = f.LastWriteTimeUtc.Ticks, Size = f.Length,
        };
        if (t.Title.Length == 0 || t.Artist.Length == 0)
        {
            var (a, n) = t.Title.Length > 0 ? Names.SplitDash(Names.Tidy(t.Title)) : Names.FromFile(path);
            if (t.Artist.Length == 0 && a.Length > 0) { t.Artist = a; t.Title = n; }
            else if (t.Title.Length == 0) t.Title = n;
        }
        t.CoverKey = (G("#cover") == "1" ? Covers.Store(Engine.Cover(path)) : null) ?? Covers.FromFolder(Path.GetDirectoryName(path)!);
        var words = tags.Where(k => Regex.IsMatch(k.Key, @"^(synced|unsynced|unsynchronised)?_?lyrics([-_ ]\w*)?$|^©lyr$|^uslt")).Select(k => k.Value).Where(v => v.Length > 20)
            .OrderByDescending(Lrc.IsSynced).FirstOrDefault();
        if (words != null) embedded[path] = words;
        return t;
    }

    /// <summary>Lyrics that came with the music: a .lrc/.txt file of the same name, or the lyrics tag.</summary>
    string? LocalLyrics(Track t)
    {
        embedded.TryRemove(t.Path, out var tag);
        foreach (var e in new[] { ".lrc", ".txt" })
        {
            try
            {
                var f = new FileInfo(Path.ChangeExtension(t.Path, e));
                if (f.Exists && f.Length is > 20 and < 500_000 && ReadText(f.FullName) is { } s && (Lrc.IsSynced(s) || Lrc.ToPlain(s).Length > 20)) return s.Replace("\r", "");
            }
            catch (Exception x) when (x is IOException or UnauthorizedAccessException) { }
        }
        return tag?.Replace("\r\n", "\n").Replace('\r', '\n');
    }

    static string ReadText(string f)
    {
        var b = File.ReadAllBytes(f);
        if (b is [0xFF, 0xFE, ..] or [0xFE, 0xFF, ..]) return File.ReadAllText(f);
        try { return new System.Text.UTF8Encoding(false, true).GetString(b).TrimStart('\uFEFF'); }
        catch (System.Text.DecoderFallbackException) { return System.Text.Encoding.Latin1.GetString(b); }
    }

    // ── edits ──

    public void ToggleLike(Track t) { t.Liked = !t.Liked; db.SetLiked(t.Id, t.Liked); Changed?.Invoke(); }

    /// <summary>Takes songs out of the library; the files stay on disk.</summary>
    public void Remove(IEnumerable<Track> tracks)
    {
        foreach (var t in tracks.ToList())
        {
            t.Hidden = true; db.Hide(t.Id); // remembered, so the next scan does not bring it straight back
        }
        Changed?.Invoke();
    }

    public void ExactDuration(Track t, double d) { if (Math.Abs(t.Duration - d) > 0.25) { t.Duration = d; db.SetDuration(t.Id, d); } }

    public Playlist CreatePlaylist(string name) { var p = new Playlist { Name = name }; p.Id = db.AddPlaylist(name); Playlists.Add(p); return p; }
    public void RenamePlaylist(Playlist p, string name) { p.Name = name; db.RenamePlaylist(p.Id, name); }
    public void DeletePlaylist(Playlist p) { db.DeletePlaylist(p.Id); Playlists.Remove(p); }
    public void AddToPlaylist(Playlist p, IEnumerable<Track> t) { db.AddToPlaylist(p.Id, t.Select(x => x.Id)); Changed?.Invoke(); }
    public void RemoveFromPlaylist(Playlist p, IEnumerable<Track> t) { db.RemoveFromPlaylist(p.Id, t.Select(x => x.Id)); Changed?.Invoke(); }
    public List<Track> PlaylistTracks(Playlist p) => [.. db.PlaylistTracks(p.Id).Select(Find).OfType<Track>().Where(t => t.Visible)];

    public List<AlbumInfo> Albums() => [.. Tracks.Where(t => t.Album.Length > 0).GroupBy(t => Fold(t.AlbumArtist.Length > 0 ? t.AlbumArtist + "\u001f" + t.Album : Path.GetDirectoryName(t.Path) + "\u001f" + t.Album)).Select(g =>
    {
        var l = g.OrderBy(t => t.DiscNo).ThenBy(t => t.TrackNo).ThenBy(t => t.Title, StringComparer.CurrentCultureIgnoreCase).ToList();
        var artists = l.Select(t => t.AlbumArtist.Length > 0 ? t.AlbumArtist : t.ArtistText).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        return new AlbumInfo { Key = g.Key, Name = l[0].Album, Line = artists.Count == 1 ? artists[0] : "Various artists", CoverKey = l.FirstOrDefault(t => t.CoverKey != null)?.CoverKey, Seed = l[0].CoverSeed, Tracks = l };
    }).OrderBy(a => a.Name, StringComparer.CurrentCultureIgnoreCase)];

    public List<AlbumInfo> Artists() => [.. Tracks.GroupBy(t => Fold(Names.MainArtist(t.ArtistText))).Select(g =>
    {
        var l = g.OrderBy(t => t.Album, StringComparer.CurrentCultureIgnoreCase).ThenBy(t => t.DiscNo).ThenBy(t => t.TrackNo).ThenBy(t => t.Title, StringComparer.CurrentCultureIgnoreCase).ToList();
        return new AlbumInfo { Key = g.Key, Name = Names.MainArtist(l[0].ArtistText), Line = Count(l.Count), CoverKey = l.FirstOrDefault(t => t.CoverKey != null)?.CoverKey, Seed = Names.MainArtist(l[0].ArtistText), Tracks = l, Round = true };
    }).OrderBy(a => a.Name, StringComparer.CurrentCultureIgnoreCase)];

    static string Fold(string s) => Names.Normal(s) is { Length: > 0 } n ? n : s;
    public static string Count(int n) => n == 1 ? "1 song" : $"{n:N0} songs";
}
