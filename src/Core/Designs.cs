using static System.MathF;
using static Tonearm.Core.Canvas;
using Shade = System.Func<float, float, Tonearm.Core.Ink>;

namespace Tonearm.Core;

public enum Frame { Flush, Float, Line }
public enum Meter { Bars, Thin, Mirror, Dots, Blocks, Hang, Diamonds, Wave, Area, Pines, Peaks, Skyline, Keys, Strings, Notes, Flowers, Stars, Stations, Pads, Bricks, Stitches, Bolt, Heartbeat, Bubbles, Flames, Drips, Halftone, Chevrons, Twist, Arcs, Fans, Cubes, Needles, Reels, Moons, Leaves, Threads, Sunrise, Pixels, Bunting, Arches, Hive, Swell, Lanterns, Candles, Gears, Faders, Balloons, Sprites, Suits, Slats, Brush, Crystals, Ladder }
public enum SeekStyle { Bars, Thin, Blocks, Line, Dots, Shape, Hills, Pines, Skyline, Peaks, Keys, Notes, Stations, Bricks, Stitches, Heartbeat, Bubbles, Beads, Drips, Halftone, Chevrons, Twist, Arcs, Cubes, Film, Ruler, Rope, Moons, Leaves, Flames, Threads, Pixels, Triangles, Hive, Slats, Stars, Flowers, Crystals, Suits, Steps }

/// <summary>One way to dress the app: how the backdrop is painted, and how panels, corners, the visualiser and the seek bar are built.</summary>
public sealed record Design(string Name, string Family, Func<Canvas, Shade> Paint)
{
    /// <summary>How well it suits solid, rough, glassy, blocky and mixed covers.</summary>
    public (double Solid, double Rough, double Glass, double Blocks, double Soft) Fits { get; init; }
    public Func<Traits, double>? Suits { get; init; }
    /// <summary>How much lists and lyrics are shielded from the pattern, 0 to 1.</summary>
    public double Veil { get; init; } = 0.45;
    public Frame Frame { get; init; }
    /// <summary>Corner size of buttons, rows and covers.</summary>
    public double Round { get; init; } = 7;
    public Meter Meter { get; init; }
    public SeekStyle Seek { get; init; }
    public override string ToString() => Name;
}

public static partial class Designs
{
    public static readonly Design Solid = new("Solid colour", "Plain", c => (_, _) => c.Base) { Fits = (0.75, 0, 0, 0, 0), Veil = 0, Meter = Meter.Bars, Seek = SeekStyle.Shape };

    public static readonly Design[] All =
    [
        Solid,
        new("Studio light", "Plain", Studio) { Fits = (0.6, 0.2, 0.3, 0, 0.2), Veil = 0.1, Frame = Frame.Float, Round = 12, Meter = Meter.Wave, Seek = SeekStyle.Line },
        new("Two-tone", "Plain", TwoTone) { Fits = (0.6, 0.2, 0.3, 0.75, 0.48), Veil = 0.25, Round = 2, Meter = Meter.Blocks, Seek = SeekStyle.Steps },
        new("Soft haze", "Plain", c => (x, y) => c.Soft(x, y)) { Fits = (0, 0.2, 0.5, 0.1, 0.55), Veil = 0.35, Meter = Meter.Area, Seek = SeekStyle.Hills },
        new("Pleats", "Plain", Pleats) { Fits = (0.6, 0.45, 0.2, 0.2, 0.4), Veil = 0.3, Round = 3, Meter = Meter.Hang, Seek = SeekStyle.Slats },

        new("Glass", "Glass and light", Glass) { Fits = (0.1, 0, 0.95, 0.1, 0.4), Veil = 0.25, Frame = Frame.Line, Round = 10, Meter = Meter.Mirror, Seek = SeekStyle.Shape },
        new("Reeded glass", "Glass and light", Reeded) { Fits = (0, 0.1, 0.8, 0.3, 0.55), Veil = 0.4, Frame = Frame.Float, Round = 14, Meter = Meter.Thin, Seek = SeekStyle.Bars },
        new("Rain on the window", "Glass and light", Rain) { Fits = (0.1, 0.2, 0.6, 0, 0.5), Suits = t => 0.25 * (1 - t.Warm) + 0.15 * t.Dark, Veil = 0.45, Frame = Frame.Line, Round = 10, Meter = Meter.Drips, Seek = SeekStyle.Drips },
        new("City lights", "Glass and light", Bokeh) { Fits = (0.1, 0.1, 0.6, 0, 0.45), Suits = t => 0.45 * t.Sparks + 0.1 * t.Vivid, Veil = 0.35, Frame = Frame.Float, Round = 18, Meter = Meter.Bubbles, Seek = SeekStyle.Bubbles },
        new("Northern lights", "Glass and light", Aurora) { Fits = (0.1, 0, 0.65, 0, 0.6), Suits = t => 0.3 * t.Dark + 0.25 * t.Vivid - 0.3 * t.Warm, Veil = 0.3, Frame = Frame.Line, Round = 14, Meter = Meter.Threads, Seek = SeekStyle.Threads },
        new("Water rings", "Glass and light", Rings) { Fits = (0.35, 0.1, 0.65, 0, 0.35), Suits = t => 0.25 * (1 - t.Warm), Veil = 0.35, Round = 18, Meter = Meter.Arcs, Seek = SeekStyle.Arcs },

        new("Vinyl", "Night and stage", Vinyl) { Fits = (0.6, 0.5, 0.2, 0.2, 0.55), Suits = t => 0.25 * t.Dark, Veil = 0.35, Round = 20, Meter = Meter.Reels, Seek = SeekStyle.Thin },
        new("Night sky", "Night and stage", Night) { Fits = (0.45, 0.2, 0.5, 0, 0.38), Suits = t => 0.35 * t.Dark + 0.35 * t.Sparks - 0.4 * t.Bright, Veil = 0.25, Frame = Frame.Line, Round = 12, Meter = Meter.Stars, Seek = SeekStyle.Line },
        new("Smoke", "Night and stage", Smoke) { Fits = (0.4, 0.4, 0.5, 0, 0.62), Suits = t => 0.2 * t.Dark, Veil = 0.3, Frame = Frame.Float, Round = 12, Meter = Meter.Candles, Seek = SeekStyle.Shape },
        new("Speaker grille", "Night and stage", Grille) { Fits = (0.6, 0.3, 0.1, 0.1, 0.35), Suits = t => 0.25 * t.Dark, Veil = 0.5, Frame = Frame.Float, Round = 9, Meter = Meter.Halftone, Seek = SeekStyle.Dots },
        new("Neon horizon", "Night and stage", Horizon) { Fits = (0, 0, 0.45, 0.3, 0.55), Suits = t => 0.6 * t.Vivid + 0.1 * t.Dark - 0.3, Veil = 0.45, Frame = Frame.Line, Round = 3, Meter = Meter.Slats, Seek = SeekStyle.Steps },
        new("Old television", "Night and stage", Television) { Fits = (0, 0.4, 0.2, 0.2, 0.55), Veil = 0.45, Round = 4, Meter = Meter.Pixels, Seek = SeekStyle.Slats },

        new("Own grain", "Cloth, stone and metal", OwnGrain) { Fits = (0, 0.95, 0, 0, 0.3), Veil = 0.35, Round = 5, Meter = Meter.Bars, Seek = SeekStyle.Bars },
        new("Linen", "Cloth, stone and metal", Linen) { Fits = (0.5, 0.6, 0.1, 0.1, 0.38), Suits = t => 0.2 * t.Bright, Veil = 0.35, Round = 4, Meter = Meter.Stitches, Seek = SeekStyle.Rope },
        new("Leather", "Cloth, stone and metal", Leather) { Fits = (0.5, 0.65, 0, 0, 0.3), Suits = t => 0.25 * t.Warm, Veil = 0.4, Frame = Frame.Float, Round = 10, Meter = Meter.Pads, Seek = SeekStyle.Beads },
        new("Silk", "Cloth, stone and metal", Silk) { Fits = (0.55, 0.1, 0.55, 0, 0.58), Suits = t => 0.2 * t.Vivid, Veil = 0.3, Frame = Frame.Float, Round = 18, Meter = Meter.Swell, Seek = SeekStyle.Twist },
        new("Tartan", "Cloth, stone and metal", Tartan) { Fits = (0.1, 0.5, 0, 0.45, 0.35), Suits = t => 0.25 * t.Many, Veil = 0.5, Round = 3, Meter = Meter.Blocks, Seek = SeekStyle.Stitches },
        new("Brushed metal", "Cloth, stone and metal", Brushed) { Fits = (0.5, 0.6, 0.2, 0, 0.3), Suits = t => 0.45 * t.Grey, Veil = 0.3, Frame = Frame.Line, Round = 4, Meter = Meter.Needles, Seek = SeekStyle.Thin },
        new("Carbon", "Cloth, stone and metal", Carbon) { Fits = (0.5, 0.35, 0.1, 0, 0.32), Suits = t => 0.35 * t.Dark, Veil = 0.45, Frame = Frame.Line, Round = 3, Meter = Meter.Chevrons, Seek = SeekStyle.Chevrons },
        new("Marble", "Cloth, stone and metal", Marble) { Fits = (0.5, 0.35, 0.35, 0, 0.45), Suits = t => 0.35 * t.Grey, Veil = 0.35, Frame = Frame.Line, Round = 6, Meter = Meter.Wave, Seek = SeekStyle.Peaks },
        new("Terrazzo", "Cloth, stone and metal", Terrazzo) { Fits = (0.15, 0.45, 0, 0.55, 0.3), Suits = t => 0.3 * t.Many + 0.2 * t.Bright, Veil = 0.5, Frame = Frame.Float, Round = 12, Meter = Meter.Crystals, Seek = SeekStyle.Triangles },

        new("Halftone print", "Print and paper", Halftone) { Fits = (0.35, 0.6, 0.1, 0.4, 0.6), Suits = t => 0.15 * t.Grey, Veil = 0.5, Round = 2, Meter = Meter.Halftone, Seek = SeekStyle.Halftone },
        new("Engraving", "Print and paper", Engraving) { Fits = (0.35, 0.55, 0.1, 0.2, 0.5), Suits = t => 0.35 * t.Grey, Veil = 0.65, Frame = Frame.Line, Round = 2, Meter = Meter.Thin, Seek = SeekStyle.Slats },
        new("Pulse lines", "Print and paper", Pulse) { Fits = (0.4, 0.55, 0.2, 0.2, 0.4), Suits = t => 0.35 * t.Grey + 0.2 * t.Dark, Veil = 0.85, Round = 2, Meter = Meter.Heartbeat, Seek = SeekStyle.Heartbeat },
        new("Paper layers", "Print and paper", Layers) { Fits = (0.6, 0.1, 0.45, 0.5, 0.62), Veil = 0.25, Frame = Frame.Float, Round = 14, Meter = Meter.Peaks, Seek = SeekStyle.Hills },
        new("Watercolour", "Print and paper", Watercolour) { Fits = (0.1, 0.4, 0.45, 0.2, 0.6), Suits = t => 0.25 * t.Bright, Veil = 0.35, Frame = Frame.Float, Round = 16, Meter = Meter.Swell, Seek = SeekStyle.Shape },
        new("Marbled ink", "Print and paper", InkPaper) { Fits = (0.1, 0.2, 0.45, 0.35, 0.32), Suits = t => 0.3 * t.Many + 0.1 * t.Vivid, Veil = 0.5, Frame = Frame.Float, Round = 16, Meter = Meter.Threads, Seek = SeekStyle.Twist },
        new("Contour map", "Print and paper", Contours) { Fits = (0.45, 0.6, 0.3, 0.1, 0.72), Veil = 0.4, Frame = Frame.Line, Round = 5, Meter = Meter.Peaks, Seek = SeekStyle.Threads },

        new("Cut-outs", "Shapes and patterns", CutOuts) { Fits = (0, 0, 0, 0.9, 0), Veil = 0.45, Round = 6, Meter = Meter.Balloons, Seek = SeekStyle.Steps },
        new("Facets", "Shapes and patterns", Facets) { Fits = (0.4, 0.2, 0.55, 0.5, 0.62), Veil = 0.4, Round = 3, Meter = Meter.Diamonds, Seek = SeekStyle.Chevrons },
        new("Stained glass", "Shapes and patterns", Stained) { Fits = (0, 0.2, 0.4, 0.7, 0.65), Suits = t => 0.25 * t.Vivid + 0.15 * t.Many - 0.15, Veil = 0.45, Frame = Frame.Line, Round = 4, Meter = Meter.Arches, Seek = SeekStyle.Crystals },
        new("Mosaic", "Shapes and patterns", Mosaic) { Fits = (0.2, 0.5, 0.1, 0.5, 0.5), Suits = t => 0.1 * t.Many, Veil = 0.5, Round = 2, Meter = Meter.Pixels, Seek = SeekStyle.Pixels },
        new("Retro stripes", "Shapes and patterns", Retro) { Fits = (0.45, 0.35, 0.3, 0.6, 0.6), Suits = t => 0.25 * t.Warm, Veil = 0.25, Frame = Frame.Float, Round = 18, Meter = Meter.Arcs, Seek = SeekStyle.Slats },
        new("Bauhaus", "Shapes and patterns", Bauhaus) { Fits = (0.2, 0.1, 0.1, 0.75, 0.5), Suits = t => 0.25 * t.Many, Veil = 0.5, Round = 0, Meter = Meter.Fans, Seek = SeekStyle.Steps },
        new("Pixels", "Shapes and patterns", Pixels) { Fits = (0.1, 0.5, 0.2, 0.6, 0.62), Veil = 0.5, Round = 0, Meter = Meter.Pixels, Seek = SeekStyle.Blocks },
        new("Sunburst", "Shapes and patterns", Sunburst) { Fits = (0.5, 0.1, 0.3, 0.5, 0.5), Suits = t => 0.25 * t.Warm, Veil = 0.55, Round = 20, Meter = Meter.Sunrise, Seek = SeekStyle.Triangles },
        new("Ribbons", "Shapes and patterns", Ribbons) { Fits = (0.35, 0, 0.55, 0.4, 0.65), Suits = t => 0.2 * t.Vivid, Veil = 0.3, Frame = Frame.Float, Round = 18, Meter = Meter.Twist, Seek = SeekStyle.Shape },
        .. More(),
        .. World(),
    ];

    /// <summary>Designs for a cover, best first. The cover's character decides what is suitable, the cover itself which of those it gets.</summary>
    public static List<Design> Rank(Look k)
    {
        double Score(Design d, int i)
        {
            double f = k.Kind switch { Kind.Solid => d.Fits.Solid, Kind.Rough => d.Fits.Rough, Kind.Glass => d.Fits.Glass, Kind.Blocks => d.Fits.Blocks, _ => d.Fits.Soft };
            return f <= 0.05 ? -1 + f : f * 0.75 + (d.Suits?.Invoke(k.Traits) ?? 0.08) + Hash((int)(k.Seed & 0x7FFFFF), i, 901) * 0.72;
        }
        return [.. All.Select((d, i) => (d, s: Score(d, i))).OrderByDescending(x => x.s).Select(x => x.d)];
    }

    // The designs. Each gets the canvas once, prepares what it needs, and returns the colour at any point.

    static Shade Studio(Canvas c)
    {
        float px = c.X * c.R(1, 0.15f, 0.85f), py = c.Y * c.R(2, -0.1f, 0.35f), r = c.X * 0.62f; var warm = Ink.Mix(c.Base, c.Accent, 0.25f);
        return (x, y) => { float d = ((x - px) * (x - px) + (y - py) * (y - py) * 1.3f) / (r * r), g = Exp(-d * 2.4f); return Ink.Mix(c.Base, warm, g).Lift(0.085f * g - 0.045f * Step(0.2f, 2.2f, d)); };
    }

    static Shade TwoTone(Canvas c)
    {
        Ink a = c.T(0), b = Distinct(c, a), s = c.Accent; bool round = c.R(3) < 0.45f; float ang = c.R(4, -0.9f, 0.9f), off = c.R(5, 0.42f, 0.62f), rad = c.X * c.R(6, 0.38f, 0.6f), cx = c.X * (c.R(7) < 0.5f ? 0.12f : 0.92f), cy = c.Y * c.R(8, 0.2f, 0.9f);
        return (x, y) =>
        {
            float d = round ? Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - rad : (x - c.X * off) * Cos(ang) + (y - c.Y / 2) * Sin(ang);
            var k = Ink.Mix(a, b, Step(-c.Px, c.Px, d)); return Ink.Mix(k, s, Step(-c.Px, c.Px, d - 16) * Step(-c.Px, c.Px, 23 - d));
        };
    }

    static Shade Pleats(Canvas c)
    {
        float a = c.R(1, -0.5f, 0.5f), w = c.R(2, 64, 130); var s = Ink.Mix(c.Base, c.T(1), 0.3f);
        return (x, y) => { var (u, _) = Turn(x, y, a); float t = u / w, k = Floor(t), f = t - k; return Ink.Mix(c.Base, s, Hash((int)k, 3) * 0.6f).Lift(0.045f * (f - 0.5f) - 0.045f * Exp(-f * w / 9) + 0.02f * Exp(-(1 - f) * w / 3)); };
    }

    static Shade Glass(Canvas c)
    {
        float p1 = c.R(1, 0, 6), p2 = c.R(2, 0, 6), a = c.R(3, 0.35f, 1.0f), o = c.R(4, 0, 300), gap = c.R(5, 420, 640);
        return (x, y) =>
        {
            float u = x / c.X, v = y / c.Y; var k = c.Soft(x + c.X * 0.11f * Sin(v * 5.2f + u * 2.1f + p1), y + c.Y * 0.13f * Sin(u * 6.3f - v * 1.7f + p2)).Rich(1.12f);
            var (s, _) = Turn(x, y, a); float t = Frac((s + o) / gap) * gap, band = t < 190 ? t / 190 * 0.05f * Step(190 + c.Px, 190 - c.Px, t) : t is > 205 and < 232 ? 0.018f : 0; return new(k.L + band, k.A * (1 - band * 3), k.B * (1 - band * 3));
        };
    }

    static Shade Reeded(Canvas c)
    {
        float w = c.R(1, 26, 52), a = c.R(2) < 0.7f ? 0 : c.R(3, -0.6f, 0.6f); float sn = Sin(a), cs = Cos(a);
        return (x, y) => { var (u, _) = Turn(x, y, a); float t = Frac(u / w) - 0.5f, push = t * w * 6.5f; var k = c.Sharp(x + push * cs, y + push * sn).Rich(1.08f); return k.Lift(0.032f * (0.25f - t * t) * 4 - 0.022f + 0.03f * Exp(-Abs(t + 0.36f) * w / 2.2f) - 0.035f * Exp(-(0.5f - Abs(t)) * w / 1.6f)); };
    }

    static Shade Rain(Canvas c)
    {
        (float size, int k, float share)[] layers = [(74, 1, 0.42f), (38, 2, 0.5f), (17, 3, 0.45f)];
        return (x, y) =>
        {
            foreach (var (size, k, share) in layers)
            {
                int i = (int)Floor(x / size), j = (int)Floor(y / size); if (Hash(i, j, c.K + k * 10) > share) continue;
                float r = size * (0.2f + 0.24f * Hash(i, j, c.K + k * 10 + 1)), cx = (i + 0.5f + (Hash(i, j, c.K + k * 10 + 2) - 0.5f) * 0.12f) * size, cy = (j + 0.5f) * size, dx = (x - cx) / r, dy = (y - cy) / (r * 1.12f), d = Sqrt(dx * dx + dy * dy) + 0.10f * Noise(x / r + i, y / r + j, k);
                if (d >= 1) continue;
                var drop = c.Sharp(x - dx * r * 7, y - dy * r * 7).Lift(0.02f + 0.045f * dy); float shine = Exp(-((dx + 0.35f) * (dx + 0.35f) + (dy + 0.42f) * (dy + 0.42f)) * 14); return Ink.Mix(c.Soft(x, y), drop.Lift(0.09f * shine - 0.05f * Step(0.72f, 1, d)), Step(1, 1 - 2.2f * c.Px / r, d));
            }
            return c.Soft(x, y).Lift(-0.012f + 0.012f * Noise(x / 260, y / 90));
        };
    }

    static Shade Bokeh(Canvas c)
    {
        var lamps = Enumerable.Range(0, 54).Select(i => { float x = c.X * c.R(i * 5, -0.05f, 1.05f), y = c.Y * (0.08f + 0.9f * Pow(c.R(i * 5 + 1), 0.8f)), r = 16 + 74 * Pow(c.R(i * 5 + 2), 1.8f); var k = c.R(i * 5 + 3); return (x, y, r, a: 0.16f + 0.34f * c.R(i * 5 + 4), ink: (k < 0.35f ? c.Accent : k < 0.7f ? c.T(1 + i % 3) : c.Soft(x, y)).Rich(1.25f).At(0.36f)); }).ToArray();
        return (x, y) =>
        {
            var k = c.Soft(x, y).Lift(-0.045f);
            foreach (var (lx, ly, r, a, ink) in lamps) { float dx = x - lx, dy = y - ly, q = dx * dx + dy * dy; if (q > r * r) continue; float d = Sqrt(q) / r; k = Ink.Mix(k, ink, a * Step(1, 1 - 3.5f * c.Px / r, d) * (0.62f + 0.38f * Step(0.7f, 0.97f, d))); }
            return k;
        };
    }

    static Shade Aurora(Canvas c)
    {
        static Ink Spin(Ink k, float a) => new(k.L, k.A * Cos(a) - k.B * Sin(a), k.A * Sin(a) + k.B * Cos(a));
        Ink sky = c.Base.At(0.15f).Rich(0.7f), one = c.Accent.Rich(1.15f).At(0.375f), other = c.T(1); bool near = Abs(other.A - one.A) + Abs(other.B - one.B) < 0.06f; float p = c.R(1, 0, 90), turn = c.R(2) < 0.5f ? 0.75f : -0.75f;
        Ink two = near ? Spin(one, turn).At(0.33f) : other.Rich(1.5f).At(0.34f); (Ink foot, Ink top)[] ink = [(one, two), (two.At(0.36f), one.At(0.3f)), (Ink.Mix(one, two, 0.4f), Spin(two, turn * 0.5f))];
        return (x, y) =>
        {
            var k = Ink.Mix(sky, two, 0.12f + 0.12f * y / c.Y); float star = Hash((int)(x / 2), (int)(y / 2), c.K); if (star > 0.9992f) k = k.Lift(0.16f);
            for (int i = 0; i < 3; i++)
            {
                float bend = Noise(x / 420 + p, i * 7.3f, 20 + i), foot = c.Y * (0.40f + 0.23f * i) + 230 * bend + 46 * Noise(x / 120 + p, i * 3.1f, 30 + i), d = foot - y, tall = 210 + 130 * Noise(x / 150 + p, i * 5f, 60), m = d > 0 ? Exp(-d / tall) * Step(0, 34, d) : 0;
                float ray = 0.72f + 0.34f * Noise(x / 30 + p, y / 900 + i, 40 + i) + 0.42f * Noise(x / 95 + p, i, 50); k = Ink.Mix(k, Ink.Mix(ink[i].foot, ink[i].top, Math.Clamp(d / 330, 0, 1)), Math.Clamp(m * ray * 1.15f, 0, 0.95f));
            }
            return k;
        };
    }

    static Shade Rings(Canvas c)
    {
        (float x, float y)[] at = [(c.X * c.R(1, 0.1f, 0.45f), c.Y * c.R(2, 0.2f, 0.9f)), (c.X * c.R(3, 0.55f, 0.95f), c.Y * c.R(4, 0.1f, 0.8f))]; float w = c.R(5, 34, 56);
        return (x, y) =>
        {
            float sx = 0, sy = 0; foreach (var (px, py) in at) { float dx = x - px, dy = y - py, r = Sqrt(dx * dx + dy * dy) + 0.01f, s = Cos(r * 2 * PI / w) * Exp(-r / 560) * Step(4, 40, r); sx += dx / r * s; sy += dy / r * s; }
            float light = -0.55f * sx - 0.83f * sy; return c.Soft(x + sx * 46, y + sy * 46).Lift(0.034f * light + 0.03f * Max(0, light) * light * light);
        };
    }

    static Shade Vinyl(Canvas c)
    {
        bool left = c.R(1) < 0.4f; float cx = c.X * (left ? c.R(2, 0.02f, 0.2f) : c.R(2, 0.74f, 0.95f)), cy = c.Y * c.R(3, 0.35f, 0.7f), rim = c.Y * c.R(4, 0.78f, 0.98f), label = rim * 0.27f, sheen = c.R(5, 0, PI); Ink disc = c.Base.At(Min(c.Base.L, 0.215f)), table = c.Base.Lift(0.025f), mark = c.Accent;
        return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, r = Sqrt(dx * dx + dy * dy); if (r > rim + 1) return table.Lift(-0.06f * Exp(-(r - rim) / 26));
            if (r < label) { var k = Ink.Mix(mark, c.T(1).Rich(1.1f), Step(label * 0.62f - c.Px, label * 0.62f + c.Px, r)); return r < 7 ? c.Lo : Abs(r - label * 0.9f) < 0.8f ? k.Lift(-0.05f) : k; }
            float a = Atan2(dy, dx), g = 0.011f * Sin(r * 2 * PI / 3.4f) + 0.012f * Noise(r / 5, 3), track = Frac(r / (rim * 0.137f)); if (track < 0.045f) g = -0.022f;
            float s = Pow(Abs(Cos(a - sheen)), 26) * 0.085f + Pow(Abs(Cos(a - sheen - 0.9f)), 60) * 0.05f; return Ink.Mix(disc, c.T(1), s * 3).Lift(g + s * (0.75f + g * 22)).Lift(r > rim - 3 ? 0.04f : 0);
        };
    }

    static Shade Night(Canvas c)
    {
        Ink top = c.Lo.At(0.135f), low = c.Base.Lift(0.01f), a = c.T(1).Rich(1.3f), b = c.Accent; float p = c.R(1, 0, 60), fall = c.R(2, 0.2f, 0.7f) * c.X, tilt = c.R(3, -0.5f, 0.5f);
        return (x, y) =>
        {
            var (u, v) = Turn(x - c.X / 2, y - c.Y / 2, tilt); float band = Exp(-v * v / 52000), n = Clouds(u / 260 + p, v / 170, 5), m = Clouds(u / 340 - p, v / 240 + 9, 4, 11);
            var k = Ink.Mix(top, low, y / c.Y * 0.8f); k = Ink.Mix(k, a, Math.Clamp(band * (0.55f + n * 1.4f), 0, 0.85f)); k = Ink.Mix(k, b, Math.Clamp(band * (m * 1.2f + 0.1f), 0, 0.6f));
            float light = 0; for (int s = 0; s < 3; s++) { float size = 15 + 24 * s; int i = (int)Floor(x / size), j = (int)Floor(y / size); if (Hash(i, j, c.K + 60 + s) > (s == 0 ? 0.16f + 0.3f * band : 0.32f)) continue; float dx = x - (i + 0.2f + 0.6f * Hash(i, j, c.K + 70 + s)) * size, dy = y - (j + 0.2f + 0.6f * Hash(i, j, c.K + 80 + s)) * size, r = 0.75f + 0.5f * s; light += (0.17f + 0.07f * s) * Exp(-(dx * dx + dy * dy) / (r * r)); }
            float tx = x - fall, ty = y - c.Y * 0.16f - tx * 0.42f; if (tx is > 0 and < 190) light += 0.17f * Exp(-ty * ty / 0.9f) * tx / 190 * Step(190, 186, tx);
            return new(k.L + light, k.A * (1 - light * 2), k.B * (1 - light * 2));
        };
    }

    static Shade Smoke(Canvas c)
    {
        float p = c.R(1, 0, 80), a = c.R(2, -0.9f, 0.9f); Ink light = Ink.Mix(c.T(1).L > c.Base.L ? c.T(1) : c.Hi, c.Hi, 0.4f).At(0.345f), b = c.Accent;
        return (x, y) =>
        {
            var (u, v) = Turn(x / 560, y / 560, a); float qx = Clouds(u + p, v * 0.55f, 2, 3), qy = Clouds(u, v * 0.55f + p, 2, 9), n = Clouds(u * 1.5f + 1.1f * qx, v * 0.7f + 1.1f * qy, 5, 17), plume = Step(-0.12f, 0.6f, n + 0.35f * qx), thread = Exp(-Abs(n - 0.08f) * 26) * 0.5f;
            var k = Ink.Mix(c.Lo.At(0.14f), c.Soft(x, y), 0.4f); k = Ink.Mix(k, light, Math.Clamp(plume * 0.85f + thread * 0.35f, 0, 1)); return Ink.Mix(k, b, Math.Clamp(qy * 1.1f, 0, 0.5f) * (0.35f + 0.65f * plume));
        };
    }

    static Shade Grille(Canvas c)
    {
        float s = c.R(1, 13, 20), lx = c.X * c.R(2, 0.2f, 0.8f), ly = c.Y * 0.1f; Ink plate = c.Base.At(Max(c.Base.L, 0.2f)).Lift(0.01f);
        return (x, y) =>
        {
            float row = Floor(y / (s * 0.866f)), oy = (row + 0.5f) * s * 0.866f, sh = ((int)row & 1) * s / 2, ox = (Floor((x - sh) / s) + 0.5f) * s + sh, d = Sqrt((x - ox) * (x - ox) + (y - oy) * (y - oy)), r = s * 0.31f, far = ((x - lx) * (x - lx) + (y - ly) * (y - ly)) / (c.X * c.X * 0.3f), light = 0.105f * Exp(-far * 1.5f) - 0.015f;
            return Ink.Mix(c.Lo.At(0.14f + light * 0.3f), plate.Lift(light + 0.03f * Exp(-Abs(d - r - 0.8f)) * Math.Clamp((y - oy) / r, -0.4f, 1)), Step(r - c.Px * 0.8f, r + c.Px * 0.8f, d));
        };
    }

    static Shade Horizon(Canvas c)
    {
        float hy = c.Y * c.R(1, 0.5f, 0.64f), sx = c.X * c.R(2, 0.32f, 0.72f), sr = c.Y * c.R(3, 0.2f, 0.29f); Ink sky = c.Lo.At(0.15f), glow = c.T(1).Rich(1.5f).At(0.28f), sun = c.Accent.At(0.36f), low = Ink.Mix(c.Accent, c.T(2), 0.6f).Rich(1.3f).At(0.27f), line = c.Accent.At(0.37f);
        return (x, y) =>
        {
            if (y < hy)
            {
                float t = y / hy; var k = Ink.Mix(sky, glow, t * t * 0.85f); float d = Sqrt((x - sx) * (x - sx) + (y - hy + sr * 0.45f) * (y - hy + sr * 0.45f)); k = Ink.Mix(k, sun, 0.35f * Exp(-Max(0, d - sr) / 70));
                float v = (y - (hy - sr * 1.45f)) / (sr * 1.45f), slot = Frac(v * 9); bool cut = v > 0.35f && slot < (v - 0.3f) * 0.75f; if (d < sr && !cut) k = Ink.Mix(k, Ink.Mix(sun, low, v), Step(sr, sr - 2 * c.Px, d)); else if (Hash((int)(x / 3), (int)(y / 3), 8) > 0.9985f) k = k.Lift(0.12f * (1 - t)); return k;
            }
            float z = 1 / (y - hy + 5), gx = (x - c.X / 2) * z * 2.1f, gz = z * 260, wx = 2.1f * z * 1.1f, wz = 260 * z * z * 1.1f, lx = Abs(Frac(gx + 0.5f) - 0.5f), lz = Abs(Frac(gz) - 0.5f); lz = 0.5f - lz;
            float g = Max(1 - Step(wx * 0.4f, wx * 1.4f, lx), (1 - Step(wz * 0.4f, wz * 1.6f, lz)) * Step(3, 14, y - hy)), halo = 0.35f * Exp(-lx / (wx * 6)); return Ink.Mix(Ink.Mix(sky, glow, 0.5f * Exp(-(y - hy) / 60)), line, Math.Clamp(Max(g * 0.75f, halo * 0.5f) * Step(0, 30, y - hy) + 0.4f * Exp(-(y - hy) / 5), 0, 0.85f));
        };
    }

    static Shade Television(Canvas c)
    {
        float p = c.R(1, 0, 99);
        return (x, y) =>
        {
            float line = Floor(y / 3), b = Noise(line / 14, p, 3), tear = Hash((int)Floor(y / 46), (int)p, 6) > 0.86f ? 46 * Noise(line / 5, p, 7) : 0, off = 9 * b * b * b + tear; var l = c.Sharp(x + off - 5, y); var r = c.Sharp(x + off + 5, y);
            float scan = 0.017f * Sin(y * 2 * PI / 3), noise = (Hash((int)(x / 1.6f), (int)line, 9) - 0.5f) * (0.016f + (tear != 0 ? 0.02f : 0)), u = x / c.X - 0.5f, v = y / c.Y - 0.5f, vig = 0.09f * (u * u + v * v), roll = 0.014f * Exp(-Pow((y / c.Y - 0.63f) * 9, 2));
            return new((l.L + r.L) / 2 + scan + noise - vig + roll, r.A * 1.15f, l.B * 1.15f);
        };
    }

    static Shade OwnGrain(Canvas c) { float a = Math.Clamp(0.012f + (float)c.Look.Measured.Grain * 0.35f, 0.014f, 0.026f); bool flat = c.Look.Measured.One > 0.62; return (x, y) => { var k = flat ? c.Base : c.Soft(x, y); return k.Lift(c.Grain(x, y) * a); }; }

    static Shade Linen(Canvas c)
    {
        var warp = Ink.Mix(c.Base, c.T(1), 0.35f); const float s = 4;
        return (x, y) =>
        {
            float u = x + 1.6f * Noise(y / 60, 2), v = y + 1.6f * Noise(x / 60, 5); int i = (int)Floor(u / s), j = (int)Floor(v / s); bool over = ((i + j) & 1) == 0; float fu = Frac(u / s), fv = Frac(v / s);
            float yarn = over ? Hash(i, 1) + 0.8f * Noise(v / 34, i * 1.7f, 3) : Hash(j, 2) + 0.8f * Noise(u / 34, j * 1.7f, 4), round = over ? Sin(PI * fu) : Sin(PI * fv); return Ink.Mix(c.Soft(x, y), over ? warp : c.Base, 0.6f).Lift(0.032f * (yarn - 0.55f) + 0.030f * (round - 0.7f));
        };
    }

    static Shade Leather(Canvas c)
    {
        float s = c.R(1, 11, 17);
        return (x, y) => { var (e, cx, cy, id) = Cells(x + 5 * Noise(x / 40, y / 40), y + 5 * Noise(x / 40, y / 40, 4), s, 0.95f, c.K); float dome = Step(0, s * 0.34f, e), lean = ((cx - x) + (cy - y)) / s; return Ink.Mix(c.Base, c.Soft(x, y), 0.5f).Lift(-0.05f * (1 - dome) + 0.020f * lean * dome + 0.010f * (id - 0.5f) + 0.032f * Clouds(x / 420, y / 420, 3)); };
    }

    static Shade Silk(Canvas c)
    {
        float a = c.R(1, 0.3f, 1.2f), p = c.R(2, 0, 50), w = c.R(3, 170, 270); var sheen = Ink.Mix(c.Hi, c.Accent, 0.35f).Rich(1.15f);
        return (x, y) =>
        {
            var (u, v) = Turn(x, y, a); float n = Noise(u / 420 + p, v / 640), m = Noise(u / 260 - p, v / 460, 6), t = (u + 190 * n) * 2 * PI / w + 1.8f * m, s = 0.5f + 0.5f * Sin(t + 0.7f * Sin(t * 0.5f + v / 300)); float lit = s * s * (3 - 2 * s);
            return Ink.Mix(Ink.Mix(c.Lo, c.Soft(x, y), 0.55f), sheen, lit * 0.8f).Lift(0.05f * Pow(s, 14) - 0.012f);
        };
    }

    static Shade Tartan(Canvas c)
    {
        float set = c.R(1, 190, 280), a = c.R(2) < 0.35f ? PI / 4 : 0; var bands = new List<(float to, Ink ink)>(); float at = 0; int n = 0; while (at < 1) { float w = c.R(10 + n, 0.03f, 0.24f); if (n % 3 == 2) w = 0.022f; at += w; bands.Add((at, n % 3 == 2 ? c.Accent : c.T(n % 3 == 0 ? 0 : 1 + n % 4))); n++; }
        Ink Yarn(float u) { float t = Frac(u / set) * 2; t = t > 1 ? 2 - t : t; foreach (var (to, ink) in bands) if (t <= to) return ink; return c.Base; }
        return (x, y) => { var (u, v) = Turn(x, y, a); int tw = ((int)Floor(u / 2) + (int)Floor(v / 2)) & 3; return Ink.Mix(Yarn(u), Yarn(v + set * 0.3f), tw < 2 ? 0.72f : 0.28f).Lift(tw is 0 or 2 ? 0.006f : -0.006f); };
    }

    static Shade Brushed(Canvas c)
    {
        float a = c.R(1) < 0.75f ? 0 : PI / 2, p1 = c.R(2, 0.1f, 0.5f), p2 = c.R(3, 0.55f, 0.95f); float len = a == 0 ? c.Y : c.X;
        return (x, y) =>
        {
            var (u, v) = a == 0 ? (x, y) : (y, x); float n = 0.6f * Noise(u / 380, v * 0.9f) + 0.5f * Noise(u / 110, v * 0.45f, 5) + 0.35f * (Hash((int)(u / 170 + Hash((int)v, 3) * 9), (int)(v * 1.5f)) - 0.5f), q = v / len + 0.06f * Noise(u / 700, 1), s = Exp(-Pow((q - p1) * 5.5f, 2)) + 0.6f * Exp(-Pow((q - p2) * 9, 2));
            return Ink.Mix(c.Base, c.Soft(x, y), 0.35f).Rich(0.85f).Lift(0.036f * n + 0.095f * s - 0.02f);
        };
    }

    static Shade Carbon(Canvas c)
    {
        float s = c.R(1, 14, 21), a = c.R(2) < 0.5f ? 0 : PI / 4, g = c.R(3, 0.2f, 0.8f);
        return (x, y) =>
        {
            var (u, v) = Turn(x, y, a); int i = (int)Floor(u / s), j = (int)Floor(v / s); bool over = ((i + j) & 3) < 2; float fu = Frac(u / s), fv = Frac(v / s), across = over ? fu : fv, along = over ? fv : fu, thread = 0.008f * Sin(across * PI * 8), gloss = Exp(-Pow((x / c.X + y / c.Y * 0.5f - g - 0.2f) * 2.6f, 2));
            return c.Base.At(Math.Clamp(c.Base.L, 0.18f, 0.225f)).Lift((over ? 0.052f : -0.02f) * (0.4f + gloss) + 0.02f * (Sin(PI * across) - 0.6f) + thread + 0.012f * (along - 0.5f) + 0.05f * gloss - 0.015f);
        };
    }

    static Shade Marble(Canvas c)
    {
        float p = c.R(1, 0, 70), a = c.Angle(2); Ink vein = Ink.Mix(c.Hi.Lift(0.05f), c.Accent.Lift(0.03f), c.Look.Traits.Grey > 0.5 ? 0.25f : 0.55f), dark = c.Lo;
        return (x, y) =>
        {
            var (u, v) = Turn(x / 420, y / 420, a); u *= 0.62f; float qx = Clouds(u + p, v, 4), qy = Clouds(u, v + p, 4, 8), n = Noise(u * 1.4f + 1.5f * qx, v * 1.4f + 1.5f * qy, 15), m = Noise(u * 3.1f + 1.9f * qy, v * 3.1f + 1.4f * qx, 21), t = Pow(1 - Min(1, Abs(n) * 1.25f), 13), f = Pow(1 - Min(1, Abs(m) * 1.4f), 18);
            var k = Ink.Mix(Ink.Mix(c.Base, c.Soft(x, y), 0.5f), dark, Math.Clamp(0.25f + qx * 0.8f, 0, 0.7f)); return Ink.Mix(k, vein, Math.Clamp(t * 0.85f + f * 0.35f, 0, 0.9f));
        };
    }

    static Shade Terrazzo(Canvas c)
    {
        float s = c.R(1, 44, 66); var bed = c.Base.Lift(-0.012f);
        return (x, y) =>
        {
            var k = bed.Lift(0.007f * Noise(x / 1.8f, y / 1.8f)); foreach (var (size, n) in new[] { (s, 1), (s * 0.42f, 5) })
            {
                var (e, cx, cy, id) = Cells(x + 4 * Noise(x / 16, y / 16, n), y, size, 1, c.K + n * 10); if (id < 0.38f) continue; float inset = size * (0.09f + 0.2f * Frac(id * 37)); if (e < inset) continue;
                float w = Frac(id * 91); var chip = w < 0.2f ? c.Accent : c.T(1 + (int)(w * 17) % 4); return Ink.Mix(k, chip.Lift(0.02f * (Frac(id * 53) - 0.3f) + 0.006f * Noise(x / 7, y / 7)), Step(inset, inset + 1.5f * c.Px, e));
            }
            return k;
        };
    }

    static Shade Halftone(Canvas c)
    {
        float s = c.R(1, 9, 15), a = c.R(2, 0.2f, 1.2f); bool flip = c.R(3) < 0.4f; var ink = Ink.Mix(c.Hi, c.Accent, 0.4f);
        return (x, y) =>
        {
            var (u, v) = Turn(x, y, a); float cu = (Floor(u / s) + 0.5f) * s, cv = (Floor(v / s) + 0.5f) * s; var (px, py) = Turn(cu, cv, -a); float t = c.Light(px, py); if (flip) t = 1 - t; float r = s * 0.66f * Sqrt(0.04f + 0.9f * t), d = Sqrt((u - cu) * (u - cu) + (v - cv) * (v - cv));
            var bg = Ink.Mix(c.Base, c.Soft(x, y), 0.6f).Lift(-0.035f); return Ink.Mix(bg, Ink.Mix(c.Sharp(px, py), ink, 0.4f).At(0.255f + 0.075f * t), Step(r + c.Px * 0.7f, r - c.Px * 0.7f, d));
        };
    }

    static Shade Engraving(Canvas c)
    {
        float s = c.R(1, 7, 9.5f), a = c.R(2, -0.6f, 0.6f), bend = c.R(3, 10, 22); var ink = Ink.Mix(c.Hi, c.Accent, 0.3f).At(0.325f);
        return (x, y) => { float t = c.Light(x, y); var (u, v) = Turn(x, y, a); float q = v + bend * t + 7 * Sin(u / 90 + v / 240), f = Abs(Frac(q / s) - 0.5f) * s, w = s * (0.06f + 0.36f * t); return Ink.Mix(c.Soft(x, y).Lift(-0.045f), ink, Step(w + c.Px * 0.6f, w - c.Px * 0.6f, f) * 0.85f); };
    }

    static Shade Pulse(Canvas c)
    {
        float s = c.R(1, 22, 31), high = c.R(2, 120, 180), mid = c.X * c.R(3, 0.42f, 0.62f), wide = c.X * c.R(4, 0.2f, 0.34f); int n = (int)(c.Y / s) + 8, w = (int)c.X + 2; var top = new float[n][]; float p = c.R(5, 0, 90);
        Parallel.For(0, n, i =>
        {
            top[i] = new float[w]; float b = i * s; for (int x = 0; x < w; x++) { float env = Exp(-Pow((x - mid) / wide, 2)) * 1.05f + 0.05f, l = c.Light(x, Min(b, c.Y - 1)), r = 0.55f * Abs(Noise(x / 46f + p, i * 1.9f)) + 0.3f * Abs(Noise(x / 19f - p, i * 2.7f, 4)) + 0.05f * Abs(Noise(x / 7f, i * 3.1f, 8)); top[i][x] = b - high * env * r * (0.55f + l); }
        });
        var line = Ink.Mix(c.Hi, c.Accent, 0.5f).At(0.355f); var fill = c.Base.At(Min(c.Base.L, 0.2f));
        return (x, y) =>
        {
            int xi = Math.Clamp((int)x, 0, w - 2); float fx = x - xi; int last = Math.Min(n - 1, (int)((y + high * 1.8f) / s) + 1);
            for (int i = last; i >= 0 && i * s > y - 3; i--) { float t = top[i][xi] + (top[i][xi + 1] - top[i][xi]) * fx; if (y < t - 1.4f) continue; float steep = Sqrt(1 + (top[i][xi + 1] - top[i][xi]) * (top[i][xi + 1] - top[i][xi])), d = Abs(y - t) / steep; return Ink.Mix(fill, line, Step(1.1f + c.Px * 0.6f, 1.1f - c.Px * 0.6f, d) * 0.9f); }
            return fill;
        };
    }

    static Shade Layers(Canvas c)
    {
        int n = 6; float a = new[] { 0, PI / 2, -0.5f, 0.6f, PI }[(int)(c.R(1) * 5)], span = Abs(c.X * Sin(a)) + Abs(c.Y * Cos(a)), p = c.R(2, 0, 90); var ink = new Ink[n + 1]; for (int i = 0; i <= n; i++) { var k = Ink.Mix(c.T(i / 2), c.T(i / 2 + 1), (i & 1) * 0.5f); ink[i] = k.At(0.155f + 0.17f * i / n).Rich(1.15f); }
        if (c.R(3) < 0.5f) Array.Reverse(ink);
        float Edge(int i, float u) => ((i + 0.6f) / (n + 0.6f) - 0.5f) * span + 58 * Noise(u / 300 + p, i * 5.7f) + 16 * Noise(u / 95 + p, i * 3.3f, 4);
        return (x, y) => { var (u, v) = Turn(x - c.X / 2, y - c.Y / 2, a); int at = 0; float shade = 0; for (int i = 0; i < n; i++) { float d = v - Edge(i, u); if (d > 0) { at = i + 1; shade = 0; } else { shade = Max(shade, Exp(d / 20)); } } float lip = at > 0 ? Exp(-(v - Edge(at - 1, u)) / 1.3f) : 0; return ink[at].Lift(-0.052f * shade + 0.028f * lip); };
    }

    static Shade Watercolour(Canvas c)
    {
        float p = c.R(1, 0, 80); (float x, float y, float r, Ink ink)[] pools = [.. Enumerable.Range(0, 9).Select(i => { float x = c.X * c.R(10 + i, 0, 1), y = c.Y * c.R(30 + i, 0, 1); return (x, y, c.R(50 + i, 150, 380), Ink.Mix(c.Sharp(x, y), i % 3 == 0 ? c.Accent : c.T(i), 0.45f).Rich(1.25f)); })];
        return (x, y) =>
        {
            float wx = 95 * Clouds(x / 230 + p, y / 230, 5), wy = 95 * Clouds(x / 230, y / 230 + p, 5, 9), paper = 0.6f * Noise(x / 2.6f, y / 2.6f, 3) + 0.4f * Noise(x / 6, y / 6, 5); var k = c.Soft(x + wx, y + wy).Lift(0.012f);
            foreach (var (px, py, r, ink) in pools) { float dx = x + wx - px, dy = y + wy - py, d = Sqrt(dx * dx + dy * dy) / r; if (d > 1) continue; float rim = Exp(-(1 - d) * r / 7); k = Ink.Mix(k, ink, (0.4f + 0.3f * d) * Step(1, 1 - 3 / r, d)).Lift(-0.028f * rim * (0.6f + paper)); }
            return k.Lift(0.014f * paper);
        };
    }

    static Shade InkPaper(Canvas c)
    {
        float p = c.R(1, 0, 60), a = c.R(2, 0, PI), w = c.R(3, 62, 96); Ink[] ink = [c.T(0), c.T(1), c.T(0).Lift(0.02f), c.T(2), c.Accent, c.T(1).Lift(-0.03f), c.T(3)];
        return (x, y) =>
        {
            float u = x / 520, v = y / 520, qx = Clouds(u + p, v, 3), qy = Clouds(u, v - p, 3, 6), n = Noise(u + 1.9f * qx, v + 1.9f * qy, 12), t = Turn(x, y, a).u / w + 5.5f * n + 2 * qx, k = Floor(t), f = t - k; int i = (int)(((int)k % 7 + 7) % 7); var ink0 = Ink.Mix(ink[i], ink[(i + 6) % 7], Step(0.06f, 0, f) * 0.5f); return ink0.Lift(0.02f * f - 0.012f - 0.03f * Exp(-f * 16));
        };
    }

    static Shade Contours(Canvas c)
    {
        float p = c.R(1, 0, 70), many = c.R(2, 13, 22); var line = Ink.Mix(c.Hi, c.Accent, 0.35f).At(0.345f); var bold = c.Accent.At(0.35f);
        float Height(float x, float y) => (Clouds(x / 460 + p, y / 460, 3) * 0.9f + 0.55f * c.Soft(x, y).L * 3) * many;
        return (x, y) =>
        {
            float t = Height(x, y), g = Sqrt(Pow(Height(x + 1.5f, y) - t, 2) + Pow(Height(x, y + 1.5f) - t, 2)) / 1.5f + 1e-4f, f = Frac(t), d = Min(f, 1 - f) / g; int k = (int)Round(t); bool main = ((k % 5) + 5) % 5 == 0; float w = main ? 1.3f : 0.75f;
            var ground = Ink.Mix(c.Base, c.Soft(x, y), 0.7f).Lift(-0.03f + 0.012f * Sin(Floor(t) * 0.9f)); return Ink.Mix(ground, main ? bold : line, Step(w + c.Px * 0.7f, w - c.Px * 0.5f, d) * (main ? 0.95f : 0.62f));
        };
    }

    static Shade CutOuts(Canvas c) => (x, y) => { var k = c.Shape(x, y); float above = c.Shape(x - 7, y - 9).L; return k.Lift(-0.5f * Math.Clamp(above - k.L, 0, 0.06f)); };

    static Shade Facets(Canvas c)
    {
        float s = c.R(1, 95, 165); bool flat = c.Look.Kind == Kind.Solid;
        (float, float) P(int i, int j) => ((i + 0.72f * (Hash(i, j, c.K + 1) - 0.5f)) * s, (j + 0.72f * (Hash(i, j, c.K + 2) - 0.5f)) * s);
        return (x, y) =>
        {
            int gi = (int)Floor(x / s), gj = (int)Floor(y / s);
            for (int j = gj - 1; j <= gj + 1; j++) for (int i = gi - 1; i <= gi + 1; i++) for (int h = 0; h < 2; h++)
            {
                var (ax, ay) = P(i, j); var (bx, by) = h == 0 ? P(i + 1, j) : P(i, j + 1); var (dx, dy) = P(i + 1, j + 1); float det = (by - dy) * (ax - dx) + (dx - bx) * (ay - dy); if (Abs(det) < 1e-3f) continue; float u = ((by - dy) * (x - dx) + (dx - bx) * (y - dy)) / det, v = ((dy - ay) * (x - dx) + (ax - dx) * (y - dy)) / det, w = 1 - u - v; if (u < 0 || v < 0 || w < 0) continue;
                float n = Hash(i * 2 + h, j, c.K + 7), tilt = 0.075f * (n - 0.5f), grad = 0.02f * (u - 0.33f), edge = Min(u, Min(v, w)) * s; var k = c.Sharp((ax + bx + dx) / 3, (ay + by + dy) / 3); if (flat) k = Ink.Mix(c.Base, k, 0.4f); return k.Lift(tilt + grad + 0.016f * Exp(-edge / 0.9f));
            }
            return c.Base;
        };
    }

    static Shade Stained(Canvas c)
    {
        float s = c.R(1, 95, 150); var lead = c.Lo.At(0.125f).Rich(0.5f);
        return (x, y) =>
        {
            var (e, cx, cy, id) = Cells(x, y, s, 0.85f, c.K); var k = c.Sharp(cx, cy); k = Ink.Mix(k, c.T((int)(id * 5)), id < 0.35f ? 0.7f : 0.15f).Rich(1.35f); float glow = 1 - Exp(-e / 26), wavy = 0.016f * Noise(x / 26, y / 40, 4) + 0.008f * Noise(x / 7, y / 9, 6);
            return Ink.Mix(lead.Lift(0.06f * Exp(-Pow(e - 1.4f, 2))), k.Lift(0.05f * glow - 0.03f + wavy + 0.02f * (id - 0.5f)), Step(3.0f - c.Px, 3.0f + c.Px, e));
        };
    }

    static Shade Mosaic(Canvas c)
    {
        bool hex = c.R(1) < 0.5f; float s = c.R(2, 20, 30); var grout = c.Lo.At(0.14f);
        return (x, y) =>
        {
            float cx, cy, e; int i, j;
            if (hex)
            {
                float h = s * 0.8660254f; j = (int)Floor(y / h); float best = 1e9f; cx = cy = 0; i = 0; int jj = j; for (int b = j - 1; b <= j + 1; b++) { float o = (b & 1) * s / 2, px = (Round((x - o) / s) * s) + o, py = (b + 0.5f) * h, d = (x - px) * (x - px) + (y - py) * (y - py); if (d < best) (best, cx, cy, i, jj) = (d, px, py, (int)Round((x - o) / s), b); }
                j = jj; float dx = Abs(x - cx), dy = Abs(y - cy); e = s / 2 - Max(dx, dx * 0.5f + dy * 0.8660254f);
            }
            else { i = (int)Floor(x / s); j = (int)Floor(y / s); cx = (i + 0.5f) * s; cy = (j + 0.5f) * s; e = s / 2 - Max(Abs(x - cx), Abs(y - cy)); }
            float n = Hash(i, j, c.K + 3); var k = Ink.Mix(c.Sharp(cx, cy), c.T((int)(n * 40)), n > 0.86f ? 0.6f : 0).Lift(0.045f * (Hash(i, j, c.K + 5) - 0.5f)); float bevel = Exp(-(e - 1.2f) / 1.6f) * (((cy - y) + (cx - x)) / s); return Ink.Mix(grout, k.Lift(0.05f * bevel + 0.012f * (cy - y) / s), Step(1.1f - c.Px * 0.6f, 1.1f + c.Px * 0.6f, e));
        };
    }

    static Shade Retro(Canvas c)
    {
        bool fx = c.R(1) < 0.5f, fy = c.R(2) < 0.5f; float w = c.R(3, 26, 44), inner = c.R(4, 90, 210), cx = c.X * c.R(5, 0.4f, 0.62f), cy = c.Y * c.R(6, 0.42f, 0.62f); int n = 5; var ink = new Ink[n]; for (int i = 0; i < n; i++) ink[i] = Ink.Mix(c.T(1 + i % 4), c.Accent, i / (n - 1f)).Rich(1.2f).At(0.245f + 0.022f * i); if (c.R(7) < 0.5f) Array.Reverse(ink);
        return (x, y) =>
        {
            if (fx) x = c.X - x; if (fy) y = c.Y - y; float d = x < cx ? cy - y : y < cy ? Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) : x - cx, t = (d - inner) / w; if (x < cx && y > cy || t < -0.1f || t > n + 0.1f) return c.Base;
            int k = (int)Floor(t); float f = (t - k) * w; Ink At(int i) => i < 0 || i >= n ? c.Base : ink[i]; return Ink.Mix(At(k - 1), At(k), Step(-c.Px, c.Px, f));
        };
    }

    static Shade Bauhaus(Canvas c)
    {
        float s = c.R(1, 112, 170); Ink Pick(float h) => h < 0.42f ? c.T(0) : h < 0.6f ? c.T(1) : h < 0.74f ? c.T(2) : h < 0.86f ? c.T(3) : c.Accent.Lift(-0.03f);
        return (x, y) =>
        {
            int i = (int)Floor(x / s), j = (int)Floor(y / s); float u = Frac(x / s), v = Frac(y / s), kind = Hash(i, j, c.K + 1); int turn = (int)(Hash(i, j, c.K + 2) * 4); if ((turn & 1) == 1) (u, v) = (v, 1 - u); if (turn >= 2) (u, v) = (1 - u, 1 - v);
            float hb = Hash(i, j, c.K + 3), hf = Hash(i, j, c.K + 4); Ink bg = Pick(hb * 0.75f).Lift(-0.02f), fg = Pick(hf); if (Abs(bg.L - fg.L) < 0.02f) fg = fg.Lift(0.045f); float a = 1.2f * c.Px / s; float In(float d) => Step(a, -a, d); float D(float cx, float cy) => Sqrt((u - cx) * (u - cx) + (v - cy) * (v - cy));
            float m = kind < 0.2f ? In(D(0, 0) - 1) : kind < 0.36f ? In(D(0.5f, 0) - 0.5f) : kind < 0.48f ? In(D(0.5f, 0.5f) - 0.36f) : kind < 0.62f ? In((u + v - 1) * 0.7f) : kind < 0.74f ? Max(In(D(0, 0) - 0.38f), In(D(0, 0) - 1) * (1 - In(D(0, 0) - 0.68f))) : kind < 0.84f ? In(Abs(Frac(v * 4) - 0.5f) / 4 - 0.0625f) : kind < 0.92f ? In(Sqrt(Pow(Frac(u * 4) - 0.5f, 2) + Pow(Frac(v * 4) - 0.5f, 2)) / 4 - 0.055f) : 0;
            return Ink.Mix(bg, fg, m);
        };
    }

    static Shade Pixels(Canvas c)
    {
        float s = c.R(1, 9, 14); int[] bayer = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];
        return (x, y) => { int i = (int)Floor(x / s), j = (int)Floor(y / s); float cx = (i + 0.5f) * s, cy = (j + 0.5f) * s, t = c.Light(cx, cy) * 3.2f, lv = Floor(t), th = (bayer[(j & 3) * 4 + (i & 3)] + 0.5f) / 16; if (t - lv > th) lv++; var k = c.Soft(cx, cy).Rich(1.15f); return k.At(0.17f + 0.045f * lv).Lift(Frac(x / s) * s < 1 || Frac(y / s) * s < 1 ? -0.012f : 0); };
    }

    static Shade Sunburst(Canvas c)
    {
        int n = 2 * (int)c.R(1, 9, 20); float cx = c.X * new[] { 0.5f, 0.08f, 0.95f, 0.3f }[(int)(c.R(2) * 4)], cy = c.Y * new[] { 1.08f, 0.5f, -0.05f }[(int)(c.R(3) * 3)], o = c.R(4), swirl = c.R(5) < 0.4f ? c.R(6, -0.0012f, 0.0012f) : 0; Ink a = c.T(0), b = Distinct(c, a);
        return (x, y) => { float dx = x - cx, dy = y - cy, r = Sqrt(dx * dx + dy * dy) + 0.1f, t = (Atan2(dy, dx) / (2 * PI) + o + swirl * r) * n, f = Abs(Frac(t) - 0.5f) - 0.25f, w = c.Px * n / (2 * PI * r); return Ink.Mix(Ink.Mix(a, b, Step(-w, w, f)), c.Accent, 0.35f * Exp(-r / 170)).Lift(0.035f * Exp(-r / 420) - 0.014f); };
    }

    static Shade Ribbons(Canvas c)
    {
        int n = 6; float a = c.R(1, -0.45f, 0.45f); var set = Enumerable.Range(0, n).Select(i => (y: (i + 0.5f) / n * 1.1f - 0.55f, w: c.R(10 + i, 46, 105), f: c.R(20 + i, 330, 620), p: c.R(30 + i, 0, 6), h: c.R(40 + i, 40, 105), ink: (i == 2 ? c.Accent : c.T(1 + i)).Rich(1.25f).At(0.30f))).ToArray();
        return (x, y) =>
        {
            var (u, v) = Turn(x - c.X / 2, y - c.Y / 2, a); var k = c.Soft(x, y).Lift(-0.045f);
            foreach (var (by, w, f, p, h, ink) in set)
            {
                float t = u / f * 2 * PI * 0.5f + p, twist = Cos(t * 0.8f + p), wide = w * (0.16f + 0.84f * Abs(twist)), d = v - by * c.Y - h * Sin(t); float e = Abs(d) - wide / 2; if (e > 26) continue; if (e > 0) k = k.Lift(-0.035f * Exp(-e / 9)); if (e > c.Px) continue; float q = d / wide; k = Ink.Mix(k, ink.Lift((twist > 0 ? 0.03f : -0.045f) + 0.05f * q * Sign(twist) + 0.03f * Pow(Abs(Sin(t * 1.4f)), 10)), Step(c.Px, -c.Px, e));
            }
            return k;
        };
    }

    /// <summary>A second colour that can be told from the first: the cover's own if it has one, or a lighter or darker shade.</summary>
    static Ink Distinct(Canvas c, Ink a)
    {
        for (int i = 1; i < 5; i++) { var b = c.T(i); if (Abs(b.L - a.L) + 2.2f * Sqrt((b.A - a.A) * (b.A - a.A) + (b.B - a.B) * (b.B - a.B)) > 0.075f) return Abs(b.L - a.L) < 0.02f ? b.Lift(0.02f) : b; }
        return a.Lift(a.L > 0.27f ? -0.05f : 0.05f);
    }
}

/// <summary>Chooses what to wear: a design that suits the cover and has not been seen in a long while.</summary>
public static class Wardrobe
{
    const int Memory = 150; static readonly List<Design> recent = [];
    /// <summary>What was worn lately, oldest first; kept between sessions.</summary>
    public static List<string> Recent { get => [.. recent.Select(d => d.Name)]; set { recent.Clear(); foreach (var n in value) if (Designs.All.FirstOrDefault(d => d.Name == n) is { } d) Remember(recent, d); } }
    /// <summary>What each cover got since the app started, so a song keeps its look.</summary>
    public static readonly Dictionary<string, Design> Worn = [];

    public static Design Pick(string cover, Look look) { if (!Worn.TryGetValue(cover, out var d)) Worn[cover] = d = Choose(look, recent); Remember(recent, d); return d; }
    public static void Remember(List<Design> recent, Design d) { recent.Remove(d); recent.Add(d); if (recent.Count > Memory) recent.RemoveAt(0); }

    /// <summary>Nothing recent, nothing from the family of the last three, and among what is left the best match.</summary>
    public static Design Choose(Look look, IReadOnlyList<Design> recent)
    {
        var fresh = Designs.Rank(look).Where(x => !recent.Contains(x)).ToList(); var near = recent.TakeLast(3).Select(x => x.Family).ToHashSet();
        return fresh.Take(18).FirstOrDefault(x => !near.Contains(x.Family)) ?? fresh[0];
    }
}
