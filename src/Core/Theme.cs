using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace Tonearm.Core;

/// <summary>
/// The room takes on the record: colours, and through <see cref="Look"/> the material too, come from the cover that is
/// playing. Text and surfaces keep their lightness, so reading is equally easy with every cover.
/// </summary>
public static class Theme
{
    // WPF can lose track of what is drawn with a brush once many things share it, and then closes the whole app without a word
    // when that brush changes colour. So a brush here never changes: every step of a fade brings a new set of frozen ones.
    static ResourceDictionary room = null!, paint = null!; static Dictionary<string, Color> shown = [], from = [], to = [];
    static readonly TimeSpan fade = TimeSpan.FromMilliseconds(700); static readonly System.Diagnostics.Stopwatch clock = new();
    static readonly DispatcherTimer steps = new(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(60) };
    static readonly Look resting = Look.Plain(232, 0.09); // nothing playing: slate blue with a lamp-light amber
    public static Look? Look { get; private set; }
    public static event Action<Look>? Worn;

    /// <summary>All colours of the app for a cover; a black-and-white one gets near-neutral highlights.</summary>
    public static Dictionary<string, Color> Colors(Look look) => look.Accent.C <= 0 ? Colors(look, 85, 0.035) : Colors(look, look.Accent.H, Math.Clamp(look.Accent.C * 1.05, 0.085, 0.15));

    static Dictionary<string, Color> Colors(Look look, double accHue, double accC)
    {
        double hue = look.Room.H, tint = Math.Clamp(look.Room.C / 0.040, 0.15, 2.2), ink = Math.Min(tint, 1.25);
        var c = new Dictionary<string, Color>
        {
            ["Bg"] = Oklch.To(0.235, 0.034 * tint, hue),
            ["BgDeep"] = Oklch.To(0.200, 0.031 * tint, hue),
            ["Raised"] = Oklch.To(0.287, 0.040 * tint, hue),
            ["Hover"] = Oklch.To(0.327, 0.044 * tint, hue),
            ["Pressed"] = Oklch.To(0.375, 0.048 * tint, hue),
            ["Line"] = Oklch.To(0.360, 0.040 * tint, hue),
            ["Text"] = Oklch.To(0.965, 0.010 * ink, hue),
            ["TextDim"] = Oklch.To(0.815, 0.026 * ink, hue),
            ["TextFaint"] = Oklch.To(0.755, 0.030 * ink, hue),
            ["Accent"] = Oklch.To(0.815, accC, accHue),
            ["AccentHover"] = Oklch.To(0.870, accC * 0.85, accHue),
            ["AccentInk"] = Oklch.To(0.210, Math.Min(accC, 0.05), accHue),
            ["AccentSoft"] = Oklch.To(0.390, accC * 0.5, accHue),
        };
        static Color A(Color x, double a) => Color.FromArgb((byte)(a * 255), x.R, x.G, x.B);
        Color light = c["Text"], shade = Oklch.To(0.120, 0.020 * tint, hue), deep = Oklch.To(0.170, 0.030 * tint, hue);
        // laid over the backdrop, so its material shows through every control
        c["Wash1"] = A(light, 0.08); c["Wash2"] = A(light, 0.14); c["Wash3"] = A(light, 0.21); c["Rest"] = A(light, 0.30); c["Well"] = A(shade, 0.38); c["Edge"] = A(light, 0.14);
        // panels: tinted glass where the backdrop is calm, a slight step on one flat colour, a veil over anything with a pattern in it
        var d = look.Design; double v = d.Veil; Color veil = Oklch.To(Math.Clamp(look.Room.L - 0.045, 0.145, 0.24), Math.Min(look.Room.C, 0.085), hue);
        bool flat = d == Designs.Solid, clear = v < 0.3 && d.Frame != Frame.Flush;
        c["Veil"] = A(veil, flat ? 0 : v * 0.8); c["Hush"] = A(veil, flat ? 0 : v * 1.05);
        c["Side"] = flat ? A(shade, 0.30) : clear ? A(light, 0.055) : A(deep, 0.30 + 0.62 * v); c["Dock"] = flat ? A(light, 0.050) : clear ? A(light, 0.070) : A(deep, 0.24 + 0.62 * v);
        c["Rim"] = A(light, d.Frame switch { Frame.Line => 0.22, Frame.Float => 0.11, _ => 0 });
        return c;
    }

    public static void Init(ResourceDictionary r)
    {
        room = r; Build(resting.Design);
        steps.Tick += (_, _) => Step(); Paint(Colors(resting, 72, 0.125));
        Look = resting;
    }

    public static Color Get(string key) => shown[key];

    public static void Rest() => Wear(resting, Colors(resting, 72, 0.125));

    public static void Wear(Look look) => Wear(look, Colors(look));
    static void Wear(Look look, Dictionary<string, Color> colours) { if (Look?.Design != look.Design) Build(look.Design); Look = look; Go(colours); Worn?.Invoke(look); }

    /// <summary>How panels sit in the window and how round things are.</summary>
    static void Build(Design d)
    {
        bool line = d.Frame == Frame.Line, floats = d.Frame == Frame.Float; double r = d.Round;
        room["SideInset"] = floats ? new Thickness(8, 8, 4, 4) : new Thickness(); room["QueueInset"] = floats ? new Thickness(4, 8, 8, 4) : new Thickness(); room["DockInset"] = floats ? new Thickness(8, 4, 8, 8) : new Thickness();
        room["SideLine"] = floats ? new Thickness(1) : new Thickness(0, 0, line ? 1 : 0, 0); room["QueueLine"] = floats ? new Thickness(1) : new Thickness(line ? 1 : 0, 0, 0, 0); room["DockLine"] = floats ? new Thickness(1) : new Thickness(0, line ? 1 : 0, 0, 0);
        room["PanelRound"] = new CornerRadius(floats ? Math.Clamp(r, 6, 18) : 0); room["Round"] = new CornerRadius(r); room["PlayRadius"] = new CornerRadius(r <= 4 ? 6 + r : 23);
        room["CoverSmall"] = Math.Min(r * 0.7, 10); room["CoverLarge"] = Math.Min(r * 1.4, 26);
    }

    static void Go(Dictionary<string, Color> next)
    {
        if (!SystemParameters.ClientAreaAnimation) { steps.Stop(); Paint(next); return; }
        (from, to) = (shown, next); clock.Restart(); steps.Start();
    }

    static void Step()
    {
        double t = Math.Min(1, clock.Elapsed / fade), e = t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(2 - 2 * t, 3) / 2;
        if (t >= 1) { steps.Stop(); Paint(to); return; }
        Paint(to.ToDictionary(k => k.Key, k => Mix(from[k.Key], k.Value, e)));
    }

    static Color Mix(Color a, Color b, double t)
    {
        byte M(byte x, byte y) => (byte)Math.Round(x + (y - x) * t);
        return Color.FromArgb(M(a.A, b.A), M(a.R, b.R), M(a.G, b.G), M(a.B, b.B));
    }

    /// <summary>Swaps in brushes of these colours, all at once so that the window is only gone through once.</summary>
    static void Paint(Dictionary<string, Color> colours)
    {
        var next = new ResourceDictionary(); foreach (var (k, c) in colours) { var b = new SolidColorBrush(c); b.Freeze(); next[k] = b; }
        int i = paint == null ? -1 : room.MergedDictionaries.IndexOf(paint);
        if (i < 0) room.MergedDictionaries.Add(next); else room.MergedDictionaries[i] = next;
        (paint, shown) = (next, colours);
    }

    /// <summary>Stable colours for songs without a cover, from their name.</summary>
    public static (double hue, uint hash) Seeded(string seed)
    {
        uint h = 2166136261; foreach (var c in seed) h = (h ^ c) * 16777619;
        h ^= h >> 15; h *= 2246822519; h ^= h >> 13;
        return (h % 360, h);
    }
}
