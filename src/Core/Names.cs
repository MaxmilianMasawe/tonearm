using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Tonearm.Core;

/// <summary>Makes sense of messy file names and compares song names.</summary>
public static partial class Names
{
    [GeneratedRegex(@"\s*[\(\[\{【][^\)\]\}】]*(official|video|audio|lyric|visuali[sz]er|\bhd\b|\bhq\b|\b4k\b|\bmv\b|m/v|\d+\s*kbps|explicit|clean version|full song|with lyrics|prod\.?|free download|www\.|\.com|\.net)[^\)\]\}】]*[\)\]\}】]", RegexOptions.IgnoreCase)]
    private static partial Regex Junk();
    [GeneratedRegex(@"\s+[\[\(][A-Za-z0-9_-]{11}[\]\)]\s*$|-(?=[A-Za-z0-9_-]*\d)(?=[A-Za-z0-9_-]*[A-Z])[A-Za-z0-9_-]{11}$")]
    private static partial Regex YoutubeId();
    [GeneratedRegex(@"\s*[-|_]?\s*\b(official\s+(music\s+|lyrics?\s+)?(video|audio|visuali[sz]er)|lyrics?\s+video|\d{2,3}\s*kbps|www\.\S+|\S+\.(com|net|org|info))\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex TrailingJunk();
    [GeneratedRegex(@"^\s*\d{1,2}-\d{2}[.\s]+-?\s*(?=\S)|^\s*\d{1,3}\s*[.\-_)]\s*(?=\S)|^\s*0\d\s+(?=\S)")]
    private static partial Regex TrackNumber();
    [GeneratedRegex(@"\s*[\(\[]?\s*\b(feat\.?|ft\.?|featuring)\s+[^\)\]]*[\)\]]?", RegexOptions.IgnoreCase)]
    private static partial Regex Feat();
    [GeneratedRegex(@"\s*[-–(\[]\s*[^-–()\[\]]*\b(remaster(ed)?|single version|album version|radio edit|bonus track|deluxe|mono|stereo|explicit)\b[^-–()\[\]]*[\)\]]?\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex Edition();
    [GeneratedRegex(@"\s+-\s+topic$|\s*vevo$", RegexOptions.IgnoreCase)]
    private static partial Regex Channel();
    [GeneratedRegex(@"\s*(,|;|/|&|\+|\bx\b|\bfeat\.?|\bft\.?|\bfeaturing\b|\band\b|\bwith\b|\bvs\.?)\s*", RegexOptions.IgnoreCase)]
    private static partial Regex ArtistSplit();
    [GeneratedRegex(@"\s{2,}")] private static partial Regex Spaces();

    public static string Tidy(string s)
    {
        s = s.Replace('_', ' ');
        s = YoutubeId().Replace(s, "");
        string p;
        do { p = s; s = Junk().Replace(s, ""); s = TrailingJunk().Replace(s, ""); } while (s != p);
        return Spaces().Replace(s, " ").Trim(' ', '-', '|', '–');
    }

    /// <summary>Splits a file name such as "03 - Artist - Title (Official Video).mp3".</summary>
    public static (string artist, string title) FromFile(string path)
    {
        var raw = System.IO.Path.GetFileNameWithoutExtension(path);
        var name = Tidy(raw);
        var cut = TrackNumber().Replace(name, "");
        if (cut.Length > 1) name = cut;
        var (a, t) = SplitDash(name);
        return (a, t.Length > 0 ? t : raw);
    }

    public static (string artist, string title) SplitDash(string s)
    {
        foreach (var sep in new[] { " - ", " – ", " — ", " | " })
        {
            int i = s.IndexOf(sep, StringComparison.Ordinal);
            if (i > 0 && i + sep.Length < s.Length) return (s[..i].Trim(), s[(i + sep.Length)..].Trim());
        }
        return ("", s.Trim());
    }

    public static string TidyArtist(string s) => Channel().Replace(s, "").Trim();

    /// <summary>The bare song title, for searching: no "feat. X", no "(Remastered 2011)".</summary>
    public static string SearchTitle(string title)
    {
        var s = Edition().Replace(Feat().Replace(Tidy(title), " "), "").Trim();
        return s.Length > 0 ? s : title;
    }

    public static string[] Artists(string s) =>
        [.. ArtistSplit().Split(TidyArtist(s)).Where((x, i) => i % 2 == 0 || !ArtistSplit().IsMatch(" " + x + " ")).Select(Normal).Where(x => x.Length > 0).Distinct()];

    public static string MainArtist(string s)
    {
        s = TidyArtist(s);
        var m = Regex.Match(s, @"\s*(,|;|/|\bfeat\.?|\bft\.?|\bfeaturing\b|\sx\s)", RegexOptions.IgnoreCase);
        return m.Success && m.Index > 0 ? s[..m.Index].Trim() : s;
    }

    public static string Normal(string s)
    {
        var b = new StringBuilder();
        foreach (var ch in s.Replace("&", " and ").Normalize(NormalizationForm.FormKD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark) continue;
            if (ch is '\'' or '’' or '`' or '.') continue;
            b.Append(char.IsLetterOrDigit(ch) ? char.ToLowerInvariant(ch) : ' ');
        }
        var r = Spaces().Replace(b.ToString(), " ").Trim();
        return r.StartsWith("the ") && r.Length > 4 ? r[4..] : r;
    }

    public static double Similar(string a, string b)
    {
        a = Normal(a); b = Normal(b);
        if (a.Length == 0 || b.Length == 0) return 0;
        if (a == b) return 1;
        string ca = a.Replace(" ", ""), cb = b.Replace(" ", "");
        double lev = 1 - (double)Distance(ca, cb) / Math.Max(ca.Length, cb.Length);
        var ta = a.Split(' ').ToHashSet(); var tb = b.Split(' ').ToHashSet();
        double dice = 2.0 * ta.Intersect(tb).Count() / (ta.Count + tb.Count);
        return Math.Max(lev, dice * 0.97);
    }

    public static double SimilarTitle(string a, string b) =>
        Math.Max(Similar(a, b), Math.Max(Similar(SearchTitle(a), SearchTitle(b)), Similar(SearchTitle(BaseTitle(a)), SearchTitle(BaseTitle(b)))) * 0.99);

    /// <summary>1 when the main artists agree, even if one side lists more guests than the other.</summary>
    public static double SimilarArtist(string a, string b)
    {
        double whole = Similar(a, b);
        double best = 0;
        foreach (var x in Artists(a)) foreach (var y in Artists(b)) best = Math.Max(best, Similar(x, y));
        return Math.Max(whole, best >= 0.85 ? best * 0.98 : best * 0.7);
    }

    static readonly (string tag, string pattern)[] Kinds =
    [
        ("live", @"\blive\b(?=\s*(at|in|from|on|version|session|performance|\d|[\)\]\-,]|$))|\bunplugged\b|\bin concert\b"), ("remix", @"\bremix(ed)?\b|\bbootleg\b|\bmashup\b"),
        ("acoustic", @"\bacoustic\b"), ("instrumental", @"\binstrumental\b|\bkaraoke\b|\bbacking track\b"),
        ("fast", @"\bsped[\s-]?up\b|\bnightcore\b|\bspeed up\b"), ("slow", @"\bslowed\b|\breverb\b"),
        ("demo", @"\bdemo\b"), ("cover", @"\bcover(ed)?\b|\btribute\b"),
    ];

    /// <summary>Which version of a song a title describes: live, remix, sped up… Only counts words that are set apart from the title itself.</summary>
    public static HashSet<string> Versions(string title)
    {
        var parts = Regex.Matches(title, @"[\(\[][^\)\]]*[\)\]]?|\s[-–|]\s.*$|\b(sped up|slowed|nightcore|karaoke|unplugged).*$|\b\w+ remix\b|\b(remix|acoustic|instrumental)\s*$", RegexOptions.IgnoreCase);
        var text = string.Join(" ; ", parts.Where(m => m.Length < title.Trim().Length).Select(m => m.Value));
        return [.. Kinds.Where(k => Regex.IsMatch(text, k.pattern, RegexOptions.IgnoreCase)).Select(k => k.tag)];
    }

    /// <summary>The title without its version marker: "Creep (Live at Wembley)" becomes "Creep".</summary>
    public static string BaseTitle(string title)
    {
        var s = Regex.Replace(title, @"\s*[\(\[][^\)\]]*[\)\]]?|\s[-–|]\s.*$", m => Versions("x " + m.Value).Count > 0 ? "" : m.Value).Trim();
        return s.Length > 0 ? s : title;
    }

    static int Distance(string a, string b)
    {
        var p = new int[b.Length + 1];
        for (int j = 0; j <= b.Length; j++) p[j] = j;
        for (int i = 1; i <= a.Length; i++)
        {
            int prev = p[0]; p[0] = i;
            for (int j = 1; j <= b.Length; j++)
            {
                int t = p[j];
                p[j] = Math.Min(Math.Min(p[j] + 1, p[j - 1] + 1), prev + (a[i - 1] == b[j - 1] ? 0 : 1));
                prev = t;
            }
        }
        return p[b.Length];
    }
}
