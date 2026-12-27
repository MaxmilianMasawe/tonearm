using System.Net;
using System.Net.Http;
using System.Text.Json;

namespace Tonearm.Core;

public class LyricsHit
{
    public string Title = "", Artist = "", Album = "", Source = "";
    public double Duration;
    public bool Instrumental;
    public string? Synced, Plain;

    // filled in by scoring
    public double TitleMatch, ArtistMatch, LengthGap = double.NaN, Score;
    public bool SameVersion = true;

    public string TitleText => Title;
    public string DetailText => string.Join("  ·  ", new[] { Artist, Album }.Where(s => s.Length > 0 && s != "null"));
    public string KindText => Instrumental ? "Instrumental" : Synced != null ? "Synced" : "Text only";
    public string LengthText => Duration > 0 ? Track.Clock(Duration) : "";
    public string Words => Synced ?? Plain ?? "";
    /// <summary>Clearly the same song by the same artist, in the same version.</summary>
    public bool Strong => TitleMatch >= 0.88 && ArtistMatch >= 0.75 && SameVersion;
}

public enum LyricsVerdict { Found, Review, NotFound }

public record LyricsResult(LyricsVerdict Verdict, LyricsHit? Hit, bool UseSynced, List<LyricsHit> Candidates);

/// <summary>The service could not be reached. Different from "no lyrics exist": the song is left alone so it can be retried.</summary>
public class LyricsOfflineException(string message) : Exception(message);

/// <summary>
/// Finds lyrics online. LRCLIB (time-synced and plain) comes first, lyrics.ovh (plain) fills gaps.
/// A result is only applied by itself when title, artist and version agree; timed lyrics also need
/// the recording length to agree, since timings from another edit would drift.
/// </summary>
public class LyricsFinder
{
    readonly HttpClient http;
    public LyricsFinder(HttpMessageHandler? h = null)
    {
        http = new HttpClient(h ?? new SocketsHttpHandler { AutomaticDecompression = DecompressionMethods.All, MaxConnectionsPerServer = 6, PooledConnectionLifetime = TimeSpan.FromMinutes(5) })
        { Timeout = TimeSpan.FromSeconds(25) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("Tonearm/1.0");
    }

    public async Task<LyricsResult> Find(string title, string artist, string album, double duration, CancellationToken ct)
    {
        var tries = Readings(title, artist);
        var all = new List<LyricsHit>();
        foreach (var (t, a) in tries)
        {
            var hits = new List<LyricsHit>();
            if (a.Length > 0)
            {
                hits.AddRange(await Search(t, a, null, ct));
                Rate(hits, title, t, a, duration);
                if (Pick(hits, duration) is not { UseSynced: true } && await Exact(t, a, duration, ct) is { } exact) hits.Add(exact);
                Rate(hits, title, t, a, duration);
                if (Pick(hits, duration) is { UseSynced: true } early) return early;
            }
            hits.AddRange(await Search(null, null, (t + " " + a).Trim(), ct));
            Rate(hits, title, t, a, duration);
            if (Pick(hits, duration) is { UseSynced: true } sure) return sure;
            all.AddRange(hits);
        }
        if (Pick(all, duration) is { } good) return good;

        foreach (var (t, a) in tries.Where(x => x.a.Length > 0).Take(1))
            if (await Ovh(t, a, ct) is { } h)
            {
                // This source only answers exact title + artist lookups, but reports no length to verify.
                h.TitleMatch = h.ArtistMatch = 1; h.Score = 0.8;
                h.SameVersion = Names.Versions(title).Count == 0;
                if (h.SameVersion) return new(LyricsVerdict.Found, h, false, [h, .. Ordered(all)]);
                all.Add(h);
            }

        var maybe = Ordered(all).Where(h => h.TitleMatch >= 0.6 && (h.ArtistMatch >= 0.5 || artist.Length == 0)).Take(20).ToList();
        return maybe.Count > 0 ? new(LyricsVerdict.Review, null, false, maybe) : new(LyricsVerdict.NotFound, null, false, []);
    }

    /// <summary>Free-form search for the manual picker, best guess first.</summary>
    public async Task<List<LyricsHit>> Browse(string title, string artist, double duration, CancellationToken ct)
    {
        var a = title.Length > 0 && artist.Length > 0 ? Search(title, artist, null, ct) : Task.FromResult(new List<LyricsHit>());
        var b = Search(null, null, (title + " " + artist).Trim(), ct);
        var c = title.Length > 0 && artist.Length > 0 ? Ovh(title, artist, ct) : Task.FromResult<LyricsHit?>(null);
        var hits = (await a).Concat(await b).ToList();
        Rate(hits, title, title, artist, duration);
        LyricsHit? extra = null;
        try { extra = await c; } catch (LyricsOfflineException) { }
        if (extra != null) { extra.TitleMatch = extra.ArtistMatch = 1; extra.Score = 0.7; hits.Add(extra); }
        return Ordered(hits).ToList();
    }

    static IEnumerable<LyricsHit> Ordered(IEnumerable<LyricsHit> h) =>
        h.OrderByDescending(x => Math.Round(x.Score, 2)).ThenByDescending(x => x.Synced != null)
         .DistinctBy(x => (Names.Normal(x.Title), Names.Normal(x.Artist), Math.Round(x.Duration), x.Synced != null, x.Words.Length));

    /// <summary>The ways a title/artist pair could be meant, most likely first.</summary>
    static List<(string t, string a)> Readings(string title, string artist)
    {
        var list = new List<(string, string)>();
        void Add(string t, string a)
        {
            t = Names.SearchTitle(t); a = Names.MainArtist(a);
            if (t.Length > 0 && !list.Any(x => Names.Normal(x.Item1) == Names.Normal(t) && Names.Normal(x.Item2) == Names.Normal(a))) list.Add((t, a));
        }
        artist = artist.Trim();
        if (artist.Equals("Unknown artist", StringComparison.OrdinalIgnoreCase) || artist == "<unknown>") artist = "";
        var (l, r) = Names.SplitDash(Names.Tidy(title));
        // "Artist - Title" stuffed into the title tag (typical for downloads)
        if (l.Length > 0 && (artist.Length == 0 || Names.SimilarArtist(l, artist) > 0.75)) Add(r, artist.Length > 0 ? artist : l);
        Add(title, artist);
        if (l.Length > 0 && Names.Versions(title).Count == 0) { Add(r, l); if (artist.Length == 0) Add(l, r); }
        return list.Take(3).ToList();
    }

    static void Rate(List<LyricsHit> hits, string fullTitle, string title, string artist, double duration)
    {
        var want = Names.Versions(fullTitle);
        foreach (var h in hits)
        {
            // Uploads titled "Artist - Song" are common; compare against the song part too.
            var (l, r) = Names.SplitDash(Names.Tidy(h.Title));
            h.TitleMatch = Names.SimilarTitle(title, h.Title);
            if (l.Length > 0 && Names.SimilarArtist(l, h.Artist) > 0.75) h.TitleMatch = Math.Max(h.TitleMatch, Names.SimilarTitle(title, r));
            h.ArtistMatch = artist.Length == 0 ? 0 : Names.SimilarArtist(artist, h.Artist);
            h.LengthGap = duration > 0 && h.Duration > 0 ? Math.Abs(duration - h.Duration) : double.NaN;
            h.SameVersion = want.SetEquals(Names.Versions(h.Title + (Names.Versions("x (" + h.Artist + ")").Count > 0 ? " (" + h.Artist + ")" : "")));
            double len = double.IsNaN(h.LengthGap) ? 0.5 : Math.Clamp(1 - (h.LengthGap - 1.5) / 14, 0, 1);
            h.Score = 0.45 * h.TitleMatch + 0.3 * h.ArtistMatch + 0.25 * len - (h.SameVersion ? 0 : 0.25);
        }
    }

    static LyricsResult? Pick(List<LyricsHit> hits, double duration)
    {
        var strong = Ordered(hits.Where(h => h.Strong)).ToList();
        if (strong.Count == 0) return null;

        var timed = strong.Where(h => h.Synced != null && h.LengthGap <= 3 && FitsLength(h.Synced, duration)).ToList();
        if (timed.Count > 0)
            return new(LyricsVerdict.Found, Agreeing(timed, strong), true, strong);

        if (strong.FirstOrDefault(h => h.Instrumental && h.LengthGap <= 3) is { } inst && !strong.Any(h => h.Plain != null))
            return new(LyricsVerdict.Found, inst, false, strong);

        var plain = strong.Where(h => (h.Plain ?? h.Synced) != null && !(h.LengthGap > 25)).ToList();
        if (plain.Count > 0) return new(LyricsVerdict.Found, Agreeing(plain, strong), false, strong);
        return null;
    }

    static bool FitsLength(string lrc, double duration)
    {
        var l = Lrc.Parse(lrc);
        return l.Count >= 2 && (duration <= 0 || l.Last(x => x.Text.Length > 0 || x == l[0]).Time <= duration + 2) && l.Count(x => x.Text.Length > 0) >= 2;
    }

    /// <summary>
    /// Anyone can upload to the database, so an entry can carry the wrong words under the right name.
    /// Entries for the same song vouch for each other: skip one whose words disagree with the rest.
    /// </summary>
    static LyricsHit Agreeing(List<LyricsHit> options, List<LyricsHit> peers)
    {
        var bags = peers.Where(p => p.Words.Length > 0).Take(12).Select(p => (p, w: Bag(p))).ToList();
        if (bags.Count < 3) return options[0];
        double Support(LyricsHit h)
        {
            var me = Bag(h);
            var s = bags.Where(b => b.p != h).Select(b => (double)me.Intersect(b.w).Count() / Math.Max(1, me.Union(b.w).Count())).Order().ToList();
            return s.Count == 0 ? 1 : s[s.Count / 2];
        }
        return options.Take(8).FirstOrDefault(o => Support(o) >= 0.45) ?? options.Take(8).MaxBy(Support)!;
        static HashSet<string> Bag(LyricsHit h) => [.. Names.Normal(Lrc.ToPlain(h.Words)).Split(' ')];
    }

    // ── sources ──

    async Task<List<LyricsHit>> Search(string? title, string? artist, string? q, CancellationToken ct)
    {
        var url = "https://lrclib.net/api/search?" + (q != null ? "q=" + Uri.EscapeDataString(q)
            : $"track_name={Uri.EscapeDataString(title!)}&artist_name={Uri.EscapeDataString(artist!)}");
        using var doc = await Get(url, ct);
        return doc == null || doc.RootElement.ValueKind != JsonValueKind.Array ? []
            : [.. doc.RootElement.EnumerateArray().Select(Read).Where(h => h.Instrumental || h.Words.Length > 0)];
    }

    async Task<LyricsHit?> Exact(string title, string artist, double duration, CancellationToken ct)
    {
        var url = $"https://lrclib.net/api/get?track_name={Uri.EscapeDataString(title)}&artist_name={Uri.EscapeDataString(artist)}"
                + (duration > 0 ? $"&duration={Math.Round(duration)}" : "");
        using var doc = await Get(url, ct);
        if (doc == null || doc.RootElement.ValueKind != JsonValueKind.Object) return null;
        var h = Read(doc.RootElement);
        return h.Instrumental || h.Words.Length > 0 ? h : null;
    }

    async Task<LyricsHit?> Ovh(string title, string artist, CancellationToken ct)
    {
        try
        {
            using var doc = await Get($"https://api.lyrics.ovh/v1/{Uri.EscapeDataString(artist.Replace('/', ' '))}/{Uri.EscapeDataString(title.Replace('/', ' '))}", ct, 1);
            var s = doc is { RootElement.ValueKind: JsonValueKind.Object } && doc.RootElement.TryGetProperty("lyrics", out var l) ? l.GetString()?.Replace("\r", "").Trim() : null;
            if (s == null || s.Length < 40) return null;
            if (s.StartsWith("Paroles de la chanson")) s = s[(s.IndexOf('\n') + 1)..].Trim();
            return new() { Title = title, Artist = artist, Plain = s, Source = "lyrics.ovh" };
        }
        catch (LyricsOfflineException) { return null; } // the backup source being down must not fail the search
    }

    static LyricsHit Read(JsonElement e)
    {
        string S(string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()!.Trim() : "";
        string? O(string n) => S(n) is { Length: > 0 } s ? s.Replace("\r", "") : null;
        var synced = O("syncedLyrics");
        if (!Lrc.IsSynced(synced)) synced = null;
        return new()
        {
            Title = S("trackName"), Artist = S("artistName"), Album = S("albumName"), Source = "LRCLIB",
            Duration = e.TryGetProperty("duration", out var d) && d.ValueKind == JsonValueKind.Number ? d.GetDouble() : 0,
            Instrumental = e.TryGetProperty("instrumental", out var i) && i.ValueKind == JsonValueKind.True,
            Synced = synced, Plain = O("plainLyrics") ?? (synced != null ? Lrc.ToPlain(synced) : null),
        };
    }

    async Task<JsonDocument?> Get(string url, CancellationToken ct, int tries = 4)
    {
        string why = "";
        for (int i = 0; i < tries; i++)
        {
            TimeSpan wait = TimeSpan.FromSeconds(Math.Pow(2, i) * 0.7 + Random.Shared.NextDouble() * 0.4);
            try
            {
                using var r = await http.GetAsync(url, ct);
                if (r.StatusCode == HttpStatusCode.NotFound || r.StatusCode == HttpStatusCode.BadRequest) return null;
                if (r.IsSuccessStatusCode) return JsonDocument.Parse(await r.Content.ReadAsStringAsync(ct));
                why = $"The lyrics service answered with error {(int)r.StatusCode}";
                if (r.Headers.RetryAfter?.Delta is { } d) wait = d < TimeSpan.FromSeconds(30) ? d : TimeSpan.FromSeconds(30);
            }
            catch (HttpRequestException) { why = "Can't reach the lyrics service"; }
            catch (JsonException) { why = "The lyrics service sent an unreadable answer"; }
            catch (TaskCanceledException) when (!ct.IsCancellationRequested) { why = "The lyrics service took too long to answer"; }
            if (i < tries - 1) await Task.Delay(wait, ct);
        }
        throw new LyricsOfflineException(why);
    }
}
