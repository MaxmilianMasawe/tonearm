using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Tonearm.Core;

/// <summary>
/// The room takes the colour of the record: every surface is derived from one hue, taken from the
/// cover that is playing. Lightness never changes, so text contrast is the same for every cover.
/// </summary>
public static class Theme
{
    static readonly Dictionary<string, SolidColorBrush> brushes = [];
    const double RestHue = 232, RestAccent = 72; // nothing playing: slate blue with a lamp-light amber

    static Dictionary<string, Color> Colors(double hue, double tint, double accHue, double accC) => new()
    {
        ["Bg"] = Oklch.To(0.235, 0.034 * tint, hue),
        ["BgDeep"] = Oklch.To(0.200, 0.031 * tint, hue),
        ["Raised"] = Oklch.To(0.287, 0.040 * tint, hue),
        ["Hover"] = Oklch.To(0.327, 0.044 * tint, hue),
        ["Pressed"] = Oklch.To(0.375, 0.048 * tint, hue),
        ["Line"] = Oklch.To(0.360, 0.040 * tint, hue),
        ["Text"] = Oklch.To(0.955, 0.010 * tint, hue),
        ["TextDim"] = Oklch.To(0.780, 0.028 * tint, hue),
        ["TextFaint"] = Oklch.To(0.675, 0.032 * tint, hue),
        ["Accent"] = Oklch.To(0.815, accC, accHue),
        ["AccentHover"] = Oklch.To(0.870, accC * 0.85, accHue),
        ["AccentInk"] = Oklch.To(0.210, Math.Min(accC, 0.05), accHue),
        ["AccentSoft"] = Oklch.To(0.350, accC * 0.45, accHue),
        ["Rest"] = Oklch.To(0.480, 0.050 * tint, hue),
        ["Glow"] = Oklch.To(0.42, 0.10 * tint * (accC > 0.03 ? 1 : 0.2), hue),
    };

    public static void Init(ResourceDictionary r)
    {
        foreach (var (k, c) in Colors(RestHue, 1, RestAccent, 0.125))
        {
            var b = new SolidColorBrush(c);
            // A running animation keeps WPF from freezing the brush, so it can be recoloured later.
            b.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(c, TimeSpan.Zero));
            brushes[k] = b; r[k] = b;
        }
    }

    public static Color Get(string key) => brushes[key].Color;

    public static void Rest() => Go(Colors(RestHue, 1, RestAccent, 0.125));

    public static void FromCover(double hue, double chroma)
    {
        if (chroma <= 0) Go(Colors(RestHue, 0.25, 85, 0.035)); // black-and-white sleeve: near-neutral room
        else Go(Colors(hue, Math.Clamp(chroma / 0.09, 0.6, 1.25), hue, Math.Clamp(chroma * 1.05, 0.085, 0.15)));
    }

    static void Go(Dictionary<string, Color> to)
    {
        var t = TimeSpan.FromMilliseconds(SystemParameters.ClientAreaAnimation ? 700 : 0);
        foreach (var (k, c) in to)
            brushes[k].BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(c, t) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut } });
    }

    /// <summary>Stable colours for songs without a cover, from their name.</summary>
    public static (double hue, uint hash) Seeded(string seed)
    {
        uint h = 2166136261; foreach (var c in seed) h = (h ^ c) * 16777619;
        h ^= h >> 15; h *= 2246822519; h ^= h >> 13;
        return (h % 360, h);
    }
}
