using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Tonearm.Core;

public record LyricLine(double Time, string Text);

public static partial class Lrc
{
    [GeneratedRegex(@"\[(\d{1,3}):(\d{1,2})(?:[.:](\d{1,3}))?\]")] private static partial Regex Stamp();
    [GeneratedRegex(@"<\d{1,3}:\d{1,2}(?:[.:]\d{1,3})?>")] private static partial Regex WordStamp();
    [GeneratedRegex(@"^\s*\[offset:\s*([+-]?\d+)\s*\]", RegexOptions.IgnoreCase | RegexOptions.Multiline)] private static partial Regex Offset();
    [GeneratedRegex(@"^\s*\[[a-z#]+:[^\]]*\]\s*$", RegexOptions.IgnoreCase)] private static partial Regex Tag();

    public static bool IsSynced(string? s) => s != null && Stamp().Count(s) >= 2;

    public static List<LyricLine> Parse(string text)
    {
        var list = new List<LyricLine>();
        double off = Offset().Match(text) is { Success: true } m ? int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) / 1000.0 : 0;
        foreach (var raw in text.Split('\n'))
        {
            var stamps = Stamp().Matches(raw);
            if (stamps.Count == 0) continue;
            var words = Spaces().Replace(WordStamp().Replace(Stamp().Replace(raw, ""), " "), " ").Trim();
            foreach (Match s in stamps)
            {
                var frac = s.Groups[3].Value;
                double t = int.Parse(s.Groups[1].Value) * 60 + int.Parse(s.Groups[2].Value)
                         + (frac.Length > 0 ? int.Parse(frac) / Math.Pow(10, frac.Length) : 0);
                list.Add(new(Math.Max(0, t - off), words)); // a positive offset shows lyrics sooner
            }
        }
        return [.. list.OrderBy(l => l.Time)]; // stable: keeps translation lines in order
    }
    [GeneratedRegex(@"\s+")] private static partial Regex Spaces();

    /// <summary>Just the words: timestamps and header tags removed.</summary>
    public static string ToPlain(string text)
    {
        var b = new StringBuilder();
        if (IsSynced(text)) foreach (var l in Parse(text)) b.Append(l.Text).Append('\n');
        else foreach (var l in text.Replace("\r", "").Split('\n')) if (!Tag().IsMatch(l)) b.Append(l.TrimEnd()).Append('\n');
        return b.ToString().Trim();
    }
}
