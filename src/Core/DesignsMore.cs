using static System.MathF;
using static Tonearm.Core.Canvas;
using Shade = System.Func<float, float, Tonearm.Core.Ink>;

namespace Tonearm.Core;

// The second part of the collection: scenes, skies, fabrics, music, paintings and geometry.
public static partial class Designs
{
    static Design D(string name, string family, Func<Canvas, Shade> paint, (double, double, double, double, double) fits, double veil, Frame frame, double round, Meter meter, SeekStyle seek, Func<Traits, double>? suits = null)
        => new(name, family, paint) { Fits = fits, Veil = veil, Frame = frame, Round = round, Meter = meter, Seek = seek, Suits = suits };

    static Design[] More() =>
    [
        //                                       solid rough glass blocks mixed
        D("Misty mountains", "Land and sea", Mountains, (0.55, 0.3, 0.45, 0.3, 0.5), 0.25, Frame.Float, 12, Meter.Peaks, SeekStyle.Peaks),
        D("Dunes", "Land and sea", Dunes, (0.5, 0.35, 0.3, 0.3, 0.4), 0.3, Frame.Float, 16, Meter.Swell, SeekStyle.Hills, t => 0.35 * t.Warm),
        D("Moonlit sea", "Land and sea", Sea, (0.4, 0.2, 0.5, 0.1, 0.45), 0.35, Frame.Line, 14, Meter.Moons, SeekStyle.Hills, t => 0.3 * (1 - t.Warm)),
        D("Pine forest", "Land and sea", Pines, (0.45, 0.4, 0.3, 0.2, 0.5), 0.35, Frame.Flush, 5, Meter.Pines, SeekStyle.Pines, t => 0.15 * t.Dark),
        D("Rolling fields", "Land and sea", Fields, (0.35, 0.35, 0.3, 0.45, 0.45), 0.35, Frame.Float, 14, Meter.Flowers, SeekStyle.Slats, t => 0.15 * t.Bright),
        D("Clouds", "Land and sea", CloudBank, (0.45, 0.3, 0.55, 0.1, 0.45), 0.3, Frame.Float, 20, Meter.Balloons, SeekStyle.Hills, t => 0.25 * t.Bright),
        D("Snowflakes", "Land and sea", Snow, (0.45, 0.2, 0.45, 0.2, 0.35), 0.4, Frame.Line, 16, Meter.Stars, SeekStyle.Crystals, t => 0.35 * (1 - t.Warm)),
        D("Bamboo", "Land and sea", Bamboo, (0.4, 0.35, 0.3, 0.3, 0.4), 0.45, Frame.Flush, 6, Meter.Ladder, SeekStyle.Leaves),
        D("Falling leaves", "Land and sea", Leaves, (0.25, 0.4, 0.2, 0.45, 0.5), 0.5, Frame.Float, 13, Meter.Leaves, SeekStyle.Flowers, t => 0.25 * t.Warm + 0.1 * t.Many),
        D("Blossom", "Land and sea", Blossom, (0.4, 0.15, 0.4, 0.45, 0.45), 0.5, Frame.Float, 20, Meter.Flowers, SeekStyle.Flowers, t => 0.2 * t.Bright + 0.1 * t.Vivid),
        D("Lava", "Land and sea", Lava, (0.2, 0.5, 0.35, 0.1, 0.4), 0.5, Frame.Flush, 6, Meter.Flames, SeekStyle.Peaks, t => 0.35 * t.Warm + 0.15 * t.Vivid),
        D("Ice", "Land and sea", Ice, (0.4, 0.25, 0.55, 0.2, 0.35), 0.35, Frame.Line, 2, Meter.Hang, SeekStyle.Crystals, t => 0.4 * (1 - t.Warm)),
        D("Wood", "Land and sea", Wood, (0.4, 0.6, 0.05, 0.2, 0.3), 0.4, Frame.Float, 7, Meter.Area, SeekStyle.Ruler, t => 0.4 * t.Warm),
        D("Coral", "Land and sea", Coral, (0.4, 0.35, 0.3, 0.3, 0.4), 0.55, Frame.Float, 18, Meter.Bubbles, SeekStyle.Twist),
        D("Agate", "Land and sea", Agate, (0.35, 0.3, 0.5, 0.25, 0.5), 0.4, Frame.Line, 18, Meter.Area, SeekStyle.Threads, t => 0.2 * t.Many),

        D("Full moon", "Space and light", Moon, (0.5, 0.45, 0.2, 0.1, 0.4), 0.3, Frame.Line, 20, Meter.Moons, SeekStyle.Moons, t => 0.3 * t.Grey + 0.2 * t.Dark),
        D("Eclipse", "Space and light", Eclipse, (0.55, 0.2, 0.4, 0.2, 0.4), 0.25, Frame.Line, 20, Meter.Sunrise, SeekStyle.Line, t => 0.3 * t.Dark),
        D("Ringed planet", "Space and light", Planet, (0.4, 0.2, 0.45, 0.25, 0.45), 0.25, Frame.Line, 18, Meter.Moons, SeekStyle.Beads, t => 0.15 * t.Dark),
        D("Galaxy", "Space and light", Galaxy, (0.25, 0.25, 0.6, 0, 0.5), 0.3, Frame.Line, 15, Meter.Stars, SeekStyle.Dots, t => 0.2 * t.Dark + 0.2 * t.Sparks + 0.1 * t.Vivid),
        D("Light speed", "Space and light", Warp, (0.35, 0.2, 0.5, 0.1, 0.45), 0.5, Frame.Line, 3, Meter.Slats, SeekStyle.Chevrons, t => 0.25 * t.Dark + 0.15 * t.Sparks),
        D("Lightning", "Space and light", Lightning, (0.4, 0.35, 0.4, 0.1, 0.45), 0.35, Frame.Line, 4, Meter.Bolt, SeekStyle.Heartbeat, t => 0.3 * t.Dark),
        D("Fireworks", "Space and light", Fireworks, (0.1, 0.2, 0.45, 0.2, 0.45), 0.4, Frame.Float, 16, Meter.Sunrise, SeekStyle.Stars, t => 0.35 * t.Sparks + 0.2 * t.Many),
        D("Spotlights", "Space and light", Spots, (0.45, 0.25, 0.45, 0.1, 0.45), 0.3, Frame.Float, 10, Meter.Hang, SeekStyle.Triangles, t => 0.2 * t.Dark + 0.15 * t.Vivid),
        D("Mirror ball", "Space and light", MirrorBall, (0.35, 0.2, 0.45, 0.2, 0.42), 0.35, Frame.Float, 20, Meter.Pixels, SeekStyle.Beads, t => 0.25 * t.Sparks + 0.15 * t.Vivid),
        D("Neon tubes", "Space and light", Neon, (0.4, 0.15, 0.45, 0.45, 0.42), 0.4, Frame.Line, 16, Meter.Bolt, SeekStyle.Line, t => 0.3 * t.Vivid + 0.1 * t.Dark),
        D("Lava lamp", "Space and light", LavaLamp, (0.4, 0.1, 0.5, 0.45, 0.45), 0.35, Frame.Float, 20, Meter.Bubbles, SeekStyle.Shape, t => 0.15 * t.Vivid),
        D("Pool light", "Space and light", Pool, (0.4, 0.15, 0.55, 0.1, 0.42), 0.4, Frame.Float, 18, Meter.Swell, SeekStyle.Threads, t => 0.35 * (1 - t.Warm)),
        D("Oil film", "Space and light", Oil, (0.1, 0.2, 0.6, 0.1, 0.45), 0.35, Frame.Line, 14, Meter.Area, SeekStyle.Twist, t => 0.3 * t.Vivid),
        D("Soap bubbles", "Space and light", Bubbles, (0.4, 0.1, 0.55, 0.2, 0.42), 0.35, Frame.Float, 22, Meter.Bubbles, SeekStyle.Beads, t => 0.2 * t.Bright),
        D("Prism", "Space and light", Prism, (0.45, 0.15, 0.45, 0.35, 0.42), 0.35, Frame.Line, 2, Meter.Diamonds, SeekStyle.Triangles, t => 0.15 * t.Many + 0.15 * t.Dark),
        D("Constellations", "Space and light", Stars, (0.5, 0.25, 0.4, 0.2, 0.42), 0.35, Frame.Line, 10, Meter.Stars, SeekStyle.Stars, t => 0.25 * t.Dark),

        D("Herringbone", "Fabric and hide", Herringbone, (0.45, 0.5, 0.1, 0.4, 0.4), 0.45, Frame.Flush, 4, Meter.Chevrons, SeekStyle.Rope),
        D("Houndstooth", "Fabric and hide", Houndstooth, (0.5, 0.45, 0.05, 0.45, 0.38), 0.6, Frame.Float, 3, Meter.Pixels, SeekStyle.Triangles, t => 0.3 * t.Grey),
        D("Argyle", "Fabric and hide", Argyle, (0.4, 0.3, 0.1, 0.5, 0.42), 0.45, Frame.Float, 8, Meter.Diamonds, SeekStyle.Crystals, t => 0.1 * t.Many),
        D("Polka dots", "Fabric and hide", Polka, (0.45, 0.1, 0.25, 0.55, 0.4), 0.5, Frame.Float, 22, Meter.Dots, SeekStyle.Dots, t => 0.2 * t.Bright),
        D("Knitted", "Fabric and hide", Knit, (0.4, 0.5, 0.1, 0.35, 0.42), 0.5, Frame.Float, 12, Meter.Stitches, SeekStyle.Stitches, t => 0.1 * t.Warm),
        D("Denim", "Fabric and hide", Denim, (0.4, 0.55, 0.1, 0.1, 0.35), 0.35, Frame.Float, 6, Meter.Stitches, SeekStyle.Slats, t => 0.35 * (1 - t.Warm)),
        D("Quilted", "Fabric and hide", Quilt, (0.55, 0.35, 0.25, 0.2, 0.4), 0.45, Frame.Float, 14, Meter.Diamonds, SeekStyle.Beads),
        D("Kente", "Fabric and hide", Kente, (0.15, 0.35, 0.15, 0.55, 0.45), 0.55, Frame.Flush, 2, Meter.Blocks, SeekStyle.Triangles, t => 0.3 * t.Many + 0.15 * t.Warm),
        D("Wax print", "Fabric and hide", WaxPrint, (0.25, 0.25, 0.25, 0.55, 0.45), 0.55, Frame.Float, 18, Meter.Flowers, SeekStyle.Arcs, t => 0.25 * t.Many + 0.1 * t.Vivid),
        D("Camouflage", "Fabric and hide", Camo, (0.3, 0.5, 0.05, 0.45, 0.42), 0.45, Frame.Flush, 3, Meter.Area, SeekStyle.Peaks, t => 0.1 * t.Dark),
        D("Leopard", "Fabric and hide", Leopard, (0.35, 0.5, 0.1, 0.25, 0.4), 0.55, Frame.Float, 15, Meter.Dots, SeekStyle.Halftone, t => 0.3 * t.Warm),
        D("Zebra", "Fabric and hide", Zebra, (0.45, 0.35, 0.25, 0.4, 0.36), 0.55, Frame.Float, 12, Meter.Brush, SeekStyle.Shape, t => 0.35 * t.Grey),
        D("Basket weave", "Fabric and hide", Basket, (0.4, 0.55, 0.05, 0.2, 0.36), 0.5, Frame.Float, 6, Meter.Bricks, SeekStyle.Slats, t => 0.2 * t.Warm),

        D("Piano keys", "Music and city", Piano, (0.5, 0.2, 0.3, 0.35, 0.4), 0.55, Frame.Float, 5, Meter.Keys, SeekStyle.Keys, t => 0.35 * t.Grey),
        D("Sheet music", "Music and city", Score, (0.5, 0.35, 0.2, 0.3, 0.42), 0.55, Frame.Line, 9, Meter.Notes, SeekStyle.Notes, t => 0.2 * t.Bright),
        D("Guitar", "Music and city", Guitar, (0.35, 0.5, 0.2, 0.15, 0.4), 0.4, Frame.Float, 9, Meter.Strings, SeekStyle.Threads, t => 0.3 * t.Warm),
        D("Equaliser wall", "Music and city", Equaliser, (0.35, 0.2, 0.3, 0.4, 0.45), 0.5, Frame.Flush, 2, Meter.Blocks, SeekStyle.Blocks, t => 0.15 * t.Vivid),
        D("Cassette", "Music and city", Cassette, (0.45, 0.2, 0.2, 0.55, 0.42), 0.35, Frame.Float, 10, Meter.Reels, SeekStyle.Film, t => 0.1 * t.Many),
        D("City at night", "Music and city", Skyline, (0.35, 0.3, 0.35, 0.3, 0.48), 0.4, Frame.Flush, 3, Meter.Skyline, SeekStyle.Skyline, t => 0.25 * t.Dark + 0.15 * t.Sparks),
        D("Circuit board", "Music and city", Circuit, (0.5, 0.2, 0.25, 0.4, 0.4), 0.45, Frame.Line, 3, Meter.Pads, SeekStyle.Stations, t => 0.15 * (1 - t.Warm)),
        D("Brick wall", "Music and city", Bricks, (0.35, 0.65, 0, 0.2, 0.4), 0.45, Frame.Flush, 3, Meter.Bricks, SeekStyle.Bricks, t => 0.25 * t.Warm),
        D("Code rain", "Music and city", CodeRain, (0.45, 0.3, 0.2, 0.25, 0.38), 0.6, Frame.Line, 0, Meter.Drips, SeekStyle.Pixels, t => 0.3 * t.Dark + 0.1 * (1 - t.Warm)),
        D("Blueprint", "Music and city", Blueprint, (0.55, 0.15, 0.25, 0.4, 0.36), 0.4, Frame.Line, 0, Meter.Ladder, SeekStyle.Ruler, t => 0.35 * (1 - t.Warm)),
        D("Metro map", "Music and city", Metro, (0.3, 0.1, 0.25, 0.6, 0.45), 0.4, Frame.Float, 12, Meter.Stations, SeekStyle.Stations, t => 0.25 * t.Many),

        D("Brush strokes", "Studio", Strokes, (0.2, 0.55, 0.3, 0.2, 0.62), 0.45, Frame.Float, 8, Meter.Brush, SeekStyle.Rope, t => 0.15 * t.Many),
        D("Pointillism", "Studio", Points, (0.1, 0.45, 0.25, 0.2, 0.62), 0.5, Frame.Float, 18, Meter.Dots, SeekStyle.Beads, t => 0.15 * t.Many + 0.1 * t.Vivid),
        D("Torn paper", "Studio", Torn, (0.35, 0.35, 0.15, 0.6, 0.5), 0.35, Frame.Flush, 4, Meter.Peaks, SeekStyle.Triangles, t => 0.1 * t.Many),
        D("Crumpled paper", "Studio", Crumple, (0.6, 0.6, 0.15, 0.1, 0.35), 0.35, Frame.Flush, 2, Meter.Crystals, SeekStyle.Peaks, t => 0.2 * t.Bright),
        D("Origami", "Studio", Origami, (0.5, 0.15, 0.3, 0.55, 0.42), 0.4, Frame.Float, 2, Meter.Bunting, SeekStyle.Triangles),
        D("Spray paint", "Studio", Spray, (0.25, 0.55, 0.2, 0.3, 0.48), 0.4, Frame.Flush, 10, Meter.Drips, SeekStyle.Bubbles, t => 0.2 * t.Vivid),
        D("Comic", "Studio", Comic, (0.3, 0.15, 0.2, 0.65, 0.42), 0.45, Frame.Line, 6, Meter.Bolt, SeekStyle.Halftone, t => 0.2 * t.Vivid + 0.1 * t.Many),
        D("Eighties confetti", "Studio", Memphis, (0.35, 0.05, 0.3, 0.6, 0.42), 0.5, Frame.Float, 16, Meter.Bunting, SeekStyle.Heartbeat, t => 0.2 * t.Many + 0.1 * t.Bright),
        D("String art", "Studio", Strings, (0.5, 0.2, 0.4, 0.3, 0.42), 0.4, Frame.Line, 8, Meter.Strings, SeekStyle.Twist),
        D("Stretched colours", "Studio", Slits, (0.05, 0.3, 0.4, 0.4, 0.6), 0.4, Frame.Flush, 2, Meter.Thin, SeekStyle.Thin, t => 0.15 * t.Many),

        D("Tumbling blocks", "Geometry", Cubes, (0.5, 0.25, 0.2, 0.55, 0.42), 0.5, Frame.Flush, 2, Meter.Cubes, SeekStyle.Cubes),
        D("Op art", "Geometry", OpArt, (0.5, 0.15, 0.35, 0.45, 0.36), 0.55, Frame.Line, 8, Meter.Diamonds, SeekStyle.Blocks, t => 0.3 * t.Grey),
        D("Zigzag", "Geometry", Zigzag, (0.4, 0.2, 0.25, 0.55, 0.45), 0.4, Frame.Flush, 0, Meter.Chevrons, SeekStyle.Heartbeat, t => 0.1 * t.Many),
        D("Art deco", "Geometry", Deco, (0.55, 0.15, 0.3, 0.45, 0.38), 0.5, Frame.Line, 3, Meter.Fans, SeekStyle.Arcs, t => 0.25 * t.Warm),
        D("Japanese waves", "Geometry", Seigaiha, (0.5, 0.2, 0.35, 0.45, 0.4), 0.5, Frame.Float, 20, Meter.Arcs, SeekStyle.Hills, t => 0.2 * (1 - t.Warm)),
        D("Star lattice", "Geometry", Lattice, (0.5, 0.25, 0.25, 0.5, 0.42), 0.5, Frame.Line, 5, Meter.Stars, SeekStyle.Flowers),
        D("Winding paths", "Geometry", Truchet, (0.45, 0.15, 0.3, 0.55, 0.42), 0.5, Frame.Float, 20, Meter.Twist, SeekStyle.Stations),
        D("Maze", "Geometry", Maze, (0.45, 0.25, 0.1, 0.55, 0.38), 0.5, Frame.Line, 0, Meter.Ladder, SeekStyle.Blocks),
        D("Spirograph", "Geometry", Spiro, (0.5, 0.15, 0.4, 0.3, 0.42), 0.4, Frame.Line, 18, Meter.Twist, SeekStyle.Threads),
        D("Square tunnel", "Geometry", Tunnel, (0.45, 0.15, 0.35, 0.5, 0.42), 0.35, Frame.Flush, 0, Meter.Mirror, SeekStyle.Steps),
    ];

    // ── small helpers ──

    static float In(Canvas c, float d) => Step(c.Px * 0.8f, -c.Px * 0.8f, d); // 1 inside a shape, 0 outside
    static float Len(float x, float y) => Sqrt(x * x + y * y);
    static int Mod(int a, int n) => (a % n + n) % n;
    static float Seg(float x, float y, float ax, float ay, float bx, float by) { float dx = bx - ax, dy = by - ay, t = Math.Clamp(((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy + 1e-6f), 0, 1); return Len(x - ax - t * dx, y - ay - t * dy); }
    static float Box(float x, float y, float w, float h, float r = 0) { float dx = Abs(x) - w + r, dy = Abs(y) - h + r; return Len(Max(dx, 0), Max(dy, 0)) + Min(Max(dx, dy), 0) - r; }
    static Ink Spin(Ink k, float a) => new(k.L, k.A * Cos(a) - k.B * Sin(a), k.A * Sin(a) + k.B * Cos(a));
    static Ink Pal(Canvas c, int i) => Mod(i, 5) == 4 ? c.Accent : c.T(1 + Mod(i, 5));
    static Func<float, float> Table(float to, Func<float, float> f) { var t = new float[(int)to + 4]; for (int i = 0; i < t.Length; i++) t[i] = f(i); return x => { x = Math.Clamp(x, 0, t.Length - 1.01f); int i = (int)x; return t[i] + (t[i + 1] - t[i]) * (x - i); }; }
    static float StarDust(Canvas c, float x, float y, float share = 0.16f)
    {
        float light = 0; for (int s = 0; s < 2; s++) { float size = 17 + 30 * s; int i = (int)Floor(x / size), j = (int)Floor(y / size); if (Hash(i, j, c.K + 60 + s) > share * (1 + s)) continue; float dx = x - (i + 0.2f + 0.6f * Hash(i, j, c.K + 70 + s)) * size, dy = y - (j + 0.2f + 0.6f * Hash(i, j, c.K + 80 + s)) * size, r = 0.7f + 0.5f * s; light += (0.15f + 0.07f * s) * Exp(-(dx * dx + dy * dy) / (r * r)); }
        return light;
    }

    // ── land and sea ──

    static Shade Mountains(Canvas c)
    {
        const int n = 6; float p = c.R(1, 0, 90); var far = Ink.Mix(c.T(1), c.Accent, 0.35f).At(0.335f); var near = c.Lo.At(0.13f); var top = c.Base.At(0.2f);
        var h = Enumerable.Range(0, n).Select(i => Table(c.X, x => c.Y * (0.28f + 0.12f * i) + (150 - 9 * i) * Clouds(x / (440 - 42 * i) + p + i * 9.1f, i * 3.3f, 6, c.K))).ToArray();
        return (x, y) => { var k = Ink.Mix(top, far, Step(0, c.Y * 0.42f, y)); for (int i = 0; i < n; i++) { float d = y - h[i](x), a = Step(-c.Px, c.Px, d); if (a <= 0) continue; float q = (i + 0.7f) / n; var rock = Ink.Mix(far, near, q); k = Ink.Mix(k, Ink.Mix(rock, far, 0.5f * Step(0, 170, d) * (1 - q)).Lift(0.02f * Exp(-d / 2.5f)), a); } return k; };
    }

    static Shade Dunes(Canvas c)
    {
        const int n = 4; var lit = Ink.Mix(c.Hi, c.T(1), 0.4f).Rich(1.15f); var dark = c.Lo; float side = c.R(1) < 0.5f ? 1 : -1; var set = Enumerable.Range(0, n).Select(i => (cx: c.X * (0.15f + 0.7f * Frac(c.R(2) + i * 0.4f)), top: c.Y * (0.26f + 0.17f * i), k: 0.24f + 0.12f * c.R(10 + i), p: c.R(20 + i, 0, 6))).ToArray();
        return (x, y) =>
        {
            var k = Ink.Mix(c.Base.At(0.17f), Ink.Mix(c.Accent, c.T(1), 0.5f).At(0.29f), Step(0, c.Y * 0.5f, y));
            for (int i = 0; i < n; i++)
            {
                var (cx, top, s, p) = set[i]; float dx = x - cx, h = top + Sqrt(dx * dx + 1600) * s - 40 * s + 16 * Noise(x / 190, i * 4.1f), d = y - h, a = Step(-c.Px, c.Px, d); if (a <= 0) continue;
                float path = cx + side * (62 * Sin(d / 105 + p) * Step(0, 130, d) + d * 0.55f), sun = Step(-2 - d * 0.05f, 2 + d * 0.05f, side * (path - x)), rip = Sin((y * 1.3f + x * 0.35f * side + 24 * Noise(x / 150, y / 70, i)) / 5.2f);
                k = Ink.Mix(k, Ink.Mix(dark.At(0.17f + 0.012f * i), lit.At(0.335f - 0.012f * i), sun).Lift(0.010f * rip * (0.35f + 0.65f * sun) - 0.045f * Step(0, 300, d) * sun), a);
            }
            return k;
        };
    }

    static Shade Sea(Canvas c)
    {
        float hy = c.Y * c.R(1, 0.36f, 0.5f), mx = c.X * c.R(2, 0.35f, 0.8f), my = hy - c.R(3, 90, 190), r = c.R(4, 30, 52); var night = c.Lo.At(0.14f); var glow = Ink.Mix(c.Hi, c.Accent, 0.5f).At(0.35f); var water = c.T(1).At(0.19f);
        return (x, y) =>
        {
            if (y < hy) { float d = Len(x - mx, y - my); var k = Ink.Mix(night, c.T(1).At(0.27f), Step(0, hy, y) * 0.8f); k = Ink.Mix(k, glow, 0.45f * Exp(-Max(0, d - r) / 85)); return Ink.Mix(k, glow.At(0.42f), In(c, d - r)).Lift(StarDust(c, x, y, 0.1f)); }
            float z = y - hy + 3, n = Noise(x / (9 + z * 0.34f), 420 / z * 9, c.K) + 0.6f * Noise(x / (5 + z * 0.13f), 300 / z * 21, c.K + 5), way = Exp(-Pow((x - mx) / (34 + z * 0.42f), 2)), spark = Step(0.62f - way * 0.85f, 0.95f - way * 0.6f, n);
            return Ink.Mix(Ink.Mix(c.T(1).At(0.25f), water, Step(0, 170, z)).Lift(0.03f * n * Step(0, 60, z)), glow, spark * (0.16f + 0.84f * way));
        };
    }

    static Shade Pines(Canvas c)
    {
        const int n = 5; var mist = Ink.Mix(c.T(1), c.Hi, 0.4f).At(0.32f); var wood = c.Lo.At(0.13f);
        return (x, y) =>
        {
            var k = Ink.Mix(c.Base.At(0.22f), mist, Step(0, c.Y * 0.5f, y));
            for (int i = 0; i < n; i++)
            {
                float w = 46 + 34 * i, ground = c.Y * (0.52f + 0.15f * i) + 40 * Noise(x / 400, i * 7.7f, c.K), a = Step(-1, 1, y - ground); int cell = (int)Floor(x / w);
                for (int j = cell - 1; j <= cell + 1 && a < 1; j++)
                {
                    if (Hash(j, i, c.K + 3) > 0.85f) continue; float tall = w * (2.1f + 1.7f * Hash(j, i, c.K)), cx = (j + 0.5f + 0.5f * (Hash(j, i, c.K + 1) - 0.5f)) * w, foot = c.Y * (0.52f + 0.15f * i) + 40 * Noise(cx / 400, i * 7.7f, c.K) + 6, d = y - foot + tall; if (d < 0 || d > tall) continue;
                    float tier = tall * 0.105f, q = d / tier, f = Frac(q), half = tall * (0.012f + 0.145f * (Floor(q) * 0.75f + 2.7f * f) * tier / tall) * (1 + 0.25f * (Hash((int)(y / 1.6f), j, 5) - 0.5f)) ; a = Max(a, Step(c.Px, -c.Px, Abs(x - cx) - half));
                }
                if (a > 0) k = Ink.Mix(k, Ink.Mix(Ink.Mix(mist, wood, (i + 0.8f) / n), mist, 0.4f * Step(ground - 70, ground + 90, y) * (1 - i / (float)n)), a);
            }
            return k;
        };
    }

    static Shade Fields(Canvas c)
    {
        const int n = 6; float p = c.R(1, 0, 50); var sky = Ink.Mix(c.Accent, c.T(1), 0.5f).At(0.32f); var h = Enumerable.Range(0, n).Select(i => Table(c.X, x => c.Y * (0.24f + 0.135f * i) + 105 * Noise(x / 470 + p + i * 3.7f, i * 5.3f, c.K))).ToArray();
        return (x, y) =>
        {
            var k = Ink.Mix(sky.At(0.2f), sky, Step(0, c.Y * 0.35f, y));
            for (int i = 0; i < n; i++)
            {
                float d = y - h[i](x), a = Step(-c.Px, c.Px, d); if (a <= 0) continue; float vx = c.X * c.R(10 + i, 0.05f, 0.95f), vy = c.Y * (0.24f + 0.135f * i) - 130, t = (x - vx) / (y - vy + 60) * (7 + 4 * Hash(i, 3)) , w = c.Px * 11 / (y - vy + 60), row = Step(-w, w, Abs(Frac(t) - 0.5f) - 0.25f); var land = Pal(c, i).At(0.2f + 0.02f * (i & 1));
                k = Ink.Mix(k, Ink.Mix(land, land.Lift(Hash(i, 9, c.K) < 0.3f ? 0.012f : 0.055f), row).Lift(0.035f * Exp(-d / 26) - 0.01f), a);
            }
            return k;
        };
    }

    static Shade CloudBank(Canvas c)
    {
        float p = c.R(1, 0, 60); var sky = Ink.Mix(c.Base, c.T(1), 0.5f).At(0.165f).Rich(1.2f); var sun = Ink.Mix(c.Hi, c.Accent, 0.25f).Rich(0.8f);
        float Puff(float x, float y) { float s = 0, a = 0.6f, u = x / 330 + p, v = y / 215; for (int o = 0; o < 5; o++) { s += a * (Abs(Noise(u, v, c.K + o)) * 1.9f - 0.42f); u = u * 2.03f + 3.7f; v = v * 2.03f + 1.3f; a *= 0.5f; } return s + 0.75f * Noise(x / 610 + p, y / 330, c.K + 9); }
        return (x, y) => { float d = Puff(x, y), lit = d - Puff(x + 9, y - 20), body = Step(0.04f, 0.26f, d + 0.25f * (y / c.Y - 0.5f)); return Ink.Mix(sky.Lift(0.05f * y / c.Y), sun.At(0.285f + Math.Clamp(lit * 0.2f, -0.08f, 0.07f)), body); };
    }

    static Shade Snow(Canvas c)
    {
        var s = new Sheet(c, (x, y) => Ink.Mix(c.Base.At(0.17f), c.Soft(x, y).At(0.25f), y / c.Y)); var ice = Ink.Mix(c.Hi, c.Accent, 0.3f).At(0.35f);
        foreach (var (x, y, n) in Sheet.Scatter(c, 118, 1))
        {
            float h = Hash(n, 5, c.K), r = 9 + 66 * h * h * h + 14 * h, turn = Hash(n, 6, c.K) * PI, fade = 0.28f + 0.62f * h, b1 = 0.3f + 0.2f * Hash(n, 7, c.K), b2 = b1 + 0.25f, l1 = 0.22f + 0.2f * Hash(n, 8, c.K), l2 = 0.12f + 0.14f * Hash(n, 9, c.K), core = 0.12f + 0.12f * Hash(n, 10, c.K), th = 0.6f + r * 0.018f;
            s.Stamp(x, y, r + 2, (dx, dy, k) =>
            {
                float q = Len(dx, dy); if (q > r + 2) return k; if (r < 17) return Ink.Mix(k, ice, fade * 0.6f * Step(r * 0.45f, 0, q)); float a = Atan2(dy, dx) + turn, sector = PI / 3; a = Abs(a - Round(a / sector) * sector); float u = q * Cos(a), v = q * Sin(a);
                float d = Min(Seg(u, v, 0, 0, r, 0), Min(Seg(u, v, b1 * r, 0, (b1 + l1 * 0.6f) * r, l1 * r), Seg(u, v, b2 * r, 0, (b2 + l2 * 0.6f) * r, l2 * r))); d = Min(d, Abs(u - core * r)); return Ink.Mix(k, ice, fade * In(c, d - th));
            });
        }
        return s.Done();
    }

    static Shade Bamboo(Canvas c)
    {
        var s = new Sheet(c, (x, y) => Ink.Mix(c.Lo.At(0.14f), c.Soft(x, y).At(0.23f), 0.8f)); var leaf = Ink.Mix(c.T(1), c.Accent, 0.4f);
        for (int layer = 0; layer < 3; layer++) for (int i = 0; i < 16; i++)
        {
            float w = (8 + 7 * layer) * (0.75f + 0.6f * Hash(i, layer, c.K)), x = (i + Hash(i, layer, c.K + 1)) * c.X / 14 - 40, lean = (Hash(i, layer, c.K + 2) - 0.5f) * 0.1f, seg = 105 + 70 * Hash(i, layer, c.K + 3), off = 200 * Hash(i, layer, c.K + 4); if (Hash(i, layer, c.K + 5) > 0.72f) continue; var stalk = Ink.Mix(c.Base, leaf, 0.3f + 0.5f * Hash(i, layer, c.K + 6)).At(0.19f + 0.05f * layer); float my = c.Y / 2, R = c.Y;
            s.Stamp(x, my, R, (dx, dy, k) =>
            {
                float d = dx - dy * lean, e = (dy + off + 4000) / seg, f = Frac(e) * seg, bulge = w * (1 + 0.16f * Exp(-Min(f, seg - f) / 5)); if (Abs(d) > bulge + 1) return Abs(d - 9) < bulge + 8 ? k.Lift(-0.014f) : k;
                float q = d / bulge, node = Exp(-Pow(f - 3, 2) / 3), ring = Exp(-Pow(f - 8, 2) / 9); return Ink.Mix(k, stalk.Lift(0.065f * (1 - q * q) - 0.05f + 0.03f * Exp(-Pow(q + 0.4f, 2) * 18) - 0.06f * node + 0.035f * ring + 0.03f * (f / seg - 0.5f)), In(c, Abs(d) - bulge));
            });
        }
        foreach (var (x, y, n) in Sheet.Scatter(c, 150, 7)) if (Hash(n, 8, c.K) < 0.5f) for (int j = 0; j < 3; j++) Leaf(c, s, x, y, 58 + 30 * Hash(n, j, c.K), 0.10f, 0.6f + j * 0.55f + Hash(n, 9, c.K), leaf.At(0.25f + 0.04f * j), false);
        return s.Done();
    }

    static void Leaf(Canvas c, Sheet s, float x, float y, float len, float fat, float turn, Ink ink, bool veins)
    {
        s.Stamp(x, y, len * 1.05f, (dx, dy, k) =>
        {
            var (u, v) = Turn(dx, dy, turn); float t = (u + len * 0.85f) / (1.7f * len); if (t < -0.18f || t > 1) { return k; } v += len * 0.07f * Sin(t * PI); if (t < 0) return Ink.Mix(k, ink.Lift(-0.03f), In(c, Abs(v) - 1.4f));
            float half = len * fat * 2.1f * Pow(Sin(PI * Pow(t, 0.8f)), 0.85f), d = Abs(v) - half; if (d > 1) return k; float rib = Exp(-Abs(v) / 1.1f), vein = veins ? Exp(-Abs(Frac((t * 1.0f - Abs(v) / len * 0.9f) * 7) - 0.5f) * 20) * 0.5f : 0; return Ink.Mix(k, ink.Lift(0.022f * Sign(v) + 0.045f * (rib + vein) - 0.018f), In(c, d));
        });
    }

    static Shade Leaves(Canvas c)
    {
        var s = new Sheet(c, (x, y) => Ink.Mix(c.Base, c.Soft(x, y), 0.6f).Lift(-0.055f)); foreach (var (x, y, n) in Sheet.Scatter(c, 104, 1)) { float h = Hash(n, 5, c.K); Leaf(c, s, x, y, 34 + 62 * h, 0.17f + 0.12f * Hash(n, 6, c.K), Hash(n, 7, c.K) * 6.3f, Pal(c, (int)(Hash(n, 8, c.K) * 20)).At(0.215f + 0.1f * h), true); }
        return s.Done();
    }

    static Shade Blossom(Canvas c)
    {
        var s = new Sheet(c, (x, y) => Ink.Mix(c.Base, c.Soft(x, y), 0.4f).Lift(-0.045f)); int petals = c.R(1) < 0.55f ? 5 : 6 + (int)(c.R(2) * 5);
        foreach (var (x, y, n) in Sheet.Scatter(c, 96, 1))
        {
            float h = Hash(n, 5, c.K), r = 15 + 52 * h * h + 10 * h, turn = Hash(n, 6, c.K) * 6.3f; var ink = Ink.Mix(Pal(c, (int)(Hash(n, 7, c.K) * 20)), c.Hi, 0.3f).At(0.23f + 0.09f * h); var heart = c.Accent.At(0.35f);
            s.Stamp(x, y, r + 8, (dx, dy, k) =>
            {
                float q = Len(dx, dy), a = Atan2(dy, dx) + turn, f = Abs(Frac(a * petals / (2 * PI)) - 0.5f) * 2, edge = r * (0.58f + 0.42f * Sqrt(1 - f * f * 0.98f)) * (1 - 0.07f * Exp(-f * 14)); if (q > edge + 1) return k.Lift(-0.03f * Exp(-(q - edge) / 3.5f));
                if (q < r * 0.17f) return heart.Lift(-0.03f * Step(0, r * 0.17f, q) + 0.02f * Noise(dx * 1.1f, dy * 1.1f, n)); return Ink.Mix(k, ink.Lift(-0.055f * Exp(-q / (r * 0.28f)) + 0.03f * q / r - 0.045f * Pow(f, 9) + 0.01f * Sin(a * petals * 5)), In(c, q - edge));
            });
        }
        return s.Done();
    }

    static Shade Lava(Canvas c)
    {
        float s = c.R(1, 120, 180); var hot = c.Accent.Rich(1.3f).At(0.37f); var warm = Ink.Mix(c.Accent, c.T(1), 0.3f).Rich(1.4f).At(0.25f); var crust = c.Lo.At(0.14f).Rich(0.6f);
        return (x, y) => { float wx = 34 * Clouds(x / 105, y / 105, 4, c.K), wy = 34 * Clouds(x / 105, y / 105, 4, c.K + 20); var (e, _, _, id) = Cells(x + wx, y + wy, s, 1, c.K); float heat = 0.55f + 0.7f * Noise(x / 260, y / 260, c.K + 3), rock = Clouds(x / 34, y / 34, 4, c.K + 7), core = Exp(-e / (1.5f + 3.5f * Max(0, heat))), halo = Exp(-e / (12 + 22 * Max(0, heat))) * Math.Clamp(heat, 0.15f, 1); return Ink.Mix(Ink.Mix(crust.Lift(0.035f * rock + 0.03f * (id - 0.4f)), warm, halo * 0.8f), hot, core); };
    }

    static Shade Ice(Canvas c)
    {
        var cuts = Enumerable.Range(0, 13).Select(i => { float a = c.R(i * 4 + 1, 0, PI); return (nx: Cos(a), ny: Sin(a), d: c.X * c.R(i * 4 + 2, 0.05f, 0.95f) * Cos(a) + c.Y * c.R(i * 4 + 3) * Sin(a), t: c.R(i * 4 + 4, -1, 1)); }).ToArray(); var white = c.Hi.Rich(0.6f).At(0.355f);
        return (x, y) =>
        {
            float n1 = 3.5f * Noise(x / 38, y / 38, c.K), n2 = 0.5f + Noise(x / 7, y / 7, 3); float tone = 0, line = 0, sx = 0, sy = 0; foreach (var (nx, ny, d, t) in cuts) { float q = x * nx + y * ny - d + n1 * t; float side = q > 0 ? t : -t; tone += side * (0.35f + 0.65f * Exp(-Abs(q) / 170)); sx += nx * side; sy += ny * side; line = Max(line, Exp(-Abs(q) / 1.1f) * (0.45f + 0.5f * Abs(t))); line = Max(line, 0.28f * Exp(-Abs(q) / 13) * n2); }
            return Ink.Mix(c.Soft(x + sx * 30, y + sy * 30).Lift(0.018f * tone + 0.012f * Clouds(x / 90, y / 90, 3)), white, line);
        };
    }

    static Shade Wood(Canvas c)
    {
        bool up = c.R(1) < 0.4f; float w = c.R(2, 96, 150); var light = Ink.Mix(c.Hi, c.T(1), 0.3f); var dark = c.Lo;
        return (x, y) =>
        {
            var (u, v) = up ? (y, x) : (x, y); int j = (int)Floor(v / w); float f = Frac(v / w) * w, joint = 520 + 300 * Hash(j, 1, c.K), u2 = u + joint * Hash(j, 2, c.K); int i = (int)Floor(u2 / joint); float fu = Frac(u2 / joint) * joint, q = Hash(i, j, c.K + 3), o = q * 400;
            float bow = Noise(u / 330 + o, j * 3.1f, 4), centre = (f - w * (0.25f + 0.5f * Hash(i, j, c.K + 4))) / w, ring = Sqrt(centre * centre + 0.02f + Pow((fu / joint - 0.5f) * 0.55f, 2)) * 13 + bow * 1.8f + 0.25f * Noise(u / 60 + o, v / 5), g = Pow(Frac(ring), 2.2f), fine = Noise(u / 70 + o, v * 0.9f, 8);
            return Ink.Mix(light, dark, 0.22f + 0.5f * g + 0.2f * (q - 0.5f)).Lift(0.016f * fine + 0.03f * (Hash(i, j, c.K + 5) - 0.5f) - 0.075f * Exp(-Min(Min(f, w - f), Min(fu, joint - fu)) / 1.5f));
        };
    }

    static Shade Coral(Canvas c)
    {
        const int n = 11; float w = c.R(1, 34, 54), lean = c.R(2, -0.25f, 0.3f); var ray = Enumerable.Range(0, n).Select(i => { float a = i * PI / n + c.R(10 + i, 0, 0.2f); float f = 2 * PI / w * (0.93f + 0.14f * c.R(40 + i)); return (Cos(a) * f, Sin(a) * f, c.R(70 + i, 0, 6.28f)); }).ToArray(); var up = Ink.Mix(c.T(1), c.Accent, 0.4f);
        return (x, y) => { float s = 0; foreach (var (a, b, p) in ray) s += Sin(x * a + y * b + p); s = s / 2.3f + lean; float d = s * w * 0.16f; return Ink.Mix(Ink.Mix(c.Base, c.Soft(x, y), 0.5f).Lift(-0.06f - 0.02f * Step(-6, 0, d)), Ink.Mix(up, c.Sharp(x, y), 0.4f).At(0.265f + 0.055f * Step(0, w * 0.22f, d)), Step(-c.Px, c.Px, d)); };
    }

    static Shade Agate(Canvas c)
    {
        float cx = c.X * c.R(1, 0.35f, 0.8f), cy = c.Y * c.R(2, 0.25f, 0.75f), p = c.R(3, 0, 50), core = c.R(4, 90, 160);
        return (x, y) =>
        {
            float dx = x - cx, dy = (y - cy) * 1.25f, a = 130 * Clouds(x / 260 + p, y / 260, 3, c.K), d = Len(dx, dy) + a + 5 * Noise(x / 16, y / 16); if (d < core) { var (e, _, _, id) = Cells(x, y, 19, 1, c.K); return Ink.Mix(c.Hi, c.Accent, id * 0.8f).At(0.27f + 0.08f * id - 0.05f * Exp(-e / 2)); }
            float t = (d - core) / 23 + 1.3f * Noise(d / 60, 3, c.K); int i = (int)Floor(t); float f = t - i; Ink K(int j) => Ink.Mix(c.T(Mod((int)(Hash(j, 1, c.K) * 50), 5)), c.Accent, Hash(j, 2, c.K) > 0.8f ? 0.8f : 0.1f).Lift(0.06f * (Hash(j, 3, c.K) - 0.5f)); return Ink.Mix(K(i - 1), K(i), Step(0, 0.16f, f)).Lift(0.012f * Sin(d * 1.1f) + 0.04f * Exp(-(d - core) / 6));
        };
    }

    // ── space and light ──

    static Shade Moon(Canvas c)
    {
        float r = c.Y * c.R(1, 0.36f, 0.62f), cx = c.X * (c.R(2) < 0.35f ? c.R(3, 0.05f, 0.25f) : c.R(3, 0.62f, 0.9f)), cy = c.Y * c.R(4, 0.3f, 0.75f); var face = Ink.Mix(c.Hi, c.T(1), 0.35f).Rich(0.8f); var night = c.Lo.At(0.135f);
        return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, d = Len(dx, dy); if (d > r + 1) return Ink.Mix(night, face.At(0.3f), 0.5f * Exp(-(d - r) / 90)).Lift(StarDust(c, x, y)); float light = 0;
            for (int s = 0; s < 4; s++) { float size = r * new[] { 0.62f, 0.33f, 0.17f, 0.08f }[s]; int gi = (int)Floor(x / size), gj = (int)Floor(y / size); for (int j = gj - 1; j <= gj + 1; j++) for (int i = gi - 1; i <= gi + 1; i++) { if (Hash(i, j, c.K + s) > 0.55f) continue; float cr = size * (0.14f + 0.3f * Hash(i, j, c.K + 10 + s)), ex = x - (i + Hash(i, j, c.K + 20 + s)) * size, ey = y - (j + Hash(i, j, c.K + 30 + s)) * size, q = Len(ex, ey) / cr; if (q > 1.25f) continue; float lean = (ex + ey) / (cr * 1.41f) / Max(q, 0.1f); light += q < 0.9f ? 0.05f * lean * Step(0.25f, 0.85f, q) - 0.012f : -0.055f * lean * (1.25f - q) / 0.35f; } }
            float nx = dx / r, ny = dy / r, z = Sqrt(Max(0, 1 - nx * nx - ny * ny)), sun = Math.Clamp(-0.5f * nx - 0.35f * ny + 0.8f * z, 0, 1), sea = Step(-0.05f, 0.25f, Clouds(x / r * 2.2f, y / r * 2.2f, 4, c.K + 50)); return Ink.Mix(night, Ink.Mix(face.At(0.35f), face.At(0.265f), sea).Lift(light + 0.012f * Noise(x / 5, y / 5)), Pow(sun, 0.6f) * In(c, d - r));
        };
    }

    static Shade Eclipse(Canvas c)
    {
        float r = c.Y * c.R(1, 0.17f, 0.27f), cx = c.X * c.R(2, 0.3f, 0.8f), cy = c.Y * c.R(3, 0.35f, 0.6f), at = c.R(4, 0, 6.28f); var sky = c.Lo.At(0.13f); var fire = Ink.Mix(c.Accent, c.Hi, 0.35f).At(0.37f); var outer = c.T(1).Rich(1.4f).At(0.28f);
        return (x, y) => { float dx = x - cx, dy = y - cy, d = Len(dx, dy) + 0.01f, ux = dx / d, uy = dy / d; if (d < r) return sky.At(0.125f + 0.02f * Pow(d / r, 14)); float ray = 0.62f + 0.75f * Noise(ux * 5, uy * 5, c.K) + 0.4f * Noise(ux * 17, uy * 17, c.K + 1) + 0.2f * Noise(ux * 44, uy * 44, c.K + 2), e = d - r, near = Exp(-e / 34), far = Exp(-e / (190 * Max(0.25f, ray))) * Math.Clamp(ray, 0, 1.2f), gem = Exp(-Len(x - cx - r * Cos(at), y - cy - r * Sin(at)) / 20); return Ink.Mix(Ink.Mix(sky, outer, Min(0.95f, far)), fire, Math.Clamp(near * 0.95f + gem, 0, 1)).Lift(StarDust(c, x, y, 0.08f) * (1 - Min(1, far * 2))); };
    }

    static Shade Planet(Canvas c)
    {
        float r = c.Y * c.R(1, 0.24f, 0.36f), cx = c.X * c.R(2, 0.3f, 0.78f), cy = c.Y * c.R(3, 0.35f, 0.62f), tilt = c.R(4, -0.5f, 0.5f), flat = c.R(5, 0.2f, 0.34f); var sky = c.Lo.At(0.135f);
        return (x, y) =>
        {
            var (u, v) = Turn(x - cx, y - cy, tilt); float d = Len(u, v), q = Len(u, v / flat) / r; var k = Ink.Mix(sky, c.T(1).At(0.2f), 0.6f * y / c.Y).Lift(StarDust(c, x, y)); float ring = Step(1.32f, 1.34f, q) * Step(2.25f, 2.22f, q) * (0.5f + 0.4f * Sin(q * 34) * Sin(q * 13) + 0.25f * Noise(q * 40, 1, c.K)) * (Abs(q - 1.86f) < 0.035f ? 0.1f : 1); var ice = Ink.Mix(c.Accent, c.Hi, 0.4f).At(0.345f);
            if (v < 0) k = Ink.Mix(k, ice, Math.Clamp(ring, 0, 1) * 0.85f);
            if (d < r + 1) { float ny = v / r, z = Sqrt(Max(0, 1 - d * d / (r * r))), band = ny * 7 + 0.5f * Noise(u / r * 2.2f, ny * 6, c.K); int i = (int)Floor(band); var gas = Ink.Mix(Pal(c, i + 9), Pal(c, i + 10), Step(0.6f, 1, band - i)).At(0.29f + 0.03f * Hash(i, 2, c.K)); float sun = Math.Clamp(-0.65f * u / r - 0.3f * ny + 0.7f * z, 0, 1), shade = v > 0 && q is > 1.0f and < 1.34f ? 0.65f : 1; k = Ink.Mix(k, Ink.Mix(sky, gas, Pow(sun, 0.7f) * shade), In(c, d - r)); }
            if (v >= 0) k = Ink.Mix(k, ice, Math.Clamp(ring, 0, 1) * 0.85f); return k;
        };
    }

    static Shade Galaxy(Canvas c)
    {
        float cx = c.X * c.R(1, 0.35f, 0.75f), cy = c.Y * c.R(2, 0.35f, 0.65f), tilt = c.R(3, -0.9f, 0.9f), flat = c.R(4, 1.5f, 2.3f), wind = c.R(5) < 0.5f ? 3.1f : -3.1f, size = c.X * 0.23f; var sky = c.Lo.At(0.13f); var arm = c.T(1).Rich(1.5f).At(0.31f); var edge = Ink.Mix(c.T(2), c.Accent, 0.4f).Rich(1.3f).At(0.28f); var core = Ink.Mix(c.Accent, c.Hi, 0.5f).At(0.39f);
        return (x, y) => { var (u, v) = Turn(x - cx, y - cy, tilt); v *= flat; float r = Len(u, v) + 1, a = Atan2(v, u), n = Clouds(x / 75, y / 75, 5, c.K), s = 0.5f + 0.5f * Cos(2 * a - wind * 2 * Log(r / 60) + n * 1.8f), fall = Exp(-r / size), body = Math.Clamp((0.15f + 1.25f * s * s) * (0.75f + 0.9f * n) * fall * 1.6f, 0, 0.95f); var k = Ink.Mix(sky, Ink.Mix(arm, edge, Step(size * 0.4f, size * 1.6f, r)), body); return Ink.Mix(k, core, Math.Clamp(1.2f * Exp(-r / 52), 0, 1)).Lift(StarDust(c, x, y, 0.16f + 0.3f * body)); };
    }

    static Shade Warp(Canvas c)
    {
        float cx = c.X * c.R(1, 0.35f, 0.7f), cy = c.Y * c.R(2, 0.35f, 0.65f); const int n = 420; var sky = c.Lo.At(0.13f);
        return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, r = Len(dx, dy) + 0.1f, a = (Atan2(dy, dx) / (2 * PI) + 0.5f) * n; int i = (int)a; float h = Hash(i, 1, c.K), span = 170 + 520 * Hash(i, 2, c.K), t = Frac((Log(r / 20 + 1) * 210) / span + h), across = Abs(a - i - 0.5f) * 2 * PI * r / n, wide = 0.35f + r / 420 * (0.4f + h);
            float on = Step(wide + c.Px, wide - c.Px * 0.5f, across) * Pow(t, 4) * Step(1, 0.985f, t) * Step(30, 190, r) * (Hash(i, 3, c.K) < 0.62f ? 1 : 0.15f); return Ink.Mix(Ink.Mix(sky, c.T(1).Rich(1.3f).At(0.27f), Exp(-r / 210)), Ink.Mix(Pal(c, i % 7), c.Hi, 0.4f).At(0.36f), Math.Clamp(on * 1.15f + 0.4f * Exp(-r / 26), 0, 1));
        };
    }

    static Shade Lightning(Canvas c)
    {
        var core = new Plate(c); var glow = new Plate(c); int seed = 0; float Rnd() => Hash(++seed, 5, c.K);
        void Bolt(float x, float y, float a, float len, float w, int depth) { while (len > 0 && y < c.Y + 40) { float s = 13 + 22 * Rnd(), b = a + (Rnd() - 0.5f) * 1.5f, u = x + Sin(b) * s, v = y + Cos(b) * s; core.Line(x, y, u, v, w); if (w > 0.6f) glow.Line(x, y, u, v, 0, Min(1, 0.35f + w * 0.25f), 9 + w * 9); (x, y) = (u, v); len -= s; w *= 0.992f; if (depth < 3 && Rnd() < 0.13f) Bolt(x, y, a + (Rnd() < 0.5f ? -1 : 1) * (0.45f + 0.5f * Rnd()), len * (0.25f + 0.35f * Rnd()), w * 0.55f, depth + 1); } }
        for (int i = 0; i < 2 + (int)(c.R(1) * 2); i++) Bolt(c.X * c.R(10 + i, 0.25f, 0.95f), -20, c.R(20 + i, -0.35f, 0.35f), c.Y * c.R(30 + i, 0.8f, 1.5f), 2.1f - 0.5f * i, 0);
        var hot = c.Hi.At(0.39f); var air = Ink.Mix(c.Accent, c.T(1), 0.4f).Rich(1.3f).At(0.315f); return (x, y) => { float n = Clouds(x / 300, y / 190, 5, c.K), g = glow[x, y]; return Ink.Mix(Ink.Mix(c.Lo.At(0.14f), c.T(1).At(0.27f), Math.Clamp(0.3f + n * 1.2f, 0, 1) * (1 - 0.7f * y / c.Y)), air, Min(0.9f, g)) is var k ? Ink.Mix(k, hot, core[x, y]) : default; };
    }

    static Shade Fireworks(Canvas c)
    {
        var p = new Plate(c); for (int b = 0; b < 7; b++)
        {
            float cx = c.X * c.R(b * 7 + 1, 0.06f, 0.96f), cy = c.Y * c.R(b * 7 + 2, 0.1f, 0.62f), r = c.R(b * 7 + 3, 85, 240), drop = c.R(b * 7 + 4, 18, 70); int n = (int)c.R(b * 7 + 5, 26, 62);
            for (int i = 0; i < n; i++) { float a = i * 2 * PI / n + 0.1f * Hash(i, b, c.K), l = r * (0.72f + 0.3f * Hash(i, b, c.K + 1)), from = 0.18f + 0.3f * Hash(i, b, c.K + 2); (float, float) At(float t) { t = from + (1 - from) * t; return (cx + Cos(a) * l * t, cy + Sin(a) * l * t + drop * t * t); } for (int s = 0; s < 6; s++) { var (x, y) = At(s / 6f); var (u, v) = At((s + 1) / 6f); p.Line(x, y, u, v, 0.35f + 0.13f * s, 0.12f + 0.15f * s, 0.8f, b); } var (ex, ey) = At(1); p.Line(ex, ey, ex, ey, 1.5f, 1, 2.6f, b); }
            p.Line(cx, cy, cx, cy, 2, 0.5f, 26, b);
        }
        var low = c.T(1).At(0.21f); return (x, y) => Ink.Mix(Ink.Mix(c.Lo.At(0.13f), low, Step(0.3f, 1, y / c.Y)), Ink.Mix(Pal(c, p.Who(x, y) + 3), c.Accent, 0.25f).Rich(1.25f).At(0.375f), Math.Clamp(p[x, y], 0, 1));
    }

    static Shade Spots(Canvas c)
    {
        var beams = Enumerable.Range(0, 7).Select(i => { float x = c.X * (i + 0.5f) / 7, a = c.R(10 + i, -0.62f, 0.62f); return (x, sx: Sin(a), cy: Cos(a), w: c.R(20 + i, 0.08f, 0.17f), ink: Pal(c, i + 3).Rich(1.35f).At(0.355f)); }).ToArray(); var dark = c.Lo.At(0.13f);
        return (x, y) =>
        {
            var k = Ink.Mix(dark, c.Base.At(0.19f), y / c.Y); float haze = 0.78f + 0.45f * Clouds(x / 210, y / 90, 4, c.K); foreach (var (bx, sx, cy, w, ink) in beams) { float dx = x - bx, dy = y + 26, along = dx * sx + dy * cy, off = Abs(dx * cy - dy * sx) / (9 + along * w); if (along < 0 || off > 1.7f) continue; k = Ink.Mix(k, ink, Math.Clamp(haze * (0.66f * Step(1.05f, 0.75f, off) + 0.2f * Exp(-off * 3)) * Exp(-along / 720) + 0.7f * Exp(-Len(dx, dy) / 16), 0, 0.9f)); }
            return k;
        };
    }

    static Shade MirrorBall(Canvas c)
    {
        float r = c.Y * c.R(1, 0.2f, 0.29f), cx = c.X * c.R(2, 0.25f, 0.8f), cy = c.Y * c.R(3, 0.26f, 0.42f); var dark = c.Lo.At(0.14f); var light = Ink.Mix(c.Hi, c.Accent, 0.5f).At(0.36f);
        return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, d = Len(dx, dy);
            if (d < r) { float ny = dy / r, lat = Asin(ny), z = Sqrt(Max(0, 1 - d * d / (r * r))), row = lat * 22 / PI; int j = (int)Floor(row); int many = Math.Max(4, (int)(44 * Cos((j + 0.5f) * PI / 22))); float col = Atan2(dx / r, z) * many / (2 * PI) + Hash(j, 1); int i = (int)Floor(col); float fx = Abs(Frac(col) - 0.5f), fy = Abs(Frac(row) - 0.5f), h = Hash(i, j, c.K); var k = Ink.Mix(c.Lo, h > 0.55f ? light : Pal(c, (int)(h * 50)), h > 0.86f ? 1 : 0.35f + 0.3f * h).Lift(0.07f * (-0.5f * dx / r - 0.5f * ny)); return Ink.Mix(k, dark, Step(0.41f, 0.46f, Max(fx, fy))); }
            var wall = Ink.Mix(dark, c.Soft(x, y).At(0.23f), Step(0, 500, d) * 0.9f); if (Abs(dx) < 1.4f && dy < 0) return wall.Lift(0.06f); float a = Atan2(dy, dx) * 40 / (2 * PI), l = Log(d / r) * 9; int ai = (int)Floor(a), li = (int)Floor(l); float q = Hash(Mod(ai, 40), li, c.K + 5); if (q > 0.45f) return wall; float ex = Abs(Frac(a) - 0.5f), ey = Abs(Frac(l) - 0.5f), size = 0.16f + 0.14f * Frac(q * 77); return Ink.Mix(wall, Pal(c, (int)(q * 90)).Rich(1.2f).At(0.35f), Step(size + 0.09f, size - 0.03f, Max(ex, ey * 1.15f)) * (0.35f + 0.6f * Frac(q * 31)));
        };
    }

    static Shade Neon(Canvas c)
    {
        var set = Enumerable.Range(0, 8).Select(i => (x: c.X * ((i % 4 + 0.5f) / 4 + 0.09f * c.R(i * 5 + 1, -1, 1)), y: c.Y * ((i / 4 + 0.5f) / 2 + 0.12f * c.R(i * 5 + 2, -1, 1)), r: c.R(i * 5 + 3, 46, 118), a: c.R(i * 5 + 4, 0, 6.28f), kind: (int)(c.R(i * 5 + 5) * 5), ink: Pal(c, i + 4).Rich(1.4f))).ToArray(); var wall = c.Lo.At(0.14f);
        return (x, y) =>
        {
            var k = wall.Lift(0.012f * Noise(x / 6, y / 6)); foreach (var (sx, sy, r, a, kind, ink) in set)
            {
                float dx = x - sx, dy = y - sy; if (Abs(dx) > r + 210 || Abs(dy) > r + 210) continue; var (u, v) = Turn(dx, dy, a); float d;
                if (kind == 0) d = Abs(Len(u, v) - r); else if (kind == 1) { float s = 2 * PI / 3, q = Atan2(v, u); q = Abs(q - Round(q / s) * s); d = Abs(Len(u, v) * Cos(q) - r * 0.55f); if (Len(u, v) * Sin(q) > r * 0.95f) d = Len(d, Len(u, v) * Sin(q) - r * 0.95f); } else if (kind == 2) d = Abs(Box(u, v, r * 0.75f, r * 0.75f, 14)); else if (kind == 3) { float t = Math.Clamp(u, -r, r), w = Sin(t / r * 7) * r * 0.26f; d = Len(u - t, (v - w) * 0.62f); } else d = Min(Seg(u, v, -r, -14, r, -14), Seg(u, v, -r, 14, r, 14));
                k = Ink.Mix(k, ink.At(0.30f), 0.62f * Exp(-d / 34)); k = Ink.Mix(k, ink.At(0.38f), Step(4.2f, 2.2f, d)); k = k.Lift(0.03f * Step(1.6f, 0.4f, d));
            }
            return k;
        };
    }

    static Shade LavaLamp(Canvas c)
    {
        var balls = Enumerable.Range(0, 13).Select(i => (x: c.X * c.R(i * 4 + 1, 0.02f, 0.98f), y: c.Y * c.R(i * 4 + 2, 0.02f, 0.98f), r: c.R(i * 4 + 3, 30, 92), ink: Pal(c, i + 3).Rich(1.25f))).ToArray(); var deep = c.Base.At(0.17f);
        return (x, y) =>
        {
            float f = 0, gx = 0, gy = 0, w = 0, L = 0, A = 0, B = 0; foreach (var (bx, by, r, ink) in balls) { float dx = x - bx, dy = (y - by) * 0.8f, q = r * r / (dx * dx + dy * dy + 40); f += q; gx += dx * q * q; gy += dy * q * q; float m = q * q; w += m; L += ink.L * m; A += ink.A * m; B += ink.B * m; }
            var wax = new Ink(L / w, A / w, B / w); float g = Len(gx, gy) + 1e-5f, edge = Step(0.965f, 1.035f, f), side = -(gx * 0.45f + gy * 0.85f) / g; return Ink.Mix(Ink.Mix(deep, wax, 0.55f * Step(0.35f, 1, f)).Lift(0.03f * (0.5f - y / c.Y)), wax.At(0.285f).Lift(0.055f * side * Exp(-(f - 1) * 1.3f) + 0.02f), edge);
        };
    }

    static Shade Pool(Canvas c)
    {
        float size = c.R(1, 430, 620), time = c.R(2, 20, 60); var light = Ink.Mix(c.Hi, c.Accent, 0.3f).At(0.36f); float tile = c.R(3, 70, 110);
        return (x, y) =>
        {
            float wx = x + 24 * Noise(x / 170, y / 170, c.K), wy = y + 24 * Noise(x / 170, y / 170, c.K + 4), px = wx / size * 2 * PI + 250, py = wy / size * 2 * PI + 250, ix = px, iy = py, s = 1; px = px % (2 * PI) - 250; py = py % (2 * PI) - 250; ix = px; iy = py;
            for (int n = 0; n < 5; n++) { float t = time * (1 - 3.5f / (n + 1)), qx = px + Cos(t - ix) + Sin(t + iy), qy = py + Sin(t - iy) + Cos(t + ix); ix = qx; iy = qy; float a = px / (Sin(ix + t) / 0.005f), b = py / (Cos(iy + t) / 0.005f); s += 1 / Sqrt(a * a + b * b + 1e-9f); }
            s = 1.17f - Pow(s / 5, 1.4f); float v = Math.Clamp(Pow(Abs(s), 8), 0, 1), gx = Abs(Frac((wx + 7 * v) / tile) - 0.5f) * tile, gy = Abs(Frac((wy + 7 * v) / tile) - 0.5f) * tile, grout = Step(1.6f, 0.5f, Min(tile / 2 - gx, tile / 2 - gy)); return Ink.Mix(c.Soft(wx, wy).Lift(-0.03f - 0.035f * grout), light, v * 0.9f);
        };
    }

    static Shade Oil(Canvas c)
    {
        float p = c.R(1, 0, 60); return (x, y) => { float u = x / 520, v = y / 520, qx = Clouds(u + p, v, 3, c.K), qy = Clouds(u, v + p, 3, c.K + 5), t = 9.5f * Noise(u * 1.1f + 1.7f * qx, v * 1.1f + 1.7f * qy, c.K + 9) + 4 * qx; var k = Ink.Mix(c.Accent, c.Sharp(x, y), 0.35f).Rich(1.2f); float sheen = 0.5f + 0.5f * Sin(t * 1.7f); return Spin(k, 1.15f * Sin(t)).At(0.17f + 0.14f * sheen * sheen + 0.035f * Pow(0.5f + 0.5f * Sin(t * 3.4f + 1), 6)); };
    }

    static Shade Bubbles(Canvas c)
    {
        var s = new Sheet(c, (x, y) => c.Soft(x, y).Lift(-0.045f)); foreach (var (x, y, n) in Sheet.Scatter(c, 190, 1))
        {
            float h = Hash(n, 5, c.K), r = 20 + 128 * h * h; if (Hash(n, 6, c.K) > 0.8f) continue; var film = Pal(c, n).Rich(1.4f).At(0.345f);
            s.Stamp(x, y, r + 1, (dx, dy, k) => { float q = Len(dx, dy) / r; if (q > 1 + 1 / r) return k; float rim = Pow(q, 9), a = Atan2(dy, dx); k = Ink.Mix(k, Spin(film, 0.9f * Sin(a * 2 + q * 5)), 0.09f + 0.72f * rim).Lift(-0.012f * (1 - q)); float g1 = Exp(-Pow((q - 0.78f) * 13, 2) - Pow((a + 2.25f) * 2.6f, 2)), g2 = Exp(-Pow((q - 0.8f) * 17, 2) - Pow((a - 0.9f) * 4, 2)); return k.Lift((0.11f * g1 + 0.06f * g2) * Step(1, 0.96f, q)); });
        }
        return s.Done();
    }

    static Shade Prism(Canvas c)
    {
        float s = c.Y * c.R(1, 0.3f, 0.4f), cx = c.X * c.R(2, 0.32f, 0.5f), cy = c.Y * c.R(3, 0.42f, 0.6f), rise = c.R(4, 0.18f, 0.42f); const int n = 6; var ink = Enumerable.Range(0, n).Select(i => Ink.Mix(Pal(c, i + 1), Spin(c.Accent, (i - 2.5f) * 0.5f), 0.55f).Rich(1.25f).At(0.32f)).ToArray(); var dark = c.Lo.At(0.14f); var ray = c.Hi.At(0.36f);
        float ax = cx - s * 0.54f, ay = cy + s * 0.06f, bx = cx + s * 0.55f, by = cy + s * 0.05f;
        return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, tri = Max(0.866f * Abs(dx) - 0.5f * dy, dy) - s * 0.5f; var k = Ink.Mix(dark, c.Base.At(0.19f), 0.8f * Exp(-Len(dx, dy) / (c.X * 0.35f)));
            if (x > bx) { float t = (y - by) / (x - bx) , q = (t + 0.10f) / 0.36f * n; if (q > -0.3f && q < n + 0.3f) { int i = Math.Clamp((int)q, 0, n - 1); float w = c.Px * 1.2f / ((x - bx) * 0.36f / n); k = Ink.Mix(k, Ink.Mix(ink[Math.Max(0, i - 1)], ink[i], Step(-w, w, q - i)), Step(-w, w, q) * Step(n + w, n - w, q) * (0.95f - 0.45f * Step(0, c.X * 0.7f, x - bx))); } }
            if (x < ax) { float d = Abs((y - ay) - (ax - x) * rise) / Sqrt(1 + rise * rise); k = Ink.Mix(k, ray, Step(3.2f, 1.6f, d) + 0.3f * Exp(-d / 13)); }
            if (tri < 1) { float inner = In(c, tri); k = Ink.Mix(k, Ink.Mix(k, c.T(1).At(0.27f), 0.45f).Lift(0.05f * Exp(tri / 22)), inner); if (x > ax && x < bx) { float t = (x - ax) / (bx - ax), mid = ay + (by - ay) * t, half = 2 + 16 * t; k = Ink.Mix(k, ray, 0.4f * Step(half + 2, half - 2, Abs(y - mid))); } }
            return Ink.Mix(k, ray, 0.85f * Step(2.3f, 1.1f, Abs(tri)));
        };
    }

    static Shade Stars(Canvas c)
    {
        var p = new Plate(c); var dot = new Plate(c); float s = c.R(1, 125, 175); int nx = (int)(c.X / s) + 2, ny = (int)(c.Y / s) + 2; (float, float) P(int i, int j) => ((i + 0.15f + 0.7f * Hash(i, j, c.K)) * s, (j + 0.15f + 0.7f * Hash(i, j, c.K + 1)) * s);
        for (int j = -1; j < ny; j++) for (int i = -1; i < nx; i++) { var (x, y) = P(i, j); float h = Hash(i, j, c.K + 2); dot.Line(x, y, x, y, 1.2f + 2.8f * h * h, 1, 1 + 5 * h * h * h); foreach (var (a, b, k) in new[] { (1, 0, 3), (0, 1, 4), (1, 1, 5), (1, -1, 6) }) if (Hash(i, j, c.K + k) < 0.3f) { var (u, v) = P(i + a, j + b); float l = Len(u - x, v - y), g = 9 / l; p.Line(x + (u - x) * g, y + (v - y) * g, u - (u - x) * g, v - (v - y) * g, 0.9f, 1); } }
        var ink = Ink.Mix(c.Hi, c.Accent, 0.5f); return (x, y) => { var k = Ink.Mix(c.Lo.At(0.135f), c.T(1).At(0.25f), Math.Clamp(0.25f + 0.9f * Clouds(x / 420, y / 420, 4, c.K), 0, 0.9f)); return Ink.Mix(Ink.Mix(k, ink.At(0.335f), p[x, y]), ink.At(0.39f), dot[x, y]).Lift(0.6f * StarDust(c, x, y)); };
    }

    // ── fabric and hide ──

    static Shade Herringbone(Canvas c)
    {
        float w = c.R(1, 62, 104), h = c.R(2, 17, 27); return (x, y) => { int i = (int)Floor(x / w); float fx = x - i * w, t = (y + ((i & 1) == 0 ? fx : w - fx) * 0.85f) / h; int j = (int)Floor(t); float f = (t - j) * h * 0.76f, e = Min(Min(f, h * 0.76f - f), Min(fx, w - fx)), q = Hash(i, j, c.K); var k = Ink.Mix(c.Soft(x, y), q > 0.88f ? c.Accent : c.T((int)(q * 40)), q > 0.88f ? 0.5f : 0.4f).Lift(0.055f * (Hash(i, j, c.K + 1) - 0.5f) + ((i & 1) == 0 ? 0.012f : -0.012f)); return k.Lift(0.008f * Noise(fx / 30, t * 9, i) - 0.06f * Exp(-e / 1.2f)); };
    }

    static Shade Houndstooth(Canvas c)
    {
        float s = c.R(1, 9, 15); Ink a = Ink.Mix(c.T(1), c.Hi, 0.4f).At(0.31f), b = c.Lo.At(0.165f); if (Abs(a.L - b.L) < 0.05f) a = a.Lift(0.05f);
        return (x, y) => { int i = (int)Floor(x / s), j = (int)Floor(y / s); bool over = Mod(i + j, 4) < 2, dark = over ? Mod(i, 8) < 4 : Mod(j, 8) < 4; float fx = Frac(x / s), fy = Frac(y / s); return Ink.Mix(c.Soft(x, y), dark ? b : a, 0.8f).At((dark ? b : a).L + 0.018f * ((over ? Sin(PI * fx) : Sin(PI * fy)) - 0.6f)); };
    }

    static Shade Argyle(Canvas c)
    {
        float w = c.R(1, 120, 180), h = w * c.R(2, 1.3f, 1.7f); Ink a = c.T(0), b = Distinct(c, a), d2 = c.T(2); var line = c.Accent.At(0.345f);
        return (x, y) => { float p = x / w + y / h, q = x / w - y / h; int i = (int)Floor(p), j = (int)Floor(q); var k = ((i + j) & 1) == 0 ? a : Mod(i, 2) == 0 ? b : Ink.Mix(b, d2, 0.7f).Lift(-0.02f); float n = w * h / Len(w, h), dash = Frac(y / 13), l1 = Abs(Frac(p) - 0.5f) * n, l2 = Abs(Frac(q) - 0.5f) * n; float rib = 0.007f * Sin(x * 2 * PI / 5) * Sin(y * 2 * PI / 6); k = k.Lift(rib); return Ink.Mix(k, line, 0.85f * Step(1.4f, 0.6f, Min(l1, l2)) * Step(0.62f, 0.56f, dash)); };
    }

    static Shade Polka(Canvas c)
    {
        float s = c.R(1, 74, 120), r = s * c.R(2, 0.2f, 0.33f), a = c.R(3) < 0.5f ? 0 : c.R(4, 0.1f, 0.6f); bool mixed = c.Look.Traits.Many > 0.35f; var one = Distinct(c, c.Base);
        return (x, y) => { var (u, v) = Turn(x, y, a); int j = (int)Floor(v / (s * 0.866f)); float sh = (j & 1) * s / 2; int i = (int)Floor((u - sh) / s); float d = Len(u - sh - (i + 0.5f) * s, v - (j + 0.5f) * s * 0.866f), h = Hash(i, j, c.K); var ink = mixed ? (h > 0.75f ? c.Accent : c.T(1 + (int)(h * 5) % 4)) : h > 0.9f ? c.Accent : one; if (Abs(ink.L - c.Base.L) < 0.035f) ink = ink.At(c.Base.L > 0.25f ? c.Base.L - 0.065f : c.Base.L + 0.065f); return Ink.Mix(c.Base, ink, In(c, d - r)); };
    }

    static Shade Knit(Canvas c)
    {
        float w = c.R(1, 21, 28), h = w * 0.72f; Ink a = c.T(0), b = Distinct(c, a); int pw = 12 + 2 * (int)(c.R(2) * 4), ph = 16 + 2 * (int)(c.R(3) * 5);
        return (x, y) =>
        {
            int i = (int)Floor(x / w); float fx = Abs(Frac(x / w) * 2 - 1), yy = y + fx * h * 0.95f; int j = (int)Floor(yy / h); float fy = Frac(yy / h); int mi = Math.Abs(Mod(i, pw) - pw / 2), mj = Mod(j, ph * 2), mk = Math.Abs(mj % ph - ph / 2), sum = mi + mk; var ink = mj == 0 || mj == 2 ? c.Accent : mj < ph ? (sum == ph / 2 - 1 || sum == 2 ? b : sum < 2 ? c.Accent : a) : (mi + mj) % 4 == 0 ? Ink.Mix(a, b, 0.5f) : a;
            float loop = Sin(PI * Pow(fx, 0.85f)) * Pow(Sin(PI * fy), 0.6f), ply = Sin((fy * 2.2f + fx * 1.5f) * 2 * PI); return ink.Lift(0.055f * loop - 0.04f + 0.007f * ply + 0.006f * Noise(x / 2, y / 2));
        };
    }

    static Shade Denim(Canvas c)
    {
        float seam = c.X * c.R(1, 0.25f, 0.8f), bend = c.R(2, -0.08f, 0.08f), s = c.R(3, 6, 8.5f); var thread = Ink.Mix(c.Accent, c.Hi, 0.3f).At(0.36f); var white = c.Hi.Rich(0.5f).At(0.32f);
        return (x, y) =>
        {
            float t = Frac((x + y * 1.9f) / s), slub = Noise(x / 1.8f, y / 38, 3) + 0.6f * Noise(x / 60, y / 1.6f, 5), fade = Clouds(x / 330, y / 440, 3, c.K); var k = Ink.Mix(c.Base.At(Min(c.Base.L, 0.255f)), white, 0.10f + 0.42f * Step(0.45f, 0.8f, t) + 0.16f * slub + 0.42f * fade); float d = x - seam - (y - c.Y / 2) * bend;
            k = k.Lift(d is > 0 and < 60 ? 0.012f + 0.015f * Noise(y / 22, 1) : 0).Lift(-0.075f * Exp(-Abs(d) / 2) * (d < 0 ? 1.6f : 0.6f)); foreach (float at in new[] { 11f, 23f, 52f }) { float e = Abs(d - at), f = Frac(y / 15 + at); if (e < 4) k = Ink.Mix(k.Lift(-0.03f * Step(4, 1, e)), thread, Step(2.3f, 1.3f, e) * Step(0.7f, 0.62f, f)); } return k;
        };
    }

    static Shade Quilt(Canvas c)
    {
        float s = c.R(1, 92, 140); return (x, y) =>
        {
            float p = (x + y * 0.8f) / s, q = (x - y * 0.8f) / s, fp = Frac(p), fq = Frac(q), puff = Pow(Sin(PI * fp) * Sin(PI * fq), 0.45f), lean = (0.5f - fp) * 0.9f + (fq - 0.5f) * 0.35f, e = Min(Min(fp, 1 - fp), Min(fq, 1 - fq)) * s * 0.78f, u = (p - Round(p)) * s, v = (q - Round(q)) * s, b = Len((u + v) / 2, (u - v) / 1.6f);
            var k = Ink.Mix(c.Base, c.Soft(x, y), 0.55f).Lift(0.05f * puff - 0.05f + 0.06f * lean * puff + 0.018f * Exp(-Pow((fp - 0.3f) * 5, 2) - Pow((fq - 0.62f) * 5, 2))); if (e < 2.4f) k = Ink.Mix(k, c.Accent.At(0.28f), 0.5f * Step(2, 1, Abs(e - 0.2f)) * Step(0.7f, 0.6f, Frac((fp + fq) * s / 11))); return b < 9 ? c.Accent.At(0.31f).Lift(0.05f * (-(u + v) / 2 - (u - v) / 1.6f) / 9) : k;
        };
    }

    static Shade Kente(Canvas c)
    {
        float w = c.R(1, 78, 112); return (x, y) =>
        {
            int i = (int)Floor(x / w); float u = Frac(x / w), hgt = w * 0.92f, yy = y + (i & 1) * hgt * 0.5f; int j = (int)Floor(yy / hgt); float v = Frac(yy / hgt), h = Hash(i & 3, j, c.K); int kind = ((i + j) & 1) == 0 ? (int)(h * 4) : 4; Ink a = Pal(c, (int)(Hash(i & 3, j, c.K + 1) * 30)), b = Pal(c, (int)(Hash(i & 3, j, c.K + 2) * 30) + 1), k; if (Abs(a.L - b.L) < 0.05f) b = b.At(a.L > 0.25f ? 0.17f : 0.32f);
            float m = Abs(u - 0.5f); k = kind switch { 0 => Frac(v * 5) < 0.5f ? a : b, 1 => ((int)(u * 6) + (int)(v * 6) & 1) == 0 ? a : b, 2 => Floor(m * 10) + Floor(Abs(v - 0.5f) * 10) < 4 ? c.Accent : Floor(m * 10) + Floor(Abs(v - 0.5f) * 10) < 6 ? a : b, 3 => Frac(v * 4 + Floor(m * 8) / 8 * 2) < 0.5f ? a : b, _ => Frac(u * 5) < 0.2f ? c.Accent.Lift(-0.03f) : c.T(0).Lift(-0.03f) };
            float thread = 0.008f * Sin(y * 2 * PI / 3.2f) + 0.005f * Sin(x * 2 * PI / 3.2f); return k.Lift(thread - 0.06f * Exp(-Min(u, 1 - u) * w / 1.6f));
        };
    }

    static Shade WaxPrint(Canvas c)
    {
        float s = c.R(1, 210, 290); int petals = 8 + 2 * (int)(c.R(2) * 5); Ink a = c.T(0), b = Distinct(c, a), d1 = c.Lo.At(0.15f), e1 = c.Accent.At(0.32f);
        return (x, y) =>
        {
            int j = (int)Floor(y / s); float sh = (j & 1) * s / 2; int i = (int)Floor((x - sh) / s); float dx = x - sh - (i + 0.5f) * s, dy = y - (j + 0.5f) * s, r = Len(dx, dy) / (s * 0.5f), t = Atan2(dy, dx), f = Abs(Frac(t * petals / (2 * PI)) - 0.5f) * 2, px = c.Px / (s * 0.5f); Ink k;
            if (r < 0.14f) k = e1; else if (r < 0.2f) k = d1; else if (r < 0.56f) k = f < 0.86f * Sin(PI * Math.Clamp((r - 0.18f) / 0.4f, 0, 1)) + 0.05f ? (f < 0.28f ? e1 : b) : d1; else if (r < 0.61f) k = b.Lift(0.03f); else if (r < 0.77f) { float n = 28, g = (Frac(t * n / (2 * PI)) - 0.5f) * 2 * PI * r / n, h = r - 0.69f; k = Len(g, h) < 0.042f ? e1 : d1; } else if (r < 0.83f) k = b.Lift(0.03f); else if (r < 0.93f) k = Frac(t * 44 / (2 * PI)) < 0.5f ? b : a; else { float g = 17, ex = Frac(x / g) - 0.5f, ey = Frac(y / g) - 0.5f; k = Len(ex, ey) < 0.2f ? b.Lift(0.02f) : a.Lift(-0.02f); }
            float crack = Abs(Noise(x / 95, y / 95, c.K) + 0.4f * Noise(x / 26, y / 26, c.K + 2)); return Ink.Mix(k, c.Hi, 0.3f * Step(0.022f, 0.004f, crack)); };
    }

    static Shade Camo(Canvas c)
    {
        Ink[] ink = [c.T(0), c.T(1).Lift(0.02f), Ink.Mix(c.T(2), c.Lo, 0.4f), c.Lo.At(0.155f)]; float p = c.R(1, 0, 50), s = c.R(2, 150, 230);
        return (x, y) => { float N(int k) => Noise(x / s + p + k * 7, y / (s * 0.72f), c.K + k) + 0.34f * Noise(x / (s * 0.36f), y / (s * 0.27f), c.K + 30 + k) + 0.1f * Noise(x / 14, y / 11, c.K + 60 + k); float w = c.Px / s * 2.4f; var k0 = ink[0]; k0 = Ink.Mix(k0, ink[1], Step(0.05f - w, 0.05f + w, N(1))); k0 = Ink.Mix(k0, ink[2], Step(0.16f - w, 0.16f + w, N(2))); return Ink.Mix(k0, ink[3], Step(0.3f - w, 0.3f + w, N(3))).Lift(0.006f * ((((int)(x / 2) + (int)(y / 2)) & 1) - 0.5f)); };
    }

    static Shade Leopard(Canvas c)
    {
        float s = c.R(1, 50, 74); var fur = Ink.Mix(c.Base, c.Soft(c.X / 2, c.Y / 2), 0.4f).At(0.3f); var spot = c.Lo.At(0.145f); var mid = Ink.Mix(fur, c.Accent, 0.4f).At(0.24f);
        return (x, y) => { float wx = x + 9 * Noise(x / 26, y / 26, c.K), wy = y + 9 * Noise(x / 26, y / 26, c.K + 1); var (_, cx, cy, id) = Cells(wx, wy, s, 0.8f, c.K); float r = s * (0.3f + 0.13f * id), d = Len(wx - cx, (wy - cy) * 1.12f) / r, a = Atan2(wy - cy, wx - cx), gap = Noise(Cos(a) * 1.7f + id * 90, Sin(a) * 1.7f, 4), hair = 0.012f * Noise(x / 2.2f, y / 13, 6); var k = Ink.Mix(fur, c.Soft(x, y), 0.35f).Lift(hair + 0.02f * Noise(x / 260, y / 260)); k = Ink.Mix(k, mid.Lift(hair), Step(0.95f, 0.75f, d)); float ring = Step(0.56f, 0.64f, d) * Step(1.08f, 1.0f, d) * Step(-0.2f, -0.08f, gap); if (id < 0.22f) ring = Step(0.62f, 0.5f, d); return Ink.Mix(k, spot.Lift(hair), ring); };
    }

    static Shade Zebra(Canvas c)
    {
        float a = c.R(1, -0.5f, 0.5f) + (c.R(2) < 0.4f ? PI / 2 : 0), w = c.R(3, 62, 96); var light = Ink.Mix(c.Hi, c.T(1), 0.3f).At(0.315f); var dark = c.Lo.At(0.15f);
        return (x, y) => { var (u, v) = Turn(x, y, a); float n = Noise(u / 300, v / 210, c.K), m = Noise(u / 130, v / 120, c.K + 1), t = v + 120 * n + 34 * m, k = Sin(t / w * 2 * PI) + 1.0f * Noise(u / 95, t / 80, c.K + 2) + 0.12f; return Ink.Mix(dark, light, Step(-0.05f, 0.05f, k)).Lift(0.008f * Noise(x / 2, y / 9, 3)); };
    }

    static Shade Basket(Canvas c)
    {
        float s = c.R(1, 54, 84); const int n = 3; return (x, y) => { int i = (int)Floor(x / s), j = (int)Floor(y / s); bool flat = ((i + j) & 1) == 0; float u = Frac(x / s), v = Frac(y / s); if (!flat) (u, v) = (v, u); float strand = v * n; int k = (int)strand; float f = strand - k, q = Hash(flat ? j * n + k : i * n + k, flat ? 1 : 2, c.K); return Ink.Mix(Ink.Mix(c.Base, c.Soft(x, y), 0.5f), c.T(1 + (int)(q * 9) % 3), 0.35f * q).Lift(0.075f * (Sin(PI * f) - 0.62f) + 0.05f * (Sin(PI * u) - 0.6f) + 0.03f * (q - 0.5f) + 0.010f * Noise(u * s / 26, v * s / 1.7f, k)); };
    }

    // ── music and city ──

    static Shade Piano(Canvas c)
    {
        float w = c.R(1, 66, 92), len = c.Y * c.R(2, 0.55f, 0.66f), off = c.R(3, 0, 7); var ivory = Ink.Mix(c.Hi, c.T(1), 0.2f).At(0.325f); var ebony = c.Lo.At(0.135f); int[] sharp = [0, 1, 3, 4, 5];
        return (x, y) =>
        {
            float t = x / w + off; int i = (int)Floor(t); float f = Frac(t) * w; int at = (int)Round(t); float d = Abs(t - at) * w - w * 0.3f; bool black = Array.IndexOf(sharp, Mod(at - 1, 7)) >= 0; float glow = Hash(i, 3, c.K) > 0.86f ? 1 : 0;
            if (y < 13) return c.Accent.At(0.2f + 0.05f * Noise(x / 3, y / 3)); if (black && y < len && d < 1) { float e = -d; var k = ebony.Lift(y > len - 24 ? 0.035f + 0.03f * Exp(-Abs(y - len + 24) / 2) : 0.03f * Exp(-Pow(e - 8, 2) / 9) + 0.022f * Exp(-Pow((y / len - 0.7f) * 4, 2))); return Ink.Mix(ivory.Lift(-0.05f), k, In(c, d)); }
            var key = Ink.Mix(ivory, c.Accent.At(0.31f), glow * 0.75f).Lift(-0.045f * Exp(-(y - 13) / 90) - 0.02f * y / c.Y); if (black && y < len + 14) key = key.Lift(-0.055f * Exp(-Max(0, Max(d, y - len)) / 9)); return key.Lift(-0.13f * Exp(-Min(f, w - f) / 1.2f));
        };
    }

    static Shade Score(Canvas c)
    {
        float gap = c.R(1, 13, 17), block = gap * c.R(2, 11, 13.5f), p = c.R(3, 0, 6), cell = c.R(4, 66, 92); var ink = Ink.Mix(c.Hi, c.T(1), 0.3f).At(0.325f); var note = Ink.Mix(c.Accent, c.Hi, 0.3f).At(0.35f);
        return (x, y) =>
        {
            float yy = y + 30 * Sin(x / 310 + p) + 12 * Sin(x / 137 + p * 2); int row = (int)Floor(yy / block); float v = yy - row * block - block * 0.5f; var k = Ink.Mix(c.Base, c.Soft(x, y), 0.5f).Lift(-0.045f); float a = 0; if (Abs(v) < gap * 2 + 2) { float q = v / gap; a = 0.95f * Step(1.2f, 0.45f, Abs(q - Round(q)) * gap); if (Mod((int)Floor(x / cell), 4) == 0) a = Max(a, 0.6f * Step(1.1f, 0.5f, Frac(x / cell) * cell)); }
            k = Ink.Mix(k, ink, a); int i = (int)Floor(x / cell); float h = Hash(i, row, c.K); if (h > 0.82f) return k; float pitch = Round((Hash(i, row, c.K + 1) - 0.5f) * 8) * gap / 2, dx = x - (i + 0.5f) * cell, dy = v - pitch; var (u, w) = Turn(dx, dy, -0.35f); float head = Len(u / (gap * 0.68f), w / (gap * 0.47f)) - 1, d = head * gap * 0.47f; if (h < 0.18f) d = Max(d, 1.6f - (head + 1) * gap * 0.47f + 0.6f); float sx = dx - (pitch > 0 ? gap * 0.6f : -gap * 0.6f);
            float stem = Max(Abs(sx) - 0.8f, Max(-dy * (pitch > 0 ? 1 : -1) - gap * 3.3f, dy * (pitch > 0 ? 1 : -1))); d = Min(d, stem); if (h > 0.5f) { float ty = pitch > 0 ? dy + gap * 3.3f : gap * 3.3f - dy; if (ty > 0) d = Min(d, Max(Abs(sx - 0.55f * ty) - 1.6f + ty * 0.06f, ty - gap * 1.6f)); } return Ink.Mix(k, note, In(c, d));
        };
    }

    static Shade Guitar(Canvas c)
    {
        float mid = c.Y * 0.5f, half = c.Y * c.R(1, 0.3f, 0.4f), scale = c.X * c.R(2, 1.7f, 2.3f), start = c.R(3, 0, 0.18f); var fret = Enumerable.Range(0, 20).Select(k => (1 - Pow(2, -k / 12f) - start) * scale).ToArray(); var steel = c.Hi.Rich(0.6f).At(0.355f); var wood = c.Base.At(0.18f);
        return (x, y) =>
        {
            float g = Clouds(x / 420, y / 13, 4, c.K), v = (y - mid) / half; Ink k; if (Abs(v) > 1.12f) { k = Ink.Mix(c.T(1), c.Accent, 0.3f).At(0.235f).Lift(0.02f * Noise(x / 500, y / 60, 4) - 0.06f * Exp(-(Abs(v) - 1.12f) * half / 11)); } else k = Ink.Mix(wood, c.T(1).At(0.23f), 0.35f + 0.55f * g).Lift(Abs(v) > 1.095f ? 0.06f : 0);
            if (Abs(v) < 1.12f) { for (int i = 0; i < fret.Length; i++) { float d = x - fret[i]; if (Abs(d) < 14) k = k.Lift(-0.03f * Exp(-Abs(d - 5) / 4)); if (Abs(d) < 4) k = Ink.Mix(k, steel.Lift(-0.012f * Abs(d)), Step(3.2f, 2.2f, Abs(d))); if (i > 0 && i is 3 or 5 or 7 or 9 or 12 or 15 or 17) { float cx = (fret[i] + fret[i - 1]) / 2, dot = i == 12 ? Min(Len(x - cx, y - mid - half * 0.4f), Len(x - cx, y - mid + half * 0.4f)) : Len(x - cx, y - mid); k = Ink.Mix(k, Ink.Mix(c.Hi, c.Accent, 0.4f).At(0.33f + 0.02f * Noise(x / 9, y / 9)), In(c, dot - 13)); } } }
            for (int s = 0; s < 6; s++) { float sy = mid + (s - 2.5f) / 3f * half, r = 1.1f + 0.62f * s, d = y - sy; if (d > r && d < r + 13) k = k.Lift(-0.035f * Exp(-(d - r - 3) * (d - r - 3) / 18)); if (Abs(d) < r + 1) k = Ink.Mix(k, steel.Lift(-0.07f * Pow((d + r * 0.3f) / r, 2) + (s > 2 ? 0.02f * Sin(x * 2 * PI / 2.6f) : 0)), In(c, Abs(d) - r)); } return k;
        };
    }

    static Shade Equaliser(Canvas c)
    {
        float w = c.R(1, 28, 44), h = c.R(2, 11, 16); int rows = (int)(c.Y / h) + 1; var high = Table(c.X / w + 2, i => { float l = 0; for (int j = 0; j < 12; j++) l += c.Light((i + 0.5f) * w, (j + 0.5f) * c.Y / 12); return 0.1f + 0.75f * l / 12 * (0.55f + 0.9f * Hash((int)i, 1, c.K)) + 0.14f * Hash((int)i, 2, c.K); }); Ink low = c.T(1).Rich(1.2f), top = c.Accent.Rich(1.15f), off = c.Lo.At(0.15f);
        return (x, y) => { int i = (int)(x / w), j = (int)((c.Y - y) / h); float t = j / (float)rows, lim = high(i), d = Box(Frac(x / w) * w - w / 2, Frac((c.Y - y) / h) * h - h / 2, w / 2 - 2.2f, h / 2 - 1.8f, 1.5f); bool peak = j == (int)((lim + 0.07f) * rows); var k = t < lim ? Ink.Mix(low, top, t * 1.5f).At(0.2f + 0.15f * t / Max(lim, 0.1f)) : peak ? top.At(0.35f) : off.Lift(0.02f); return Ink.Mix(off, k, In(c, d)); };
    }

    static Shade Cassette(Canvas c)
    {
        float s = Min(c.X / 1000, c.Y / 640) * c.R(1, 0.95f, 1.15f), cx = c.X * c.R(2, 0.5f, 0.62f), cy = c.Y * c.R(3, 0.42f, 0.54f), tilt = c.R(4, -0.22f, 0.22f), left = c.R(5, 0.35f, 1); var body = c.Base.At(0.235f); var card = Ink.Mix(c.Hi, c.T(1), 0.35f).At(0.33f); var bg = c.Soft(cx, cy).At(0.165f); Ink[] bar = [c.T(1).Rich(1.2f).At(0.27f), Ink.Mix(c.T(2), c.Accent, 0.4f).Rich(1.2f).At(0.3f), c.Accent.At(0.335f)];
        return (x, y) =>
        {
            var (u, v) = Turn((x - cx) / s, (y - cy) / s, tilt); float a = c.Px / s, shell = Box(u, v, 400, 250, 22); float I(float d) => Step(a, -a, d); var k = Ink.Mix(bg, c.Soft(x, y), 0.4f).Lift(-0.045f * Exp(-Max(0, Box(u - 14, v - 18, 400, 250, 22)) / 26)); if (shell > a) return k; k = Ink.Mix(k, body.Lift(0.05f * Exp(shell / 3) + 0.006f * Noise(u / 2, v / 2) - 0.03f * v / 250), I(shell));
            float label = Box(u, v + 38, 345, 168, 12); if (label < a) { var p = card; float q = (v + 5) / 27; if (q is > 0 and < 3) p = bar[(int)q]; if (v < -105 && Frac((v + 200) / 31) < 0.055f && Abs(u) < 300) p = c.Lo; k = Ink.Mix(k, p, I(label)); }
            float win = Box(u, v - 18, 215, 56, 26); if (win < a) { var p = c.Lo.At(0.15f); foreach (int side in new[] { -1, 1 }) { float dx = u - side * 140, dy = v - 18, r = Len(dx, dy), tape = side < 0 ? 60 + 85 * left : 60 + 85 * (1.2f - left); if (r < tape + 20) p = c.Lo.At(0.19f + 0.012f * Sin(r * 1.7f)); } if (Abs(u) < 64 && Abs(v - 18) < 30) p = Ink.Mix(p, card, 0.25f); k = Ink.Mix(k, p, I(win)); foreach (int side in new[] { -1, 1 }) { float dx = u - side * 140, dy = v - 18, r = Len(dx, dy), t = Atan2(dy, dx) + side; float hub = r - 41, hole = r - (24 + (Abs(Frac(t * 6 / (2 * PI)) - 0.5f) > 0.36f ? -9 : 0)); k = Ink.Mix(Ink.Mix(k, card, I(hub)), c.Lo.At(0.135f), I(hole)); } }
            float foot = v - 172 - Max(0, (Abs(u) - 235) * 2.2f); if (foot > 0) k = k.Lift(0.022f * Step(0, 3, foot)); foreach (float hx in new[] { -170f, -95f, 95f, 170f }) k = Ink.Mix(k, c.Lo.At(0.135f), I(Len(u - hx, v - 218) - 10)); foreach (var (hx, hy) in new[] { (-378f, -228f), (378f, -228f), (-378f, 228f), (378f, 228f) }) k = Ink.Mix(k, c.Lo.At(0.16f), I(Len(u - hx, v - hy) - 7)); return k;
        };
    }

    static Shade Skyline(Canvas c)
    {
        var glow = Ink.Mix(c.Accent, c.T(1), 0.5f).Rich(1.2f).At(0.32f); var night = c.Lo.At(0.15f); var lamp = Ink.Mix(c.Accent, c.Hi, 0.5f).At(0.385f);
        return (x, y) =>
        {
            var k = Ink.Mix(night, glow, Pow(Step(0, c.Y * 0.85f, y), 1.5f)); for (int l = 0; l < 3; l++)
            {
                float w = 58 + 30 * l; int i = (int)Floor(x / w), found = 0; float foot = 0; for (int j = i - 1; j <= i; j++) { float wide = w * (0.75f + 0.95f * Hash(j, l, c.K)), left = (j + 0.2f * Hash(j, l, c.K + 1)) * w, top = c.Y * (0.30f + 0.16f * l + 0.33f * Pow(Hash(j, l, c.K + 2), 0.8f)); if (x < left || x > left + wide) continue; float mast = Hash(j, l, c.K + 3) > 0.75f && Abs(x - left - wide / 2) < 1.3f ? 46 : 0; if (y < top - mast) continue; found = j * 7 + 100003; foot = top; if (y < top) { found = -1; break; } }
                if (found == 0) continue; var wall = Ink.Mix(glow, night, 0.45f + 0.27f * l).At(0.225f - 0.044f * l); if (found == -1) { k = wall; continue; } float gx = 9 + 2.5f * l, gy = 13 + 3 * l; int a = (int)Floor(x / gx), b = (int)Floor(y / gy); bool on = y > foot + 9 && Hash(a, b, c.K + 10 + l) < 0.1f + 0.24f * Hash(found, b / 3, c.K); float e = Max(Abs(Frac(x / gx) - 0.5f) * gx - gx * 0.27f, Abs(Frac(y / gy) - 0.5f) * gy - gy * 0.27f); k = on ? Ink.Mix(wall, lamp, In(c, e) * (0.45f + 0.5f * Hash(a, b, 4))) : wall.Lift(-0.012f * In(c, e));
            }
            return k;
        };
    }

    static Shade Circuit(Canvas c)
    {
        var p = new Plate(c); var pad = new Plate(c); float g = c.R(1, 17, 23); int nx = (int)(c.X / g) + 2, ny = (int)(c.Y / g) + 2, seed = 0; float Rnd() => Hash(++seed, 9, c.K); var used = new bool[nx, ny]; (int, int)[] dir = [(1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1), (0, -1), (1, -1)]; bool Free(int x, int y) => x >= 0 && y >= 0 && x < nx && y < ny && !used[x, y];
        for (int q = 0; q < 6; q++) { int w = 4 + (int)(Rnd() * 6), h = 4 + (int)(Rnd() * 4), x = (int)(Rnd() * (nx - w)), y = (int)(Rnd() * (ny - h)); for (int j = y - 1; j <= y + h + 1; j++) for (int i = x - 1; i <= x + w + 1; i++) if (i >= 0 && j >= 0 && i < nx && j < ny) used[i, j] = true; for (float v = y * g + 4; v < (y + h) * g - 3; v += 4) pad.Line(x * g + 6, v, (x + w) * g - 6, v, 2.4f, 0.32f); for (int i = x; i <= x + w; i++) { pad.Line(i * g, y * g - 7, i * g, y * g + 1, 2.2f); pad.Line(i * g, (y + h) * g - 1, i * g, (y + h) * g + 7, 2.2f); } }
        for (int t = 0; t < nx * ny / 11; t++) { int x = (int)(Rnd() * nx), y = (int)(Rnd() * ny), d = (int)(Rnd() * 4) * 2, len = 4 + (int)(Rnd() * 20); if (!Free(x, y)) continue; used[x, y] = true; int sx = x, sy = y, n = 0; int id = (int)(Rnd() * 4); for (; n < len; n++) { if (Rnd() < 0.16f) d = Mod(d + (Rnd() < 0.5f ? 1 : -1), 8); var (dx, dy) = dir[d]; if (!Free(x + dx, y + dy)) { d = Mod(d + 1, 8); (dx, dy) = dir[d]; if (!Free(x + dx, y + dy)) break; } p.Line(x * g, y * g, (x + dx) * g, (y + dy) * g, 1.5f, 1, 0, id); x += dx; y += dy; used[x, y] = true; } if (n == 0) continue; pad.Ring(sx * g, sy * g, 4.2f, 1.7f); pad.Ring(x * g, y * g, 4.2f, 1.7f); }
        var copper = Ink.Mix(c.Accent, c.Hi, 0.3f).At(0.35f); return (x, y) => Ink.Mix(Ink.Mix(Ink.Mix(c.Base, c.Soft(x, y), 0.4f).At(0.18f), Pal(c, p.Who(x, y)).At(0.28f), p[x, y]), copper, pad[x, y] * 0.9f);
    }

    static Shade Bricks(Canvas c)
    {
        float w = c.R(1, 84, 118), h = w * 0.36f, lx = c.X * c.R(2, 0.2f, 0.85f), ly = c.Y * c.R(3, 0, 0.4f); var mortar = c.Lo.At(0.155f); return (x, y) =>
        {
            float ux = x + 2 * Noise(x / 11, y / 11, 2), uy = y + 1.8f * Noise(x / 13, y / 13, 4); int j = (int)Floor(uy / h); float sh = (j & 1) * w / 2; int i = (int)Floor((ux - sh) / w); float fx = Frac((ux - sh) / w) * w, fy = Frac(uy / h) * h, e = Min(Min(fx, w - fx), Min(fy, h - fy)), q = Hash(i, j, c.K), light = 0.075f * Exp(-Len(x - lx, y - ly) / 430) - 0.03f, pit = Clouds(x / 9, y / 9, 3, c.K);
            var k = Ink.Mix(c.Soft(x, y), q > 0.9f ? c.Accent : c.T((int)(q * 30)), 0.35f).At(0.25f).Lift(0.05f * (Hash(i, j, c.K + 1) - 0.5f) + light + 0.026f * pit + 0.02f * ((h - fy) - fy) / h); return Ink.Mix(mortar.Lift(light * 0.5f + 0.012f * Noise(x / 2.5f, y / 2.5f)), k, Step(2.2f, 3.8f, e));
        };
    }

    static Shade CodeRain(Canvas c)
    {
        float w = c.R(1, 13, 18), h = w * 1.35f; int rows = (int)(c.Y / h) + 1; var dark = c.Lo.At(0.13f); var ink = Ink.Mix(c.Accent, c.T(1), 0.3f).Rich(1.2f);
        return (x, y) => { int i = (int)Floor(x / w), j = (int)Floor(y / h); float len = 0.35f + 0.9f * Hash(i, 1, c.K), t = Frac(j / (rows * len * 1.3f) + Hash(i, 2, c.K)); float on = Hash(i, 3, c.K) < 0.86f ? Pow(t, 2.4f) : 0; bool head = t > 1 - 1 / (rows * len * 1.3f); float u = Frac(x / w) * 1.3f - 0.15f, v = Frac(y / h) * 1.24f - 0.12f; if (u is < 0 or >= 1 || v is < 0 or >= 1) return dark; int a = (int)(u * 4), b = (int)(v * 6); bool bit = a == (int)(Hash(i, j, c.K + 4) * 4) || b == (int)(Hash(i, j, c.K + 5) * 6) || Hash(i * 4 + a, j * 6 + b, c.K + 6) < 0.22f; return bit ? Ink.Mix(dark, head ? c.Hi.At(0.39f) : ink.At(0.17f + 0.18f * on), head ? 1 : 0.15f + 0.85f * on) : Ink.Mix(dark, ink.At(0.2f), 0.3f * on); };
    }

    static Shade Blueprint(Canvas c)
    {
        var p = new Plate(c); int s = 0; float R(float a, float b) => a + (b - a) * Hash(++s, 3, c.K); void L(float a, float b, float x, float y, float r = 0.8f, float k = 1) => p.Line(a, b, x, y, r, k); void Dash(float a, float b, float x, float y) { float l = Len(x - a, y - b); for (float t = 0; t < l; t += 22) { float e = Min(l, t + 13), e2 = Min(l, t + 17.5f); L(a + (x - a) * t / l, b + (y - b) * t / l, a + (x - a) * e / l, b + (y - b) * e / l, 0.55f, 0.8f); L(a + (x - a) * e2 / l, b + (y - b) * e2 / l, a + (x - a) * e2 / l, b + (y - b) * e2 / l, 0.7f, 0.8f); } }
        for (int q = 0; q < 5; q++)
        {
            float x = c.X * ((q + 0.5f) / 5 + R(-0.05f, 0.05f)), y = c.Y * (q % 2 == 0 ? R(0.18f, 0.4f) : R(0.6f, 0.85f)), r = R(70, 150); Dash(x - r * 1.35f, y, x + r * 1.35f, y); Dash(x, y - r * 1.35f, x, y + r * 1.35f);
            if (R(0, 1) < 0.65f) { p.Ring(x, y, r, 1.2f); p.Ring(x, y, r * 0.72f, 0.7f, 0.8f); p.Ring(x, y, r * 0.24f, 1.2f); int n = 4 + (int)R(0, 5); for (int i = 0; i < n; i++) { float a = i * 2 * PI / n + 0.4f; p.Ring(x + Cos(a) * r * 0.86f * 0.56f, y + Sin(a) * r * 0.56f * 0.86f, r * 0.1f, 0.8f); } if (r > 110) for (int i = 0; i < 28; i++) { float a = i * 2 * PI / 28; L(x + Cos(a) * r, y + Sin(a) * r, x + Cos(a) * (r + 9), y + Sin(a) * (r + 9), 1.1f); } }
            else { float w = r * 1.1f, h = r * 0.7f; L(x - w, y - h, x + w, y - h, 1.2f); L(x + w, y - h, x + w, y + h, 1.2f); L(x + w, y + h, x - w, y + h, 1.2f); L(x - w, y + h, x - w, y - h, 1.2f); L(x - w * 0.6f, y - h, x - w * 0.6f, y + h); L(x + w * 0.6f, y - h, x + w * 0.6f, y + h); p.Ring(x, y, h * 0.55f, 0.9f); for (float t = -w; t < -w * 0.6f; t += 9) L(x + t, y + h, x + Min(t + h * 0.5f, -w * 0.6f), y + h - Min(h * 0.5f, -w * 0.6f - t), 0.45f, 0.7f); }
            float top = y - r * 1.5f; L(x - r, top, x + r, top, 0.6f, 0.9f); foreach (int e in new[] { -1, 1 }) { L(x + e * r, top - 7, x + e * r, top + 14, 0.6f, 0.9f); L(x + e * r, top, x + e * (r - 10), top - 3.5f, 0.8f); L(x + e * r, top, x + e * (r - 10), top + 3.5f, 0.8f); }
        }
        var paper = Ink.Mix(c.Base, c.T(1), 0.3f).At(0.215f).Rich(1.2f); var line = Ink.Mix(c.Hi, c.Accent, 0.2f).At(0.36f); return (x, y) => { float m = 20, g1 = Min(Frac(x / m), Frac(y / m)) * m, g5 = Min(Frac(x / 100), Frac(y / 100)) * 100; return Ink.Mix(paper.Lift(0.012f * Clouds(x / 260, y / 260, 3, c.K) + (g5 < 1.2f ? 0.04f : g1 < 1 ? 0.017f : 0)), line, p[x, y] * 0.9f); };
    }

    static Shade Metro(Canvas c)
    {
        var line = new Plate(c); var stop = new Plate(c); var hole = new Plate(c); float g = c.R(1, 62, 84); int nx = (int)(c.X / g) + 2, ny = (int)(c.Y / g) + 2; (int, int)[] dir = [(1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1), (0, -1), (1, -1)]; int s = 0; float Rnd() => Hash(++s, 8, c.K);
        for (int q = 0; q < 8; q++) { bool across = q % 2 == 0; int x = across ? -1 : 1 + (int)(Rnd() * (nx - 2)), y = across ? 1 + (int)(Rnd() * (ny - 2)) : -1, main = across ? 0 : 2, d = main; for (int n = 0; n < 40 && x <= nx && y <= ny && y >= -1; n++) { if (Rnd() < 0.42f) d = d == main ? Mod(main + (Rnd() < 0.5f ? 1 : -1), 8) : main; var (dx, dy) = dir[d]; float o = (q - 3.5f) * 1.2f; line.Line(x * g + o, y * g + o, (x + dx) * g + o, (y + dy) * g + o, 5.4f, 1, 0, q); if (Rnd() < 0.45f) { float t = Rnd() < 0.5f ? 0 : 0.5f, px = (x + dx * t) * g + o, py = (y + dy * t) * g + o; stop.Line(px, py, px, py, 10); hole.Line(px, py, px, py, 5.8f); } x += dx; y += dy; } }
        var paper = Ink.Mix(c.Base, c.Soft(c.X / 2, c.Y / 2), 0.3f).At(Math.Clamp(c.Base.L - 0.05f, 0.155f, 0.2f)); var white = c.Hi.Rich(0.7f).At(0.37f); return (x, y) => Ink.Mix(Ink.Mix(Ink.Mix(paper, Pal(c, line.Who(x, y) + 4).Rich(1.25f).At(0.27f + 0.015f * (line.Who(x, y) % 4)), line[x, y]), white, stop[x, y]), paper.Lift(-0.02f), hole[x, y]);
    }

    // ── studio ──

    static Shade Strokes(Canvas c)
    {
        var s = new Sheet(c, (x, y) => c.Soft(x, y).Lift(-0.03f)); foreach (var (size, k) in new[] { (74f, 1), (50f, 2), (34f, 3) }) foreach (var (x, y, n) in Sheet.Scatter(c, size, k))
        {
            float a = 2.6f * Noise(x / 330, y / 330, c.K + 9) + c.R(3, 0, 3), len = size * (0.85f + 0.55f * Hash(n, 5, c.K + k)), w = size * (0.2f + 0.12f * Hash(n, 6, c.K + k)); var ink = c.Sharp(x, y).Rich(1.2f).Lift(0.06f * (Hash(n, 7, c.K + k) - 0.45f)); if (Hash(n, 8, c.K + k) > 0.93f) ink = Ink.Mix(ink, c.Accent, 0.7f);
            s.Stamp(x, y, len + 3, (dx, dy, under) => { var (u, v) = Turn(dx, dy, a); v += u * u / len * 0.14f; float t = u / len; if (Abs(t) > 1 || Abs(v) > w) return under; float hair = Noise(v * 0.75f + n, u / 60, k), ragged = Abs(t) + 0.16f * hair, e = Step(1, 0.9f, ragged) * Step(w, w - 1.6f, Abs(v)); return Ink.Mix(under, ink.Lift(0.026f * hair + 0.032f * Exp(-Abs(v + w * 0.8f) / 1.6f) - 0.03f * Exp(-Abs(v - w * 0.8f) / 1.6f)), e * 0.95f); });
        }
        return s.Done();
    }

    static Shade Points(Canvas c)
    {
        var s = new Sheet(c, (x, y) => c.Soft(x, y).Lift(-0.055f)); for (int k = 1; k <= 3; k++) foreach (var (x, y, n) in Sheet.Scatter(c, 19 + 3 * k, k)) { float r = 4.5f + 5 * Hash(n, 5, c.K + k); var ink = Spin(c.Sharp(x, y), (Hash(n, 6, c.K + k) - 0.5f) * 1.5f).Rich(1.35f).Lift(0.1f * (Hash(n, 7, c.K + k) - 0.4f)); if (Hash(n, 8, c.K + k) > 0.95f) ink = c.Accent.At(0.35f); s.Stamp(x, y, r + 1, (dx, dy, u) => { float d = Len(dx, dy * 1.08f) - r; return d > 1 ? u : Ink.Mix(u, ink.Lift(0.012f * (-dx - dy) / r), In(c, d) * 0.92f); }); }
        return s.Done();
    }

    static Shade Torn(Canvas c)
    {
        var s = new Sheet(c, (x, y) => c.T(0).Lift(-0.03f)); for (int i = 0; i < 9; i++)
        {
            float x = c.X * c.R(i * 6 + 1, 0, 1), y = c.Y * c.R(i * 6 + 2, 0, 1), w = c.X * c.R(i * 6 + 3, 0.13f, 0.3f), h = c.Y * c.R(i * 6 + 4, 0.13f, 0.32f), a = c.R(i * 6 + 5, -0.5f, 0.5f), R = Len(w, h) + 30; int q = i, kind = (int)(c.R(i * 6 + 6) * 5); var ink = Ink.Mix(Pal(c, i), c.Sharp(x, y), 0.3f).Lift(0.03f * (i % 3 - 1)); var core = Ink.Mix(c.Hi, ink, 0.3f).At(0.35f);
            s.Stamp(x, y, R, (dx, dy, k) => { var (u, v) = Turn(dx, dy, a); float rag = 11 * Clouds(u / 55 + q * 9, v / 55, 4, c.K), d = Box(u, v, w, h) + rag, f = d + 5 + 4 * Noise(u / 9, v / 9, q); if (d > 0) return k.Lift(-0.05f * Exp(-d / 9)); var p = ink; if (kind == 1 && Frac(v / 26) < 0.42f) p = p.Lift(0.03f); if (kind == 2 && Len(Frac(u / 24) - 0.5f, Frac(v / 24) - 0.5f) < 0.22f) p = p.Lift(-0.04f); if (kind == 3 && (Frac(u / 30) < 0.05f || Frac(v / 30) < 0.05f)) p = p.Lift(0.03f); p = p.Lift(0.008f * Noise(u / 2, v / 2)); return Ink.Mix(Ink.Mix(k, core.Lift(0.02f * Noise(u / 3, v / 3)), Step(0, -1, d)), p, Step(0.5f, -0.7f, f)); });
        }
        return s.Done();
    }

    static Shade Crumple(Canvas c)
    {
        float s = c.R(1, 150, 230); return (x, y) => { float L = 0, wx = x + 16 * Noise(x / 60, y / 60, c.K), wy = y + 16 * Noise(x / 60, y / 60, c.K + 1), size = s, amp = 1; for (int o = 0; o < 2; o++) { var (e, cx, cy, id) = Cells(wx, wy, size, 1, c.K + o * 5); float a = id * 6.28f; L += amp * (0.075f * ((wx - cx) * Cos(a) + (wy - cy) * Sin(a)) / size * 1.6f + 0.028f * (Frac(id * 37) - 0.5f) + 0.026f * Exp(-e / 2.2f) - 0.02f * Exp(-Abs(e - 5) / 3)); size *= 0.38f; amp *= 0.62f; } return Ink.Mix(c.Base, c.Soft(x, y), 0.45f).Lift(L + 0.005f * Noise(x / 2, y / 2)); };
    }

    static Shade Origami(Canvas c)
    {
        float s = c.R(1, 120, 190); return (x, y) =>
        {
            int i = (int)Floor(x / s), j = (int)Floor(y / s); float u = Frac(x / s) - 0.5f, v = Frac(y / s) - 0.5f; if (((i + j) & 1) == 1) u = -u; int q = u > 0 ? (v > 0 ? 0 : 1) : v > 0 ? 3 : 2; float a = Abs(u), b = Abs(v); if ((q & 1) == 1) (a, b) = (b, a); bool blade = a > b; float h = Hash(i, j, c.K); var up = Ink.Mix(Pal(c, (int)(h * 40)), c.Accent, h > 0.8f ? 0.7f : 0); var down = c.T(0);
            float light = new[] { 0.045f, -0.005f, -0.045f, 0.015f }[q], fold = Exp(-Abs(a - b) * s / 1.4f), t = blade ? b / Max(a, 0.01f) : a / Max(b, 0.01f); return (blade ? up.Lift(light + 0.045f * (t - 0.5f)) : down.Lift(-0.02f + light * 0.45f - 0.055f * Pow(t, 5))).Lift(0.03f * fold * (blade ? 1 : 0) - 0.05f * Exp(-Min(0.5f - Abs(u), 0.5f - Abs(v)) * s / 1.3f));
        };
    }

    static Shade Spray(Canvas c)
    {
        var s = new Sheet(c, (x, y) => Ink.Mix(c.Base, c.Soft(x, y), 0.3f).Lift(-0.05f + 0.012f * Clouds(x / 40, y / 40, 4, c.K))); for (int i = 0; i < 15; i++)
        {
            float x = c.X * c.R(i * 5 + 1), y = c.Y * c.R(i * 5 + 2, 0, 0.85f), r = c.R(i * 5 + 3, 45, 190), run = c.R(i * 5 + 4, 90, 330); var ink = Pal(c, i + 4).Rich(1.3f).At(0.25f + 0.075f * c.R(i * 5 + 5)); int q = i;
            s.Stamp(x, y, r * 1.5f, (dx, dy, k) => { float d = Len(dx, dy) / r, mist = Step(1.05f, 0.35f, d), dots = Hash((int)((dx + 999) / 1.7f), (int)((dy + 999) / 1.7f), c.K + q) < Pow(Max(0, 1.5f - d), 2) * 0.34f ? 0.8f : 0; return Ink.Mix(k, ink, Max(mist * 0.92f, dots)); });
            for (int j = 0; j < 4; j++) { float px = x + (Hash(i, j, c.K) - 0.5f) * r * 1.1f, l = run * (0.35f + 0.65f * Hash(i, j, c.K + 1)), w = 1.8f + 2.4f * Hash(i, j, c.K + 2); s.Stamp(px, y + l / 2 + r * 0.25f, l / 2 + 8, (dx, dy, k) => { float t = Math.Clamp(dy, -l / 2, l / 2), tip = Len(dx, dy - l / 2) - w * 1.7f, d = Min(Len(dx, dy - t) - w * (0.75f + 0.25f * t / l), tip); return Ink.Mix(k, ink.Lift(0.02f * (-dx) / w), In(c, d)); }); }
        }
        return s.Done();
    }

    static Shade Comic(Canvas c)
    {
        float cx = c.X * c.R(1, 0.35f, 0.75f), cy = c.Y * c.R(2, 0.35f, 0.65f), r = c.Y * c.R(3, 0.24f, 0.34f), s = c.R(4, 13, 18); const int n = 17; var ink = c.Lo.At(0.125f); Ink a = c.T(1).Rich(1.2f).At(0.24f), b = c.Accent.At(0.325f), d0 = c.T(2).Rich(1.1f).At(0.29f);
        return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, q = Len(dx, dy), t = Atan2(dy, dx) / (2 * PI) * n; int i = (int)Floor(t); float f = Frac(t), tip = 1.12f + 0.55f * Hash(Mod(i, n), 1, c.K), e = r * (0.78f + (tip - 0.78f) * Pow(1 - Abs(f - 0.5f) * 2, 1.25f)); if (Abs(dx) > Abs(dy)) e *= 1.18f; float g = q - e;
            if (g > 7) { var (u, v) = Turn(x, y, 0.785f); float dot = Len(Frac(u / s) - 0.5f, Frac(v / s) - 0.5f) * s, big = s * (0.12f + 0.4f * Step(r, c.X * 0.6f, q)); var k = Ink.Mix(a, d0.Lift(0.01f), In(c, dot - big)); float ray = Atan2(dy, dx) * 46 / (2 * PI) ; int ri = (int)Floor(ray); float th = Max(0, (q - r * 1.75f) / (c.X * 0.6f)) * 0.4f * Hash(Mod(ri, 46), 2, c.K); return Ink.Mix(k, ink, Step(0.02f, 0, Abs(Frac(ray) - 0.5f) - th) * (th > 0.004f ? 1 : 0)); }
            if (g > 0) return ink; float g2 = q - e * 0.72f; return g2 > 4 ? b : g2 > 0 ? ink : Ink.Mix(c.Hi, b, 0.25f).At(0.345f);
        };
    }

    static Shade Memphis(Canvas c)
    {
        var s = new Sheet(c, (x, y) => c.Base); foreach (var (x, y, n) in Sheet.Scatter(c, 122, 1))
        {
            int kind = (int)(Hash(n, 5, c.K) * 8); float r = 17 + 19 * Hash(n, 6, c.K), a = Hash(n, 7, c.K) * 6.3f; var ink = Pal(c, (int)(Hash(n, 8, c.K) * 25)).Rich(1.2f); if (Abs(ink.L - c.Base.L) < 0.05f) ink = ink.At(c.Base.L > 0.25f ? c.Base.L - 0.085f : c.Base.L + 0.085f); var dark = c.Lo.At(0.13f);
            s.Stamp(x, y, r * 2 + 8, (dx, dy, k) =>
            {
                var (u, v) = Turn(dx, dy, a); float D(float u, float v) { switch (kind) { case 0: return Len(u - Math.Clamp(u, -r * 1.7f, r * 1.7f), (v - r * 0.42f * Sin(u / r * 4)) * 0.6f) - 3.2f; case 1: { float q = Abs(Frac(u / r + 0.5f) - 0.5f) * r; return Max(Abs(v - q * 1.5f + r * 0.35f) * 0.6f - 2.8f, Abs(u) - r * 1.6f); } case 2: return Max(0.866f * Abs(u) + 0.5f * v, -v) - r * 0.55f; case 3: return Abs(Len(u, v) - r * 0.8f) - 4; case 4: return Min(Box(u, v, r * 0.85f, 4.5f), Box(u, v, 4.5f, r * 0.85f)); case 5: return Max(Len(u, v) - r, v); case 6: return Abs(u) < r * 1.2f && Abs(v) < r * 1.2f ? Len(u - Round(u / 14) * 14, v - Round(v / 14) * 14) - 2.6f : 9; default: return Max(Box(u, v, r, r), Abs(Frac(v / 11) - 0.5f) * 11 - 2.4f); } }
                float d = D(u, v); if (kind is 2 or 5) { var (su, sv) = Turn(dx - 6, dy - 6, a); k = Ink.Mix(k, dark, In(c, D(su, sv))); } return Ink.Mix(k, ink, In(c, d));
            });
        }
        return s.Done();
    }

    static Shade Strings(Canvas c)
    {
        var p = new Plate(c); int corners = 2 + (int)(c.R(1) * 3); float[] order = [0, 2, 1, 3]; for (int q = 0; q < corners; q++) { int k = (int)order[(q + (int)(c.R(2) * 4)) % 4]; float ox = k is 0 or 3 ? 0 : c.X, oy = k < 2 ? 0 : c.Y, sx = ox == 0 ? 1 : -1, sy = oy == 0 ? 1 : -1, w = c.X * c.R(10 + q, 0.5f, 0.95f), h = c.Y * c.R(20 + q, 0.7f, 1); int n = 34 + (int)(c.R(30 + q) * 16); for (int i = 0; i <= n; i++) { float t = i / (float)n; p.Line(ox + sx * w * t, oy, ox, oy + sy * h * (1 - t), 0.7f, 0.75f, 0, q, true); } }
        float mx = c.X * c.R(5, 0.4f, 0.7f), my = c.Y * c.R(6, 0.4f, 0.6f), r = c.Y * 0.33f; int m = 60, step = 17 + (int)(c.R(7) * 9); for (int i = 0; i < m; i++) { float a = i * 2 * PI / m, b = (i + step) * 2 * PI / m; p.Line(mx + r * Cos(a), my + r * Sin(a), mx + r * Cos(b), my + r * Sin(b), 0.7f, 0.75f, 0, 0, true); }
        return (x, y) => { float v = p[x, y], q = Len(x - mx, y - my) < r + 1 ? 1 : 0; return Ink.Mix(Ink.Mix(c.Base, c.Soft(x, y), 0.4f).Lift(-0.05f), (q > 0 ? c.Accent : Ink.Mix(c.T(1), c.Hi, 0.5f)).At(0.36f), Math.Clamp(v * 0.8f, 0, 1)); };
    }

    static Shade Slits(Canvas c)
    {
        bool up = c.R(1) < 0.65f; float at = c.R(2, 0.3f, 0.7f), split = c.R(3, 0.3f, 0.7f); return (x, y) => { var (u, v, U, V) = up ? (x, y, c.X, c.Y) : (y, x, c.Y, c.X); float a = u, w = 1; int i = 0; for (int o = 0; o < 2; o++) { float size = o == 0 ? 74 : 11; int k = (int)Floor(a / size); if (o == 0) i = k; w = size; if (Hash(k, o, c.K) < 0.6f || o == 1) a = (k + 0.5f) * size; } float s = at + 0.12f * (Hash(i, 5, c.K) - 0.5f), edge = V * (split + 0.5f * (Hash(i, 6, c.K) - 0.5f)); if (v > edge) s = 1 - s; var q = up ? c.Sharp(a, s * c.Y) : c.Sharp(s * c.X, a); float n = Hash((int)Floor(u / 11), 7, c.K) - 0.5f; return q.Rich(1.25f).Lift(0.045f * n + 0.02f * (Hash((int)Floor(u / 2.2f), 8, c.K) - 0.5f) - 0.035f * Exp(-Abs(v - edge) / 14) * (v > edge ? 1 : -0.4f)); };
    }

    // ── geometry ──

    static Shade Cubes(Canvas c)
    {
        float s = c.R(1, 44, 78), h = s * 1.5f, w = s * 1.7320508f; return (x, y) =>
        {
            int j = (int)Floor(y / h); float best = 1e9f, cx = 0, cy = 0; int bi = 0, bj = 0; for (int b = j - 1; b <= j + 1; b++) { float o = (b & 1) * w / 2; int i = (int)Round((x - o) / w); float px = i * w + o, py = (b + 0.5f) * h, d = (x - px) * (x - px) + (y - py) * (y - py); if (d < best) (best, cx, cy, bi, bj) = (d, px, py, i, b); }
            float u = (x - cx) / s, v = (y - cy) / s, n = Hash(bi, bj, c.K); int face = v < -Abs(u) * 0.57735f ? 0 : u < 0 ? 1 : 2; var k = Ink.Mix(c.Sharp(cx, cy), Pal(c, (int)(n * 30)), n > 0.7f ? 0.7f : 0.2f); float grad = 0.02f * (face == 0 ? v : -v); float e = Min(Min(Abs(u) * s, Abs(v + Abs(u) * 0.57735f) * s * 0.866f), 99); return k.Lift(face == 0 ? 0.05f : face == 1 ? -0.012f : -0.06f).Lift(grad + 0.02f * Exp(-e / 0.9f));
        };
    }

    static Shade OpArt(Canvas c)
    {
        float s = c.R(1, 40, 62), cx = c.X * c.R(2, 0.35f, 0.7f), cy = c.Y * c.R(3, 0.35f, 0.65f), R = c.Y * c.R(4, 0.42f, 0.6f), cx2 = c.X - cx * 0.9f, R2 = R * 0.5f, cy2 = c.Y - cy; Ink a = Ink.Mix(c.Hi, c.T(1), 0.3f).At(0.305f), b = c.Lo.At(0.165f);
        return (x, y) => { float u = x, v = y, lit = 0; foreach (var (ox, oy, r) in new[] { (cx, cy, R), (cx2, cy2, R2) }) { float dx = x - ox, dy = y - oy, d = Len(dx, dy) / r; if (d >= 1) continue; float z = Sqrt(1 - d * d); float q = 0.42f + 0.58f * (Asin(d) / (PI / 2)); u = ox + dx * q; v = oy + dy * q; lit = 0.05f * (z * 0.6f - dx / r * 0.45f - dy / r * 0.5f) - 0.01f; break; } float fu = Frac(u / s / 2), fv = Frac(v / s / 2), w = c.Px / s * 0.55f; float A(float f) => Step(-w, w, Min(f, 0.5f - f)); float p = A(fu), o = A(fv), k = p * o + (1 - p) * (1 - o); return Ink.Mix(b, a, k).Lift(lit); };
    }

    static Shade Zigzag(Canvas c)
    {
        float w = c.R(1, 130, 230), h = c.R(2, 40, 66), a = c.R(3, 0.45f, 0.95f); bool up = c.R(4) < 0.4f; return (x, y) => { var (u, v) = up ? (y, x) : (x, y); float t = (v + Abs(Frac(u / w) - 0.5f) * w * a) / h; int i = (int)Floor(t); float f = t - i; Ink K(int j) => Mod(j, 7) == 3 ? c.Accent.Lift(-0.01f) : c.T(Mod(j * 3, 5)).Lift(0.045f * ((j & 1) - 0.5f)); float p = c.Px / h * 1.3f; return Ink.Mix(K(i - 1), K(i), Step(0, p * 2, f)).Lift((Frac(u / w) < 0.5f ? 0.014f : -0.014f) + 0.02f * (f - 0.5f)); };
    }

    static Shade Deco(Canvas c)
    {
        float s = c.R(1, 120, 180); var line = Ink.Mix(c.Accent, c.Hi, 0.25f).At(0.35f); var fill = Ink.Mix(c.Base, c.T(1), 0.4f).At(0.19f); return (x, y) => { float h = s * 0.5f; int j = (int)Floor(y / h); for (int k = j; k <= j + 2; k++) { float sh = (k & 1) * s / 2, i = Floor((x - sh) / s), cx = (i + 0.5f) * s + sh, cy = (k + 1) * h, dx = x - cx, dy = y - cy, r = Len(dx, dy); if (r > s * 0.5f || dy > 0) continue; float t = r / (s * 0.5f), a = Atan2(-dy, dx) / PI, n = 9, rib = Abs(Frac(a * n) - 0.5f), wide = (0.5f - rib) * PI / n * r, d = Min(Min(Abs(t - 0.985f), Abs(t - 0.88f)), Abs(t - 0.34f)) * s * 0.5f; if (t is > 0.34f and < 0.88f) d = Min(d, wide); var body = Ink.Mix(fill, c.Soft(cx, cy), 0.5f).Lift(0.07f * t - 0.05f - (t > 0.88f ? 0.02f : 0)); if (t < 0.34f) body = line.At(0.29f - 0.06f * t); return Ink.Mix(body, line, Step(1.35f, 0.5f, d)); } return fill; };
    }

    static Shade Seigaiha(Canvas c)
    {
        float s = c.R(1, 82, 128), h = s * 0.25f; Ink a = c.T(0), b = Distinct(c, a); return (x, y) => { int j = (int)Floor(y / h); Ink best = a; for (int q = 3; q >= 0; q--) { int k = j + q; float sh = (k & 1) * s / 2, i = Floor((x - sh) / s), cx = (i + 0.5f) * s + sh, cy = k * h + s * 0.5f, r = Len(x - cx, y - cy) / (s * 0.5f); if (r > 1) continue; float t = (1 - r) * 4.2f, w = c.Px / (s * 0.5f) * 4.2f; int ring = (int)t; float f = t - ring; float n = Hash((int)i, k, c.K); var dark = Ink.Mix(a, c.Soft(cx, cy), 0.4f).Lift(-0.045f); var lit = Ink.Mix(b, n > 0.9f ? c.Accent : c.Soft(cx, cy), n > 0.9f ? 0.9f : 0.3f).Lift(0.02f); return Ink.Mix(dark, lit, Step(0.22f - w, 0.22f + w, f) * Step(1, 1 - w, f) * (ring < 4 ? 1 : 0.6f)); } return best; };
    }

    static Shade Lattice(Canvas c)
    {
        float s = c.R(1, 120, 176); var strap = Ink.Mix(c.Hi, c.Accent, 0.45f).At(0.335f); var edge = c.Lo.At(0.14f); return (x, y) =>
        {
            int i = (int)Floor(x / s), j = (int)Floor(y / s); float u = (Frac(x / s) - 0.5f) * s, v = (Frac(y / s) - 0.5f) * s, r = s * 0.31f; var (p, q) = Turn(u, v, PI / 4); float a = Max(Abs(u), Abs(v)) - r, b = Max(Abs(p), Abs(q)) - r, star = Min(a, b), oct = Max(a, b), cu = s / 2 - Abs(u), cv = s / 2 - Abs(v), spoke = Min(Abs(cu - cv) * 0.7071f, 99); float h = Hash(i, j, c.K);
            var k = star < 0 ? (oct < 0 ? Ink.Mix(c.Accent, c.Sharp(x, y), 0.4f).At(0.25f) : Ink.Mix(Pal(c, (int)(h * 20)), c.Accent, 0.55f).Rich(1.2f).At(0.315f)) : Ink.Mix(c.T(0), c.Soft(x, y), 0.4f).At(0.18f); float d = Abs(star); if (star > 0) d = Min(d, Min(spoke + (Max(cu, cv) > s * 0.2f ? 9 : 0), Min(cu < s * 0.07f ? Abs(v) : 99, cv < s * 0.07f ? Abs(u) : 99))); else d = Min(d, Abs(oct) + 1.5f); return Ink.Mix(Ink.Mix(k, edge, 0.8f * Step(5.6f, 4.2f, d)), strap, Step(3.2f, 2.1f, d));
        };
    }

    static Shade Truchet(Canvas c)
    {
        float s = c.R(1, 58, 92); Ink bg = c.T(0).Lift(-0.045f), b = Distinct(c, c.T(0)).Lift(0.02f); return (x, y) => { int i = (int)Floor(x / s), j = (int)Floor(y / s); float u = Frac(x / s), v = Frac(y / s); if (Hash(i, j, c.K) < 0.5f) u = 1 - u; float r = u + v < 1 ? Len(u, v) : Len(1 - u, 1 - v), d = Abs(r - 0.5f) * s, w = s * 0.17f; var pipe = Ink.Mix(b, c.Sharp(x, y), 0.45f).At(0.285f); var k = bg.Lift(-0.035f * Exp(-Max(0, d - w) / 7)); k = Ink.Mix(k, pipe.Lift(0.045f * (1 - d * d / (w * w)) - 0.02f), In(c, d - w)); return Ink.Mix(k, c.Accent.At(0.35f), 0.8f * In(c, d - s * 0.022f)); };
    }

    static Shade Maze(Canvas c)
    {
        float s = c.R(1, 34, 52), t = s * c.R(2, 0.11f, 0.17f); Ink wall = Ink.Mix(c.T(1), c.Accent, 0.35f).At(0.31f); return (x, y) => { float u = x / s, v = y / s; int i = (int)Floor(u), j = (int)Floor(v); float fx = (u - i) * s, fy = (v - j) * s, d = 99; for (int b = j; b <= j + 1; b++) for (int a = i; a <= i + 1; a++) { float px = x - a * s, py = y - b * s; int way = (int)(Hash(a, b, c.K) * 4); d = Min(d, way switch { 0 => Seg(px, py, 0, 0, s, 0), 1 => Seg(px, py, 0, 0, -s, 0), 2 => Seg(px, py, 0, 0, 0, s), _ => Seg(px, py, 0, 0, 0, -s) }); } for (int b = j - 1; b <= j + 2; b++) for (int a = i - 1; a <= i + 2; a++) { float px = x - a * s, py = y - b * s; int way = (int)(Hash(a, b, c.K) * 4); d = Min(d, way switch { 0 => Seg(px, py, 0, 0, s, 0), 1 => Seg(px, py, 0, 0, -s, 0), 2 => Seg(px, py, 0, 0, 0, s), _ => Seg(px, py, 0, 0, 0, -s) }); } var floor = Ink.Mix(c.Base, c.Soft(x, y), 0.5f).Lift(-0.05f - 0.03f * Exp(-Max(0, d - t) / 6)); return Ink.Mix(floor, Ink.Mix(wall, c.Sharp(x, y), 0.4f).At(0.3f), In(c, d - t)); };
    }

    static Shade Spiro(Canvas c)
    {
        var p = new Plate(c); (int, int)[] gear = [(105, 32), (96, 35), (105, 45), (144, 52), (96, 42), (105, 63)]; for (int q = 0; q < 3; q++) { var (R0, r0) = gear[(int)(c.R(q * 6 + 1) * 6) % 6]; float cx = c.X * (0.18f + 0.32f * q + 0.08f * c.R(q * 6 + 2, -1, 1)), cy = c.Y * c.R(q * 6 + 3, 0.3f, 0.7f), size = c.Y * c.R(q * 6 + 4, 0.3f, 0.52f), pen = c.R(q * 6 + 5, 0.55f, 1.05f); int g = (int)System.Numerics.BigInteger.GreatestCommonDivisor(R0, r0), turns = r0 / g; float k = (R0 - r0) / (float)r0, a = R0 - r0, scale = size / (a + r0 * pen); p.Curve(t => { float w = t * turns * 2 * PI; return (cx + scale * (a * Cos(w) + r0 * pen * Cos(k * w)), cy + scale * (a * Sin(w) - r0 * pen * Sin(k * w))); }, turns * 150, 1.1f, 1, 0, q); }
        return (x, y) => Ink.Mix(Ink.Mix(c.Base, c.Soft(x, y), 0.6f).Lift(-0.05f), (p.Who(x, y) == 1 ? c.Accent : Ink.Mix(c.T(1 + p.Who(x, y)), c.Hi, 0.4f)).Rich(1.2f).At(0.355f), p[x, y] * 0.88f);
    }

    static Shade Tunnel(Canvas c)
    {
        float cx = c.X * c.R(1, 0.35f, 0.7f), cy = c.Y * c.R(2, 0.35f, 0.65f), twist = c.R(3, 0.05f, 0.13f) * (c.R(4) < 0.5f ? -1 : 1), grow = c.R(5, 1.16f, 1.26f), ratio = c.X / c.Y * 0.62f; const int n = 24; var ink = Enumerable.Range(0, n).Select(i => Ink.Mix(c.T(i % 5), c.Accent, i % 5 == 3 ? 0.7f : 0).At(0.14f + 0.19f * Pow(i / (n - 1f), 0.8f)).Lift((i & 1) == 0 ? 0.018f : -0.018f)).ToArray();
        return (x, y) => { float size = 15; for (int i = 0; i < n; i++, size *= grow) { var (u, v) = Turn(x - cx, y - cy, twist * i); float d = Max(Abs(u) / ratio, Abs(v)) - size; if (d < c.Px) { var k = ink[i]; float inner = i > 0 ? Depth(x, y, i - 1, size / grow) : 99; k = k.Lift(-0.045f * Exp(-Max(0, inner) / (4 + size * 0.05f)) + 0.03f * Exp(d / 1.4f)); return Ink.Mix(i + 1 < n ? ink[i + 1] : k, k, In(c, d)); } } return ink[n - 1]; };
        float Depth(float x, float y, int i, float size) { var (u, v) = Turn(x - cx, y - cy, twist * i); return Max(Abs(u) / ratio, Abs(v)) - size; }
    }
}
