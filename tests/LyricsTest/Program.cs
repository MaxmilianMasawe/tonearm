using System.Net;
using Tonearm.Core;
int bad = 0, n = 0;
void Check(string name, bool ok, string info = "") { n++; if (!ok) bad++; if (!ok || info.Length > 0) Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name,-46} {info}"); }

// ── file names ──
foreach (var (f, a, t) in new[] {
    ("Coldplay - Yellow (Official Video).mp3", "Coldplay", "Yellow"), ("03 - Adele - Hello.flac", "Adele", "Hello"), ("01. Bohemian Rhapsody.mp3", "", "Bohemian Rhapsody"),
    ("Burna Boy - Last Last [Official Music Video] [421w1j87fEM].webm", "Burna Boy", "Last Last"), ("Queen_-_Under_Pressure_(Remastered_2011).mp3", "Queen", "Under Pressure (Remastered 2011)"),
    ("99 Luftballons.mp3", "", "99 Luftballons"), ("7 Years.mp3", "", "7 Years"), ("1-05 Nena - 99 Luftballons.mp3", "Nena", "99 Luftballons"), ("50 Cent - In Da Club 320kbps.mp3", "50 Cent", "In Da Club"),
    ("Rema - Calm Down (feat. Selena Gomez) [Official Audio].m4a", "Rema", "Calm Down (feat. Selena Gomez)"), ("track.mp3", "", "track"), ("Кино - Группа крови.mp3", "Кино", "Группа крови"), ("24K Magic.mp3", "", "24K Magic") })
{ var r = Names.FromFile(f); Check("name " + f, r == (a, t), r == (a, t) ? "" : $"got '{r.artist}' / '{r.title}'"); }

// ── comparison ──
Check("feat ignored", Names.SimilarTitle("Calm Down (feat. Selena Gomez)", "Calm Down") > .95);
Check("remaster ignored", Names.SimilarTitle("Yellow - 2011 Remaster", "Yellow") > .95);
Check("guest artist", Names.SimilarArtist("Rema & Selena Gomez", "Rema") > .9);
Check("Beyoncé", Names.SimilarArtist("Beyonce", "Beyoncé") == 1);
Check("different songs", Names.SimilarTitle("Hello", "Help!") < .7);
Check("different artists", Names.SimilarArtist("Adele", "Lionel Richie") < .5);
foreach (var (t, v) in new[] { ("Creep (Live at Wembley)", "live"), ("Creep - Acoustic", "acoustic"), ("Live Forever", ""), ("Alive (Remix)", "remix"), ("Last Last (Sped Up)", "fast"), ("Live and Let Die", ""), ("Long Live", ""), ("Ignition (Remix)", "remix"), ("Yellow", ""), ("Somebody (slowed + reverb)", "slow") })
    { var g = string.Join(",", Names.Versions(t)); Check("version " + t, g == v, g == v ? "" : $"got '{g}'"); }

// ── LRC ──
var l = Lrc.Parse("[ar:X]\n[offset:+500]\n[00:10.50][01:10.50]Chorus\n[00:05.0]<00:05.00>One <00:05.50>two\n[00:20:25]colon\n");
Check("lrc parse", l.Count == 4 && l[0] == new LyricLine(4.5, "One two") && l[1].Time == 10 && l[3].Time == 70);
Check("lrc plain", Lrc.ToPlain("[00:01.00]a\n[00:02.00]b") == "a\nb");

// ── failures ──
var off = new LyricsFinder(new Fake(_ => throw new HttpRequestException()));
try { await off.Find("a", "b", "", 100, default); Check("offline raises", false); } catch (LyricsOfflineException e) { Check("offline raises", e.Message.Contains("reach")); }
int calls = 0;
var limited = new LyricsFinder(new Fake(_ => { if (++calls == 1) { var r = new HttpResponseMessage((HttpStatusCode)429); r.Headers.RetryAfter = new(TimeSpan.FromMilliseconds(200)); return r; } return Json("[]"); }));
Check("rate limit is retried", (await limited.Find("a", "b", "", 100, default)).Verdict == LyricsVerdict.NotFound && calls > 1);
string E(string t, double d, string w) => $$"""{"trackName":"{{t}}","artistName":"Band","albumName":"","duration":{{d}},"instrumental":false,"plainLyrics":null,"syncedLyrics":"[00:01.00]{{w}}\n[00:05.00]{{w}} again"}""";
LyricsFinder With(params string[] e) => new(new Fake(r => r.RequestUri!.AbsolutePath.EndsWith("/search") ? Json("[" + string.Join(",", e) + "]") : new(HttpStatusCode.NotFound)));
var wrong = await With(E("Song", 200, "completely unrelated words here"), E("Song", 201, "walking down the river"), E("Song", 199, "walking down the river"), E("Song", 201, "walking down the river road")).Find("Song", "Band", "", 200, default);
Check("mislabelled entry is outvoted", wrong.Hit!.Words.Contains("river"));
var edit = await With(E("Song", 240, "la la la")).Find("Song", "Band", "", 225, default);
Check("other edit: text only, no wrong timing", edit is { Verdict: LyricsVerdict.Found, UseSynced: false });
Check("live version is not auto-applied", (await With(E("Song (Live at Wembley)", 200, "la la")).Find("Song", "Band", "", 200, default)).Verdict == LyricsVerdict.Review);

// ── the real service, in parallel ──
var f2 = new LyricsFinder();
var cases = new (string t, string a, double d, string want, string? words)[] {
    ("Yellow", "Coldplay", 267, "synced", "stars"), ("Coldplay - Yellow (Official Video)", "ColdplayVEVO", 267, "synced", "stars"), ("Yellow", "", 267, "review", null),
    ("Coldplay - Yellow", "", 267, "synced", "stars"), ("Hello", "Adele", 295, "synced", "outside"), ("Hello", "Lionel Richie", 251, "synced", "looking for"),
    ("Last Last", "Burna Boy", 172, "synced", "igbo"), ("Bohemian Rhapsody - Remastered 2011", "Queen", 354, "synced", "fantasy"), ("Calm Down (feat. Selena Gomez)", "Rema, Selena Gomez", 239, "synced", null),
    ("Группа крови", "Кино", 285, "synced", "крови"), ("Bohemian Rhapsody", "Queen", 340, "plain", "fantasy"), ("Zxqv Plorm Untitled 8841", "Nobody Atall Qq", 200, "none", null), ("Despacito", "Luis Fonsi ft. Daddy Yankee", 229, "synced", "despacito") };
await Task.WhenAll(cases.Chunk(5).Select(async g => { foreach (var c in g) {
    var sw = System.Diagnostics.Stopwatch.StartNew();
    try {
        var r = await f2.Find(c.t, c.a, "", c.d, default);
        var got = r.Verdict switch { LyricsVerdict.Review => "review", LyricsVerdict.NotFound => "none", _ => r.UseSynced ? "synced" : "plain" };
        lock (f2) Check($"net {c.a} / {c.t}", got == c.want && (c.words == null || r.Hit!.Words.Contains(c.words, StringComparison.OrdinalIgnoreCase)), $"{got}: {r.Hit?.Title} | {r.Hit?.Artist} | {r.Hit?.Duration}s  ({sw.ElapsedMilliseconds} ms)");
    } catch (Exception e) { lock (f2) Check($"net {c.a} / {c.t}", false, e.Message); } } }));
Console.WriteLine($"\n{n - bad}/{n} passed"); return bad;

static HttpResponseMessage Json(string s) => new(HttpStatusCode.OK) { Content = new StringContent(s) };
class Fake(Func<HttpRequestMessage, HttpResponseMessage> f) : HttpMessageHandler
{ protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken c) => Task.FromResult(f(r)); }
