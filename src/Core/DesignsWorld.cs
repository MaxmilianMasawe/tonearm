using static System.MathF;
using static Tonearm.Core.Canvas;
using Shade = System.Func<float, float, Tonearm.Core.Ink>;

namespace Tonearm.Core;

// The third part of the collection: living things, places, works of art, and the sky and its mathematics.
public static partial class Designs
{
    static Design[] World() =>
    [
        //                                     solid rough glass blocks mixed
        D("Waterfall", "Wild", Waterfall, (0.35, 0.4, 0.5, 0.1, 0.45), 0.4, Frame.Line, 10, Meter.Drips, SeekStyle.Threads, t => 0.25 * (1 - t.Warm)),
        D("Under the sea", "Wild", UnderSea, (0.4, 0.2, 0.5, 0.15, 0.45), 0.35, Frame.Float, 16, Meter.Swell, SeekStyle.Bubbles, t => 0.35 * (1 - t.Warm)),
        D("Jellyfish", "Wild", Jellies, (0.4, 0.1, 0.55, 0.15, 0.42), 0.35, Frame.Float, 22, Meter.Threads, SeekStyle.Bubbles, t => 0.2 * t.Dark + 0.15 * t.Vivid),
        D("Koi pond", "Wild", Koi, (0.3, 0.2, 0.4, 0.4, 0.48), 0.4, Frame.Float, 18, Meter.Bubbles, SeekStyle.Leaves, t => 0.15 * t.Many),
        D("Birch wood", "Wild", Birch, (0.45, 0.45, 0.1, 0.3, 0.4), 0.45, Frame.Flush, 4, Meter.Leaves, SeekStyle.Bars, t => 0.25 * t.Grey + 0.1 * t.Bright),
        D("Cactus desert", "Wild", Cactus, (0.4, 0.3, 0.2, 0.45, 0.42), 0.35, Frame.Flush, 6, Meter.Sunrise, SeekStyle.Peaks, t => 0.35 * t.Warm),
        D("Palm beach", "Wild", Palms, (0.35, 0.15, 0.5, 0.35, 0.45), 0.35, Frame.Float, 18, Meter.Sunrise, SeekStyle.Hills, t => 0.2 * t.Vivid),
        D("Ferns", "Wild", Ferns, (0.45, 0.35, 0.3, 0.25, 0.42), 0.45, Frame.Flush, 12, Meter.Leaves, SeekStyle.Leaves),
        D("Glowing mushrooms", "Wild", Mushrooms, (0.35, 0.25, 0.4, 0.35, 0.45), 0.4, Frame.Float, 20, Meter.Lanterns, SeekStyle.Moons, t => 0.2 * t.Dark + 0.1 * t.Vivid),
        D("Butterflies", "Wild", Butterflies, (0.3, 0.15, 0.4, 0.45, 0.47), 0.45, Frame.Float, 18, Meter.Balloons, SeekStyle.Flowers, t => 0.15 * t.Many + 0.1 * t.Bright),
        D("Feathers", "Wild", Feathers, (0.5, 0.42, 0.4, 0.3, 0.46), 0.45, Frame.Float, 15, Meter.Brush, SeekStyle.Leaves, t => 0.1 * t.Bright),
        D("Peacock", "Wild", Peacock, (0.3, 0.2, 0.4, 0.4, 0.45), 0.5, Frame.Line, 18, Meter.Fans, SeekStyle.Moons, t => 0.25 * t.Vivid),
        D("Tree rings", "Wild", TreeRings, (0.45, 0.6, 0.1, 0.1, 0.35), 0.45, Frame.Float, 14, Meter.Arcs, SeekStyle.Threads, t => 0.3 * t.Warm),
        D("Honeycomb", "Wild", Honeycomb, (0.5, 0.25, 0.35, 0.4, 0.38), 0.45, Frame.Flush, 5, Meter.Hive, SeekStyle.Hive, t => 0.35 * t.Warm),
        D("Spider web", "Wild", Web, (0.5, 0.4, 0.25, 0.1, 0.38), 0.4, Frame.Line, 6, Meter.Threads, SeekStyle.Beads, t => 0.25 * t.Dark + 0.1 * t.Grey),
        D("Canyon", "Wild", CanyonWall, (0.35, 0.6, 0.15, 0.2, 0.42), 0.4, Frame.Flush, 6, Meter.Peaks, SeekStyle.Slats, t => 0.35 * t.Warm),
        D("Islands", "Wild", Islands, (0.3, 0.3, 0.3, 0.4, 0.47), 0.4, Frame.Line, 9, Meter.Swell, SeekStyle.Stations, t => 0.1 * t.Many),
        D("Crystals", "Wild", CrystalCave, (0.4, 0.2, 0.55, 0.35, 0.42), 0.4, Frame.Line, 2, Meter.Crystals, SeekStyle.Crystals, t => 0.15 * t.Vivid),
        D("Dandelions", "Wild", Dandelions, (0.5, 0.25, 0.4, 0.1, 0.4), 0.4, Frame.Float, 22, Meter.Flowers, SeekStyle.Stars, t => 0.15 * t.Bright),
        D("Fire", "Wild", Fire, (0.25, 0.4, 0.5, 0.05, 0.4), 0.4, Frame.Flush, 12, Meter.Flames, SeekStyle.Flames, t => 0.5 * t.Warm + 0.1 * t.Vivid - 0.1),
        D("Sunflower", "Wild", Sunflower, (0.45, 0.3, 0.25, 0.35, 0.42), 0.45, Frame.Float, 20, Meter.Sunrise, SeekStyle.Flowers, t => 0.25 * t.Warm),
        D("Seashells", "Wild", Shells, (0.4, 0.2, 0.3, 0.45, 0.42), 0.45, Frame.Float, 20, Meter.Fans, SeekStyle.Beads, t => 0.2 * t.Bright),

        D("Record shelf", "Places and things", RecordShelf, (0.2, 0.35, 0.15, 0.45, 0.5), 0.5, Frame.Flush, 3, Meter.Ladder, SeekStyle.Bars, t => 0.25 * t.Many),
        D("Radio dial", "Places and things", RadioDial, (0.5, 0.3, 0.3, 0.25, 0.38), 0.4, Frame.Float, 8, Meter.Needles, SeekStyle.Ruler, t => 0.25 * t.Warm),
        D("Speaker cone", "Places and things", SpeakerCone, (0.5, 0.35, 0.2, 0.2, 0.38), 0.4, Frame.Float, 16, Meter.Arcs, SeekStyle.Thin, t => 0.25 * t.Dark + 0.1 * t.Grey),
        D("Mixing desk", "Places and things", MixingDesk, (0.45, 0.3, 0.2, 0.4, 0.42), 0.5, Frame.Line, 5, Meter.Faders, SeekStyle.Steps),
        D("Needle meters", "Places and things", NeedleMeters, (0.45, 0.25, 0.3, 0.3, 0.38), 0.45, Frame.Float, 9, Meter.Needles, SeekStyle.Bars, t => 0.25 * t.Warm + 0.1 * t.Dark),
        D("Arcade", "Places and things", Arcade, (0.35, 0.15, 0.2, 0.55, 0.42), 0.5, Frame.Line, 0, Meter.Sprites, SeekStyle.Pixels, t => 0.25 * t.Vivid + 0.1 * t.Dark),
        D("Night drive", "Places and things", NightDrive, (0.4, 0.3, 0.4, 0.15, 0.44), 0.35, Frame.Line, 8, Meter.Slats, SeekStyle.Line, t => 0.3 * t.Dark + 0.15 * t.Sparks),
        D("Curtain call", "Places and things", Curtain, (0.45, 0.15, 0.35, 0.35, 0.4), 0.4, Frame.Float, 12, Meter.Candles, SeekStyle.Triangles, t => 0.25 * t.Warm),
        D("Paper lanterns", "Places and things", Lanterns, (0.35, 0.15, 0.5, 0.3, 0.45), 0.4, Frame.Float, 22, Meter.Lanterns, SeekStyle.Beads, t => 0.25 * t.Warm + 0.1 * t.Sparks),
        D("Hot-air balloons", "Places and things", Balloons, (0.35, 0.1, 0.45, 0.5, 0.45), 0.35, Frame.Float, 22, Meter.Balloons, SeekStyle.Bubbles, t => 0.2 * t.Bright + 0.1 * t.Many),
        D("Umbrellas", "Places and things", Umbrellas, (0.3, 0.15, 0.3, 0.55, 0.43), 0.5, Frame.Float, 18, Meter.Bunting, SeekStyle.Dots, t => 0.2 * t.Many),
        D("Playing cards", "Places and things", Cards, (0.35, 0.15, 0.15, 0.6, 0.38), 0.5, Frame.Float, 9, Meter.Suits, SeekStyle.Suits, t => 0.15 * t.Many),
        D("Clockwork", "Places and things", Clockwork, (0.45, 0.45, 0.25, 0.3, 0.38), 0.45, Frame.Line, 7, Meter.Gears, SeekStyle.Ruler, t => 0.25 * t.Warm + 0.1 * t.Grey),
        D("Film strip", "Places and things", FilmStrip, (0.15, 0.35, 0.2, 0.4, 0.55), 0.45, Frame.Flush, 3, Meter.Pixels, SeekStyle.Film, t => 0.15 * t.Dark + 0.1 * t.Many),
        D("Bridge in the fog", "Places and things", FogBridge, (0.55, 0.35, 0.4, 0.15, 0.42), 0.35, Frame.Line, 5, Meter.Arches, SeekStyle.Thin, t => 0.2 * t.Grey),
        D("Lighthouse", "Places and things", Lighthouse, (0.45, 0.2, 0.45, 0.25, 0.42), 0.35, Frame.Line, 11, Meter.Swell, SeekStyle.Line, t => 0.25 * t.Dark + 0.1 * (1 - t.Warm)),
        D("Ferris wheel", "Places and things", Ferris, (0.35, 0.15, 0.45, 0.3, 0.44), 0.4, Frame.Line, 20, Meter.Lanterns, SeekStyle.Stations, t => 0.3 * t.Sparks + 0.15 * t.Many),
        D("Window blinds", "Places and things", Blinds, (0.6, 0.3, 0.4, 0.2, 0.38), 0.35, Frame.Flush, 3, Meter.Slats, SeekStyle.Slats, t => 0.2 * t.Warm),
        D("Toy bricks", "Places and things", ToyBricks, (0.3, 0.1, 0.1, 0.65, 0.42), 0.5, Frame.Flush, 6, Meter.Blocks, SeekStyle.Cubes, t => 0.2 * t.Many + 0.1 * t.Vivid),
        D("Jigsaw", "Places and things", Jigsaw, (0.3, 0.3, 0.15, 0.45, 0.5), 0.45, Frame.Float, 10, Meter.Bricks, SeekStyle.Cubes, t => 0.1 * t.Many),

        D("Ink circle", "Gallery", Enso, (0.65, 0.35, 0.2, 0.2, 0.36), 0.35, Frame.Flush, 2, Meter.Brush, SeekStyle.Arcs, t => 0.25 * t.Grey + 0.1 * t.Bright),
        D("Chalkboard", "Gallery", Chalk, (0.5, 0.45, 0.1, 0.2, 0.38), 0.45, Frame.Float, 6, Meter.Heartbeat, SeekStyle.Peaks, t => 0.15 * t.Dark),
        D("Drip painting", "Gallery", DripPainting, (0.1, 0.5, 0.15, 0.4, 0.52), 0.5, Frame.Flush, 4, Meter.Drips, SeekStyle.Twist, t => 0.3 * t.Many),
        D("Primary squares", "Gallery", DeStijl, (0.35, 0.05, 0.1, 0.65, 0.42), 0.45, Frame.Flush, 0, Meter.Ladder, SeekStyle.Steps, t => 0.2 * t.Many + 0.1 * t.Bright),
        D("Colour discs", "Gallery", Discs, (0.2, 0.1, 0.4, 0.55, 0.48), 0.45, Frame.Float, 24, Meter.Arcs, SeekStyle.Beads, t => 0.25 * t.Many + 0.1 * t.Vivid),
        D("Pop art", "Gallery", PopArt, (0.15, 0.35, 0.15, 0.5, 0.55), 0.55, Frame.Flush, 2, Meter.Halftone, SeekStyle.Blocks, t => 0.15 * t.Vivid + 0.1 * t.Many),
        D("Banknote", "Gallery", Banknote, (0.55, 0.4, 0.35, 0.25, 0.45), 0.5, Frame.Line, 7, Meter.Arcs, SeekStyle.Twist, t => 0.2 * t.Grey + 0.1 * t.Dark),
        D("Tie-dye", "Gallery", TieDye, (0.15, 0.25, 0.5, 0.2, 0.5), 0.5, Frame.Float, 20, Meter.Swell, SeekStyle.Rope, t => 0.25 * t.Many + 0.2 * t.Vivid),
        D("Shibori", "Gallery", Shibori, (0.5, 0.45, 0.3, 0.15, 0.38), 0.5, Frame.Float, 7, Meter.Chevrons, SeekStyle.Triangles, t => 0.35 * (1 - t.Warm)),
        D("Cross stitch", "Gallery", CrossStitch, (0.15, 0.5, 0.05, 0.4, 0.55), 0.55, Frame.Float, 5, Meter.Stitches, SeekStyle.Pixels, t => 0.1 * t.Many),
        D("Woven rug", "Gallery", Rug, (0.3, 0.5, 0.05, 0.4, 0.44), 0.5, Frame.Flush, 3, Meter.Bunting, SeekStyle.Steps, t => 0.3 * t.Warm),
        D("Sequins", "Gallery", Sequins, (0.45, 0.2, 0.5, 0.15, 0.42), 0.5, Frame.Float, 18, Meter.Bubbles, SeekStyle.Dots, t => 0.35 * t.Sparks + 0.1 * t.Vivid),
        D("Paisley", "Gallery", Paisley, (0.45, 0.3, 0.2, 0.35, 0.42), 0.55, Frame.Float, 16, Meter.Flowers, SeekStyle.Leaves, t => 0.1 * t.Many),
        D("Damask", "Gallery", Damask, (0.6, 0.35, 0.25, 0.2, 0.36), 0.45, Frame.Line, 10, Meter.Crystals, SeekStyle.Flowers),
        D("Painted tiles", "Gallery", Azulejo, (0.4, 0.25, 0.25, 0.5, 0.42), 0.5, Frame.Line, 4, Meter.Diamonds, SeekStyle.Flowers, t => 0.25 * (1 - t.Warm)),
        D("Patchwork", "Gallery", Patchwork, (0.15, 0.4, 0.05, 0.55, 0.48), 0.55, Frame.Float, 9, Meter.Stitches, SeekStyle.Bricks, t => 0.25 * t.Many),
        D("Liquid chrome", "Gallery", Chrome, (0.5, 0.15, 0.55, 0.1, 0.4), 0.45, Frame.Line, 18, Meter.Wave, SeekStyle.Thin, t => 0.35 * t.Grey),

        D("Fractal", "Sky and patterns", Julia, (0.35, 0.2, 0.5, 0.2, 0.45), 0.4, Frame.Line, 13, Meter.Bolt, SeekStyle.Peaks, t => 0.15 * t.Dark + 0.1 * t.Vivid),
        D("Mandala", "Sky and patterns", Mandala, (0.45, 0.2, 0.35, 0.4, 0.42), 0.45, Frame.Line, 20, Meter.Fans, SeekStyle.Flowers, t => 0.1 * t.Warm),
        D("Braids", "Sky and patterns", Braids, (0.5, 0.4, 0.25, 0.35, 0.4), 0.5, Frame.Float, 14, Meter.Twist, SeekStyle.Rope),
        D("Moiré", "Sky and patterns", Moire, (0.55, 0.15, 0.35, 0.3, 0.36), 0.55, Frame.Line, 5, Meter.Thin, SeekStyle.Twist, t => 0.25 * t.Grey),
        D("Block city", "Sky and patterns", BlockCity, (0.25, 0.3, 0.2, 0.45, 0.52), 0.5, Frame.Flush, 2, Meter.Skyline, SeekStyle.Steps),
        D("Globe", "Sky and patterns", Globe, (0.5, 0.15, 0.4, 0.25, 0.4), 0.4, Frame.Line, 16, Meter.Stations, SeekStyle.Dots, t => 0.2 * t.Dark + 0.15 * (1 - t.Warm)),
        D("Wind map", "Sky and patterns", WindMap, (0.4, 0.35, 0.45, 0.1, 0.48), 0.45, Frame.Line, 10, Meter.Threads, SeekStyle.Chevrons, t => 0.1 * t.Dark),
        D("Double helix", "Sky and patterns", Helix, (0.5, 0.15, 0.45, 0.3, 0.4), 0.4, Frame.Line, 14, Meter.Twist, SeekStyle.Twist, t => 0.15 * (1 - t.Warm)),
        D("Radar", "Sky and patterns", Radar, (0.5, 0.2, 0.25, 0.25, 0.38), 0.4, Frame.Line, 4, Meter.Ladder, SeekStyle.Dots, t => 0.25 * t.Dark + 0.1 * (1 - t.Warm)),
        D("Orbits", "Sky and patterns", Orbits, (0.4, 0.15, 0.35, 0.45, 0.43), 0.35, Frame.Line, 20, Meter.Moons, SeekStyle.Stations, t => 0.15 * t.Many + 0.15 * t.Dark),
        D("Meteor shower", "Sky and patterns", Meteors, (0.45, 0.25, 0.45, 0.1, 0.44), 0.35, Frame.Line, 8, Meter.Stars, SeekStyle.Slats, t => 0.25 * t.Dark + 0.15 * t.Sparks),
        D("Black hole", "Sky and patterns", BlackHole, (0.45, 0.2, 0.5, 0.1, 0.42), 0.35, Frame.Line, 24, Meter.Arcs, SeekStyle.Line, t => 0.3 * t.Dark + 0.1 * t.Warm),
        D("Ink blot", "Sky and patterns", InkBlot, (0.55, 0.45, 0.2, 0.3, 0.38), 0.45, Frame.Flush, 12, Meter.Mirror, SeekStyle.Drips, t => 0.3 * t.Grey),
    ];

    static float Hills(Canvas c, float x, int i, float at, float size) => c.Y * at + size * Clouds(x / (size * 4.4f) + i * 7.3f, i * 3.1f, 4, c.K + 40 + i);

    // ── wild ──

    static Shade Waterfall(Canvas c)
    {
        float cx = c.X * c.R(1, 0.35f, 0.75f), wide = c.X * c.R(2, 0.1f, 0.19f), foot = c.Y * c.R(3, 0.72f, 0.82f); var rock = c.Lo.At(0.155f); var foam = Ink.Mix(c.Hi, c.Accent, 0.25f).At(0.355f); var deep = c.T(1).At(0.215f);
        return (x, y) =>
        {
            float edge = wide * (0.74f + 0.4f * y / foot) + 30 * Noise(y / 170, x < cx ? 3.4f : 8.7f, c.K) + 11 * Noise(y / 41, x < cx ? 5.2f : 1.6f, c.K), d = Abs(x - cx) - edge, crag = Clouds(x / 120, y / 60, 5, c.K); var k = Ink.Mix(rock, c.Soft(x, y), 0.35f).Lift(-0.035f + 0.075f * crag + 0.03f * Sign(Noise(x / 46, y / 17, c.K + 3)) * 0.4f);
            float fall = 0.5f + 0.55f * Noise(x / 7, y / 420, c.K + 4) + 0.4f * Noise(x / 22, y / 260, c.K + 5) + 0.16f * Noise(x / 2.6f, y / 90, c.K + 6); k = Ink.Mix(k, Ink.Mix(deep, foam, Math.Clamp(fall, 0, 1)), Step(6, -6, d) * Step(foot + 30, foot - 10, y));
            if (y > foot - 14) { float z = y - foot + 14, ripple = Noise(x / (26 + z * 0.5f), 640 / (z + 30), c.K + 8); k = Ink.Mix(k, Ink.Mix(deep.Lift(-0.03f), foam, Math.Clamp(0.12f + 0.5f * ripple * Exp(-Max(0, d) / 260), 0, 0.7f)), Step(0, 16, z)); }
            float mist = Exp(-Pow((y - foot) / 70, 2)) * Exp(-Max(0, d) / 150) * (0.62f + 0.6f * Clouds(x / 130, y / 80, 4, c.K + 9)); return Ink.Mix(k, foam, Math.Clamp(mist, 0, 0.8f));
        };
    }

    static Shade UnderSea(Canvas c)
    {
        float sx = c.X * c.R(1, 0.25f, 0.75f); var top = Ink.Mix(c.T(1), c.Accent, 0.45f).At(0.31f); var deep = c.Lo.At(0.145f); var sand = c.Lo.At(0.185f); var weed = Enumerable.Range(0, 22).Select(i => (x: c.X * (i + Hash(i, 1, c.K)) / 22, tall: c.Y * (0.22f + 0.5f * Hash(i, 2, c.K) * Hash(i, 3, c.K) + 0.08f), p: Hash(i, 4, c.K) * 6, ink: Pal(c, i).At(0.165f + 0.075f * Hash(i, 5, c.K)))).ToArray();
        return (x, y) =>
        {
            float t = y / c.Y, a = (x - sx) / (y + 190), ray = Max(0, Noise(a * 13, 1, c.K) + 0.5f * Noise(a * 37, 2, c.K)) * Exp(-t * 1.9f); var k = Ink.Mix(top, deep, Step(-0.15f, 0.95f, t)).Lift(0.09f * ray); float bed = c.Y * 0.93f + 22 * Noise(x / 190, 4, c.K); foreach (var (wx, tall, p, ink) in weed)
            {
                float h = bed + 20 - y; if (h < 0 || h > tall) continue; float u = h / tall, mid = wx + 24 * u * Sin(h / 62 + p) + 15 * u * u * Sin(p), d = x - mid; if (Abs(d) > 30) continue; float leaf = Frac(h / 19 + (d > 0 ? 0.5f : 0)), blade = Abs(d) - 2.2f * (1 - u * 0.7f), frond = Abs(d) - (17 * (1 - u) + 5) * Sin(PI * leaf) * (1 - leaf * 0.4f); k = Ink.Mix(k, ink.Lift(0.03f * u), In(c, Min(blade, frond)));
            }
            return Ink.Mix(k, sand.Lift(0.012f * Sin((y + 14 * Noise(x / 60, y / 30)) / 3.4f)), Step(-1, 1, y - bed));
        };
    }

    static Shade Jellies(Canvas c)
    {
        var s = new Sheet(c, (x, y) => Ink.Mix(c.Lo.At(0.135f), c.Soft(x, y).At(0.225f), 1 - y / c.Y * 0.7f).Lift(0.5f * StarDust(c, x, y, 0.1f)));
        foreach (var (x, y, n) in Sheet.Scatter(c, 250, 1))
        {
            float h = Hash(n, 5, c.K), r = 26 + 62 * h * h; if (Hash(n, 6, c.K) > 0.82f) continue; var ink = Pal(c, n).Rich(1.4f); float tilt = (Hash(n, 7, c.K) - 0.5f) * 0.9f, p = Hash(n, 8, c.K) * 6, fade = 0.45f + 0.5f * h;
            s.Stamp(x, y, r * 3.6f, (dx, dy, k) =>
            {
                var (u, v) = Turn(dx, dy, tilt); float q = Len(u / r, v / (r * 0.86f)), glow = Exp(-Max(0, Len(u, v) - r) / (r * 0.5f)); k = Ink.Mix(k, ink.At(0.27f), 0.28f * glow * fade); float rim = v - r * (0.12f + 0.05f * Sin(u / r * 14));
                if (q < 1 && rim < 0) { float rib = Pow(Abs(Sin(Asin(Math.Clamp(u / (r * Sqrt(Max(0.02f, 1 - v * v / (r * r * 0.74f)))), -1, 1)) * 5)), 6); k = Ink.Mix(k, ink.At(0.29f + 0.05f * Pow(q, 5) + 0.03f * rib), fade * (0.45f + 0.5f * Pow(q, 4))); if (Len(u / r + 0.0f, v / r + 0.28f) < 0.33f) k = k.Lift(0.03f); }
                if (v > 0) { float len = r * 3.1f, t = v / len; if (t < 1) for (int i = -3; i <= 3; i++) { float at = i * r * 0.27f * (1 - 0.25f * t) + r * 0.17f * t * 1.6f * Sin(v / (r * 0.42f) + p + i * 0.8f), w = (i % 2 == 0 ? 2.6f : 1.1f) * (1 - t * 0.7f), d = Abs(u - at) - w; if (d < 1 && v > r * 0.05f) k = Ink.Mix(k, ink.At(0.325f), In(c, d) * fade * (1 - t) * 0.85f); } }
                return k;
            });
        }
        return s.Done();
    }

    static Shade Koi(Canvas c)
    {
        var s = new Sheet(c, (x, y) => { float r = Noise(x / 88, y / 60, c.K) + 0.5f * Noise(x / 31, y / 23, c.K + 1); return Ink.Mix(c.Base, c.Soft(x, y), 0.6f).At(0.185f).Lift(0.045f * Pow(1 - Min(1, Abs(r) * 1.6f), 6) - 0.01f); });
        foreach (var (x, y, n) in Sheet.Scatter(c, 215, 1))
        {
            float a = Hash(n, 5, c.K) * 6.3f, l = 74 + 62 * Hash(n, 6, c.K), bend = (Hash(n, 7, c.K) - 0.5f) * 0.9f; int seed = n; var skin = Ink.Mix(c.Hi, c.T(1), 0.2f).At(0.335f); var mark = Hash(n, 8, c.K) < 0.6f ? c.Accent.Rich(1.2f).At(0.3f) : Pal(c, n).At(0.2f); if (Hash(n, 9, c.K) > 0.62f) continue;
            s.Stamp(x, y, l * 1.15f, (dx, dy, k) =>
            {
                var (u, v) = Turn(dx, dy, a); v -= bend * l * 0.4f * (u / l) * (u / l); float t = (u + l * 0.55f) / l; float half = t is > 0 and < 1 ? l * 0.135f * Pow(Sin(PI * Pow(t, 0.62f)), 0.8f) : -9, d = Abs(v) - half; float sh = 0; { float t2 = (u - 6 + l * 0.55f) / l; if (t2 is > 0 and < 1) sh = Step(9, 0, Abs(v - 9) - l * 0.12f * Sin(PI * Pow(t2, 0.62f))); }
                float tail = t is > 0.92f and < 1.32f ? Abs(v) - l * (0.03f + 0.42f * (t - 0.92f)) + (Abs(v) < l * 0.05f * (t - 0.95f) * 6 && t > 1.12f ? 9 : 0) : 9, fin = t is > 0.27f and < 0.47f ? Abs(v) - half - l * 0.15f * Sin(PI * (t - 0.27f) / 0.2f) : 9; if (d > 1 && tail > 1 && fin > 1) return k.Lift(-0.03f * sh);
                if (d < 1) { float patch = Noise(u / (l * 0.2f) + seed, v / (l * 0.14f), c.K); var body = Ink.Mix(skin, mark, Step(0.02f, 0.1f, patch)).Lift(-0.05f * Pow(Abs(v) / Max(1, half), 3) + 0.018f * Exp(-Abs(v) / 2)); if (t is > 0.09f and < 0.14f && Abs(Abs(v) - half * 0.62f) < l * 0.016f) body = c.Lo.At(0.14f); return Ink.Mix(k, body, In(c, d)); }
                return Ink.Mix(k, skin.Lift(-0.03f + 0.02f * Sin(v * 1.2f)), 0.55f * In(c, Min(tail, fin)));
            });
        }
        foreach (var (x, y, n) in Sheet.Scatter(c, 180, 2))
        {
            if (Hash(n, 5, c.K) > 0.5f) continue; float r = 26 + 40 * Hash(n, 6, c.K), a = Hash(n, 7, c.K) * 6.3f; var pad = Ink.Mix(c.T(1), c.T(2), Hash(n, 8, c.K)).At(0.245f); bool bloom = Hash(n, 9, c.K) > 0.72f; var petal = Ink.Mix(c.Accent, c.Hi, 0.3f).At(0.345f);
            s.Stamp(x, y, r + 12, (dx, dy, k) => { float q = Len(dx, dy), t = Atan2(dy, dx) - a; t -= 2 * PI * Round(t / (2 * PI)); float d = Max(q - r, (0.24f - Abs(t)) * q); if (d > 1) return k.Lift(-0.035f * Exp(-Max(0, Len(dx - 4, dy - 6) - r) / 4) ); float vein = Exp(-Abs(Frac(t * 13 / (2 * PI)) - 0.5f) * q / 3.4f); k = Ink.Mix(k, pad.Lift(0.03f * vein + 0.02f * q / r - 0.015f), In(c, d)); if (bloom) { float f = Abs(Frac(t * 8 / (2 * PI)) - 0.5f) * 2, e = r * (0.24f + 0.26f * (1 - f)); if (q < e) k = petal.Lift(-0.05f * Exp(-q / (r * 0.12f)) - 0.025f * f); } return k; });
        }
        return s.Done();
    }

    static Shade Birch(Canvas c)
    {
        var bark = Ink.Mix(c.Hi, c.T(1), 0.2f).Rich(0.7f).At(0.335f); var scar = c.Lo.At(0.14f); var air = Ink.Mix(c.T(1), c.Accent, 0.4f); var s = new Sheet(c, (x, y) => Ink.Mix(c.Base.At(0.185f), air.At(0.255f), 0.5f + 0.5f * Clouds(x / 90, y / 70, 4, c.K)).Lift(-0.03f * y / c.Y));
        for (int l = 0; l < 3; l++) for (int i = 0; i < 13; i++)
        {
            if (Hash(i, l, c.K + 1) > 0.66f) continue; float w = (5 + 8.5f * l) * (0.8f + 0.5f * Hash(i, l, c.K + 2)), at = c.X * (i + Hash(i, l, c.K + 3)) / 12, lean = (Hash(i, l, c.K + 4) - 0.5f) * 0.12f, far = (2 - l) * 0.33f; int id = i * 5 + l;
            s.Stamp(at, c.Y / 2, c.Y * 0.56f, (dx, dy, k) =>
            {
                float d = dx - dy * lean - 5 * Sin(dy / 170 + id), e = Abs(d) - w; if (e > 1) return k; float q = d / w, z = dy + 9 * q * q, m = Noise(q * 0.9f + id * 9, z / 9, c.K), big = Noise(id * 3.3f, z / 58, c.K + 5), ring = Step(0.36f, 0.5f, m + 0.35f * big) * Step(1.15f, 0.3f, Abs(q) * (0.6f + Hash((int)(z / 9), id, 3))), eye = Step(0.62f, 0.7f, big + 0.12f * Noise(q * 2, z / 12)) * Step(0.95f, 0.5f, Abs(q));
                var t = Ink.Mix(bark.Lift(-0.085f * Pow(Abs(q), 2.4f) - (q > 0 ? 0.025f * q : 0)), scar, Math.Clamp(ring * 0.85f + eye, 0, 1)); return Ink.Mix(k, Ink.Mix(t, air.At(0.25f), far), In(c, e));
            });
        }
        return s.Done();
    }

    static Shade Cactus(Canvas c)
    {
        float sx = c.X * c.R(1, 0.3f, 0.8f), sy = c.Y * c.R(2, 0.34f, 0.48f), r = c.Y * c.R(3, 0.13f, 0.21f); var sky = Ink.Mix(c.Base, c.T(1), 0.4f).At(0.205f); var dusk = Ink.Mix(c.Accent, c.T(1), 0.35f).At(0.29f); var dark = c.Lo.At(0.14f);
        var plants = Enumerable.Range(0, 11).Select(i => (x: c.X * (i + Hash(i, 1, c.K)) / 11, h: c.Y * (0.11f + 0.2f * Pow(Hash(i, 2, c.K), 1.6f)), a: 0.35f + 0.25f * Hash(i, 3, c.K), b: 0.45f + 0.25f * Hash(i, 4, c.K), kind: Hash(i, 5, c.K))).ToArray();
        return (x, y) =>
        {
            var k = Ink.Mix(sky, dusk, Step(0, c.Y * 0.66f, y)); float d = Len(x - sx, y - sy); k = Ink.Mix(k, c.Accent.At(0.35f), In(c, d - r)); k = Ink.Mix(k, dusk.Lift(0.03f), 0.4f * Exp(-Max(0, d - r) / 60) * (d > r ? 1 : 0));
            for (int l = 0; l < 2; l++) { float cell = 330 - 90 * l; int i = (int)Floor(x / cell); float top = 9e9f; for (int j = i - 1; j <= i + 1; j++) { float mx = (j + 0.5f + 0.4f * (Hash(j, l, c.K + 6) - 0.5f)) * cell, half = cell * (0.16f + 0.3f * Hash(j, l, c.K + 7)), e = Abs(x - mx) - half; float h = c.Y * (0.09f + 0.15f * Hash(j, l, c.K + 8)), slope = e < 0 ? 0 : Floor(e / 9) * 11 + 4; top = Min(top, c.Y * (0.66f + 0.05f * l) - h + slope + 3 * Noise(x / 9, l)); } if (y > top) k = Ink.Mix(dusk, dark, 0.38f + 0.27f * l).Lift(0.014f * Sin(y / 5.5f + 2 * Noise(x / 70, y / 20))); }
            float ground = c.Y * 0.82f + 24 * Noise(x / 260, 9, c.K); float best = 99; foreach (var (px, h, a, b, kind) in plants) { float u = x - px, v = ground - y + 6, w = h * 0.075f + 3; if (Abs(u) > h * 0.6f || v < -4 || v > h * 1.2f) continue; if (kind < 0.28f) { float q = Len(u, v * 1.0f); float an = Atan2(v, u); best = Min(best, q - h * 0.42f * (0.35f + 0.65f * Pow(Abs(Sin(an * 7)), 0.7f))); continue; } best = Min(best, Seg(u, v, 0, 0, 0, h) - w); float o = h * 0.27f; best = Min(best, Min(Seg(u, v, 0, h * a, o, h * a), Seg(u, v, o, h * a, o, h * (a + 0.33f))) - w * 0.72f); if (kind > 0.5f) best = Min(best, Min(Seg(u, v, 0, h * b, -o, h * b), Seg(u, v, -o, h * b, -o, h * (b + 0.24f))) - w * 0.72f); }
            k = Ink.Mix(k, dark, In(c, best)); return Ink.Mix(k, dark.Lift(-0.01f + 0.01f * Noise(x / 30, y / 8)), Step(-1, 1, y - ground));
        };
    }

    static Shade Palms(Canvas c)
    {
        var p = new Plate(c); int s = 0; float R(float a, float b) => a + (b - a) * Hash(++s, 4, c.K); float hy = c.Y * R(0.58f, 0.68f), sx = c.X * R(0.35f, 0.7f), r = c.Y * R(0.12f, 0.18f);
        for (int t = 0; t < 6; t++)
        {
            float x0 = c.X * (t % 2 == 0 ? R(-0.02f, 0.3f) : R(0.7f, 1.02f)), tall = c.Y * R(0.42f, 0.82f), lean = R(-0.32f, 0.32f) * tall, x1 = x0 + lean, y1 = c.Y - tall; p.Curve(q => (x0 + lean * q * q, c.Y + 10 - (tall + 10) * q), 26, 4.6f); int n = 10; float size = tall * R(0.24f, 0.32f);
            for (int i = 0; i < n; i++) { float a = -PI * 0.5f + (i - (n - 1) / 2f) * 0.62f + R(-0.12f, 0.12f), l = size * R(0.8f, 1.1f); (float x, float y) At(float q) => (x1 + Cos(a) * l * q, y1 + Sin(a) * l * q * 0.85f + l * 0.75f * q * q); p.Curve(At, 14, 1.5f); for (int j = 2; j < 26; j++) { float q = j / 26f; var (bx, by) = At(q); var (ex, ey) = At(Min(1, q + 0.03f)); float dx = ex - bx, dy = ey - by, m = Len(dx, dy) + 0.01f, k = l * 0.25f * Sin(PI * Pow(q, 0.7f)) + 3; dx /= m; dy /= m; for (int e = -1; e <= 1; e += 2) p.Line(bx, by, bx + (dx * 0.7f - dy * e * 0.6f) * k, by + (dy * 0.7f + dx * e * 0.6f) * k + k * 0.35f, 1); } }
        }
        var high = Ink.Mix(c.Base, c.T(2), 0.4f).At(0.18f); var low = Ink.Mix(c.Accent, c.T(1), 0.3f).Rich(1.15f).At(0.315f); var dark = c.Lo.At(0.128f); return (x, y) =>
        {
            Ink k; float d = Len(x - sx, y - hy + r * 0.35f); if (y < hy) { float band = Floor(y / hy * 9) / 9; k = Ink.Mix(high, low, Pow(band * 0.75f + y / hy * 0.25f, 1.3f)); k = Ink.Mix(k, c.Accent.At(0.37f), In(c, d - r)); } else { float z = y - hy, w = Noise(x / (16 + z * 0.4f), 330 / (z + 6), c.K); k = Ink.Mix(low, high, Step(0, c.Y - hy, z)).Lift(-0.03f + 0.02f * w); k = Ink.Mix(k, c.Accent.At(0.35f), 0.75f * Step(0.05f, 0.4f, w + 0.75f * Exp(-Pow((x - sx) / (r * 0.8f + z * 0.25f), 2)) - 0.42f)); }
            return Ink.Mix(k, dark, p[x, y]);
        };
    }

    static Shade Ferns(Canvas c)
    {
        var p = new Plate(c); int s = 0; float R(float a, float b) => a + (b - a) * Hash(++s, 6, c.K); for (int f = 0; f < 17; f++)
        {
            bool side = f % 3 == 0; float x = side ? (R(0, 1) < 0.5f ? -10 : c.X + 10) : c.X * R(0, 1), y = side ? c.Y * R(0.1f, 0.9f) : c.Y + 10, l = c.Y * R(0.42f, 0.95f), a = side ? (x < 0 ? R(-0.7f, 0.1f) : PI + R(-0.1f, 0.7f)) : -PI / 2 + R(-0.5f, 0.5f), curl = R(-1.1f, 1.1f); var spine = new (float x, float y, float a)[41]; for (int i = 0; i <= 40; i++) { spine[i] = (x, y, a); x += Cos(a) * l / 40; y += Sin(a) * l / 40; a += curl / 40 * (0.4f + i / 26f); }
            for (int i = 0; i < 40; i++) p.Line(spine[i].x, spine[i].y, spine[i + 1].x, spine[i + 1].y, 1.7f * (1 - i / 48f), 1, 0, f); for (int i = 4; i < 40; i++) { float t = i / 40f, m = l * 0.21f * Pow(Sin(PI * Pow(t, 0.62f)), 0.8f) + 2; var q = spine[i]; for (int e = -1; e <= 1; e += 2) { float b = q.a + e * 1.05f; for (int j = 0; j < 8; j++) { float u = j / 8f, bx = q.x + Cos(b) * m * u, by = q.y + Sin(b) * m * u, w = Max(0.7f, l / 40 * 0.36f * (1 - u)); p.Line(bx, by, bx + Cos(b) * m / 8, by + Sin(b) * m / 8, w, 0.82f - 0.25f * u, 0, f); } } }
        }
        return (x, y) => Ink.Mix(Ink.Mix(c.Base, c.Soft(x, y), 0.6f).At(0.165f), Pal(c, p.Who(x, y)).At(0.235f + 0.017f * (p.Who(x, y) % 6)), p[x, y]);
    }

    static Shade Mushrooms(Canvas c)
    {
        var night = c.Lo.At(0.135f); var s = new Sheet(c, (x, y) => { float g = Hills(c, x, 0, 0.9f, 40); var k = Ink.Mix(night, c.Soft(x, y).At(0.205f), 0.8f * y / c.Y); for (int i = 0; i < 9; i++) { float tx = c.X * (i + Hash(i, 1, c.K)) / 9, w = 9 + 16 * Hash(i, 2, c.K); k = Ink.Mix(k, night, 0.7f * Step(w + 3, w - 3, Abs(x - tx - 9 * Noise(y / 90, i)) - 14 * Exp(-(c.Y - y) / 60))); } return y > g ? night.Lift(0.012f * Noise(x / 6, y / 4)) : k; });
        foreach (var n in Enumerable.Range(0, 26).OrderBy(i => Hash(i, 9, c.K)))
        {
            float h = Hash(n, 3, c.K), r = 18 + 66 * h * h, x = c.X * (n + Hash(n, 4, c.K)) / 26, foot = c.Y * (0.86f + 0.1f * h), tall = r * (1.15f + 1.1f * Hash(n, 5, c.K)), lean = (Hash(n, 6, c.K) - 0.5f) * 0.4f; var ink = Pal(c, n + 3).Rich(1.35f); int id = n;
            s.Stamp(x, foot - tall, tall + r * 1.7f, (dx, dy, k) =>
            {
                float u = dx + dy * lean, d = Len(u, dy) / r; k = Ink.Mix(k, ink.At(0.27f), 0.4f * Exp(-Max(0, d - 0.8f) * 1.5f)); if (dy > 0 && dy < tall) { float w = r * (0.13f + 0.07f * dy / tall + 0.05f * Exp(-dy / (r * 0.15f))); float e = Abs(u) - w; k = Ink.Mix(k, Ink.Mix(ink, c.Hi, 0.5f).At(0.3f - 0.085f * dy / tall).Lift(-0.03f * u / w), In(c, e)); }
                float cap = Max(Len(u / r, (dy - r * 0.12f) / (r * 0.74f)) - 1, (dy - r * 0.12f * (1 - u * u / (r * r) * 1.4f) - r * 0.05f) / r) * r * 0.75f; if (cap < 1) { var top = ink.At(0.3f).Lift(-0.045f * u / r * 0.6f - 0.05f * dy / r - 0.02f); if (dy > -r * 0.03f) top = top.Lift(-0.06f + 0.03f * Abs(Sin(u / r * 22))); else { float sx = u / r * 3.1f, sy = dy / r * 3.6f; int i = (int)Floor(sx), j = (int)Floor(sy); float q = Len(sx - i - 0.5f - 0.3f * (Hash(i, j, id) - 0.5f), (sy - j - 0.5f) * 1.3f); if (q < 0.17f + 0.14f * Hash(i, j, id + 9)) top = Ink.Mix(ink, c.Hi, 0.6f).At(0.355f); } k = Ink.Mix(k, top, In(c, cap)); } return k;
            });
        }
        return s.Done();
    }

    static Shade Butterflies(Canvas c)
    {
        var s = new Sheet(c, (x, y) => c.Soft(x, y).Lift(-0.045f)); foreach (var (x, y, n) in Sheet.Scatter(c, 172, 1))
        {
            float h = Hash(n, 5, c.K), r = 34 + 62 * h * h, a = (Hash(n, 6, c.K) - 0.5f) * 2.2f, fold = 0.72f + 0.28f * Hash(n, 7, c.K); if (Hash(n, 10, c.K) > 0.86f) continue; var wing = Pal(c, (int)(Hash(n, 8, c.K) * 30)).Rich(1.3f).At(0.25f + 0.07f * h); var second = Ink.Mix(Pal(c, n + 2), wing, 0.4f).At(0.285f); var edge = c.Lo.At(0.135f); var spot = Ink.Mix(c.Accent, c.Hi, 0.4f).At(0.355f);
            (float d, float q) Lobe(float u, float v, float dir, float l, float wide) { float ca = Cos(dir), sa = Sin(dir), t = (u * ca + v * sa) / l, w = v * ca - u * sa; if (t is <= 0 or >= 1) return (90, 9); float half = l * wide * Pow(t, 0.8f) * Sqrt(Max(0, 1 - Pow(t, 4))); return (Abs(w) - half, Max(t, Abs(w) / Max(1, half) * 0.35f + t * 0.65f)); }
            s.Stamp(x, y, r * 1.15f + 4, (dx, dy, k) =>
            {
                var (u, v) = Turn(dx, dy, a); float su = Abs(u) / fold; if (Len(u / 0.13f, v - r * 0.05f) < r * 0.36f) return edge.Lift(0.02f * -u / r); var up = Lobe(su, v + r * 0.04f, -0.72f, r * 1.12f, 0.5f); var low = Lobe(su, v - r * 0.02f, 0.86f, r * 0.82f, 0.52f); low.d += r * 0.022f * Sin(Atan2(v, su) * 17); bool top = up.d < 1; float d = top ? up.d : low.d, q = top ? up.q : low.q;
                if (d > 1) { float t = -(v + r * 0.28f) / r; return t is > 0 and < 0.34f && Abs(Abs(u) - Pow(t, 1.5f) * r * 0.95f - r * 0.02f) < 1.1f ? Ink.Mix(k, edge, 0.85f) : k.Lift(-0.03f * Exp(-Max(0, Min(up.d, low.d)) / 6)); }
                float ang = Atan2(v, su), from = Len(su, v), rim = Step(0.8f, 0.86f, Max(q, 1 + d / (r * 0.17f))), vein = Abs(Frac(ang * 3.2f + 0.2f) - 0.5f) * from / 3.2f; var w = Ink.Mix(wing, second, top ? Step(0.45f, 0.8f, q) : 0.75f).Lift(-0.05f * (1 - q)); if (vein < 0.6f && from > r * 0.12f) w = Ink.Mix(w, edge, 0.75f); w = Ink.Mix(w, edge, rim); if (rim > 0.5f && Abs(Frac(ang * 6) - 0.5f) * from / 6 < r * 0.026f && d < -r * 0.035f && d > -r * 0.1f) w = spot; if (!top && Abs(Len(su * 0.7f, v) / r - 0.46f) < 0.05f && Abs(Frac(ang * 3.2f + 0.7f) - 0.5f) < 0.2f) w = spot; return Ink.Mix(k, w, In(c, d));
            });
        }
        return s.Done();
    }

    static Shade Feathers(Canvas c)
    {
        var s = new Sheet(c, (x, y) => Ink.Mix(c.Base, c.Soft(x, y), 0.5f).Lift(-0.055f)); foreach (var (x, y, n) in Sheet.Scatter(c, 158, 1))
        {
            float h = Hash(n, 5, c.K), l = 88 + 86 * h, a = Hash(n, 6, c.K) * 6.3f, bend = (Hash(n, 7, c.K) - 0.5f) * 0.6f, cut1 = 0.3f + 0.4f * Hash(n, 11, c.K), cut2 = 0.35f + 0.45f * Hash(n, 12, c.K); var ink = Ink.Mix(Pal(c, (int)(Hash(n, 8, c.K) * 30)), c.Hi, 0.2f).At(0.235f + 0.08f * h); bool bar = Hash(n, 9, c.K) > 0.6f, eye = Hash(n, 13, c.K) > 0.75f;
            s.Stamp(x, y, l * 1.12f, (dx, dy, k) =>
            {
                var (u, v) = Turn(dx, dy, a); v -= bend * l * (u / l) * (u / l) * 0.5f; float t = (u + l) / (2 * l); if (t is < 0 or > 1) return k; float rib = Abs(v) - 1.9f * (1 - t * 0.8f), q = (t - 0.15f) / 0.85f; if (q < 0) return Ink.Mix(k, ink.Lift(0.05f), In(c, rib)); float side = v > 0 ? 1 : 0.8f, half = l * 0.235f * Pow(Max(0, Sin(PI * Pow(q, 0.8f))), 0.6f) * side, slant = q - Abs(v) / l * 0.62f, d = Abs(v) - half; float cut = v > 0 ? cut1 : cut2; if (Abs(v) > half * 0.25f) d = Max(d, (0.02f * Abs(v) / Max(1, half) - Abs(slant - cut)) * l * 1.4f); if (slant < 0) d = Max(d, -slant * l); d += 1.5f * Sin(slant * l * 0.9f); if (d > 1 && rib > 1) return k.Lift(-0.028f * Exp(-Max(0, Abs(v) - half) / 6));
                var w = ink.Lift(0.02f * Sin(slant * l * 1.15f) + (v > 0 ? 0.014f : -0.02f) - 0.045f * Exp(-Abs(v) / 5)); if (bar && Frac(slant * 9) < 0.42f) w = w.Lift(-0.06f); if (q > 0.8f || eye && Len((q - 0.72f) * l * 1.7f, v) < l * 0.15f) w = Ink.Mix(w, c.Accent.At(0.31f), 0.65f); if (slant < 0.12f) w = w.Lift(0.04f); w = Ink.Mix(w, ink.Lift(0.07f), In(c, rib)); return Ink.Mix(k, w, In(c, Min(d, rib)));
            });
        }
        return s.Done();
    }

    static Shade Peacock(Canvas c)
    {
        float s = c.R(1, 128, 182), h = s * 0.5f; Ink plume = c.T(1).Rich(1.2f).At(0.21f), gold = Ink.Mix(c.Accent, c.Hi, 0.2f).At(0.33f), eye = c.T(2).Rich(1.3f).At(0.265f), core = c.Lo.At(0.14f); return (x, y) =>
        {
            for (int j = (int)Floor((y + s / 2) / h); ; j--)
            {
                float sh = (j & 1) * s / 2, cy = j * h, dy = (y - cy) / (s / 2); int i = (int)Floor((x - sh) / s); float cx = (i + 0.5f) * s + sh, dx = (x - cx) / (s / 2), d = Len(dx, dy); if (d > 1 && dy < 1.5f) continue;
                float from = Atan2(dx, 1.1f - dy), barb = 0.017f * Sin(from * 92 + d * 5) + 0.01f * Sin(from * 37), e = Len(dx, (dy + 0.5f) * (dy > -0.5f ? 0.82f : 1.1f)); var k = Ink.Mix(plume, c.Soft(Math.Clamp(cx, 0, c.X), Math.Clamp(cy, 0, c.Y)), 0.4f).Lift(barb + 0.012f - 0.06f * Pow(Min(1, d), 7)); void On(Ink ink, float q) => k = Ink.Mix(k, ink, Step(c.Px / s * 2.4f, -c.Px / s * 2.4f, q));
                On(gold.Lift(barb * 1.6f - 0.04f), e - 0.4f); On(eye.Lift(barb * 0.8f), e - 0.32f); On(gold.Lift(barb * 0.6f), e - 0.215f); On(core, Max(Len(dx, dy + 0.47f) - 0.155f, 0.075f - Len(dx, dy + 0.29f))); if (Abs(dx) < 0.014f && dy > -0.12f) k = gold.Lift(-0.06f); return k;
            }
        };
    }

    static Shade TreeRings(Canvas c)
    {
        float cx = c.X * c.R(1, 0.3f, 0.75f), cy = c.Y * c.R(2, 0.3f, 0.75f), R = c.X * c.R(3, 0.46f, 0.62f); var late = c.Lo.At(0.165f); var early = Ink.Mix(c.Hi, c.T(1), 0.4f).At(0.315f); float[] crack = [c.R(4, 0, 6.28f), c.R(5, 0, 6.28f), c.R(6, 0, 6.28f)];
        return (x, y) =>
        {
            float dx = x - cx, dy = (y - cy) * 1.08f, r = Len(dx, dy) + 0.1f, ux = dx / r, uy = dy / r, w = r * (1 + 0.10f * Noise(ux * 1.3f, uy * 1.3f, c.K) + 0.035f * Noise(ux * 4 + r / 260, uy * 4, c.K + 1)) + 2 * Noise(x / 15, y / 15, c.K); if (w > R) { float b = w - R; if (b < 34) return late.Lift(0.03f * Noise(ux * 60, b / 9, 4) - 0.02f); return Ink.Mix(c.Base, c.Soft(x, y), 0.4f).At(0.16f).Lift(-0.03f * Exp(-(b - 34) / 20)); }
            float t = w / 10.5f + 2.6f * Noise(w / 72, 7, c.K), f = Frac(t); int i = (int)t; float year = Hash(i, 3, c.K); var k = Ink.Mix(early.Lift(0.03f * (year - 0.5f)), late, Pow(f, 2.6f) * (0.5f + 0.35f * year)); k = Ink.Mix(k, late, 0.28f * Step(R * 0.45f, 0, w)); k = k.Lift(0.008f * Noise(ux * 90, uy * 90 + r / 90, 6));
            float ang = Atan2(dy, dx); foreach (float q in crack) { float d = ang - q; d -= 2 * PI * Round(d / (2 * PI)); float off = Abs(d * r + 5 * Noise(r / 28, q)) - 3.4f * Step(R * 0.1f, R * 0.9f, r) + 0.4f; if (Abs(d) < 0.5f) k = Ink.Mix(k, c.Lo.At(0.13f), Step(0.8f, -0.4f, off)); } return k;
        };
    }

    static Shade Honeycomb(Canvas c)
    {
        float s = c.R(1, 58, 86), h = s * 0.8660254f; var wax = Ink.Mix(c.Accent, c.Hi, 0.35f).At(0.33f); var honey = Ink.Mix(c.Accent, c.T(1), 0.3f).Rich(1.3f); var dark = c.Lo.At(0.15f); return (x, y) =>
        {
            int j = (int)Floor(y / h), bi = 0, bj = 0; float best = 1e9f, cx = 0, cy = 0; for (int b = j - 1; b <= j + 1; b++) { float o = (b & 1) * s / 2; int i = (int)Round((x - o) / s); float px = i * s + o, py = (b + 0.5f) * h, d = (x - px) * (x - px) + (y - py) * (y - py); if (d < best) (best, cx, cy, bi, bj) = (d, px, py, i, b); }
            float dx = x - cx, dy = y - cy, e = s / 2 - Max(Abs(dx), Abs(dx) * 0.5f + Abs(dy) * 0.8660254f), n = Hash(bi, bj, c.K), full = Noise(cx / 330, cy / 260, c.K) + 0.5f * (n - 0.5f); if (e < s * 0.07f) return wax.Lift(-0.06f + 0.05f * e / (s * 0.07f) - 0.03f * (dy + dx) / s); float q = (e - s * 0.07f) / (s * 0.43f), shade = 0.055f * (dy + dx) / s; if (full < -0.18f) return dark.Lift(shade * 1.3f + 0.03f * Exp(-q * 9)); var k = Ink.Mix(honey, c.Sharp(cx, cy), 0.25f).At(0.235f + 0.06f * n).Lift(-shade * 0.9f + 0.025f * q); float g = Len(dx + s * 0.13f, (dy + s * 0.17f) * 1.7f) / s; return k.Lift(0.06f * Exp(-g * g * 120) - 0.03f * Exp(-q * 12));
        };
    }

    static Shade Web(Canvas c)
    {
        var p = new Plate(c); var dew = new Plate(c); float cx = c.X * c.R(1, 0.5f, 0.78f), cy = c.Y * c.R(2, 0.25f, 0.5f); const int n = 19; var ang = Enumerable.Range(0, n).Select(i => (i + 0.5f * (Hash(i, 1, c.K) - 0.5f)) * 2 * PI / n).ToArray(); for (int i = 0; i < n; i++) p.Line(cx, cy, cx + Cos(ang[i]) * c.X, cy + Sin(ang[i]) * c.X, 0.7f, 0.85f);
        for (int r = 0; r < 34; r++) for (int i = 0; i < n; i++)
        {
            float a = ang[i], b = ang[(i + 1) % n] + (i == n - 1 ? 2 * PI : 0), r1 = 16 + (r + i / (float)n) * 21 * (1 + r * 0.014f) + 5 * Hash(r, i, c.K), r2 = 16 + (r + (i + 1) / (float)n) * 21 * (1 + r * 0.014f) + 5 * (i == n - 1 ? Hash(r + 1, 0, c.K) : Hash(r, i + 1, c.K)); if (Hash(r, i, c.K + 1) > 0.955f) continue; float x1 = cx + Cos(a) * r1, y1 = cy + Sin(a) * r1, x2 = cx + Cos(b) * r2, y2 = cy + Sin(b) * r2, mx = (x1 + x2) / 2 + (cx - (x1 + x2) / 2) * 0.09f, my = (y1 + y2) / 2 + (cy - (y1 + y2) / 2) * 0.09f + 1.5f;
            (float, float) At(float t) => (x1 * (1 - t) * (1 - t) + 2 * mx * t * (1 - t) + x2 * t * t, y1 * (1 - t) * (1 - t) + 2 * my * t * (1 - t) + y2 * t * t); p.Curve(At, 7, 0.55f, 0.75f); int drops = (int)(Len(x2 - x1, y2 - y1) / 11); for (int d = 0; d < drops; d++) { float h = Hash(r * 40 + i, d, c.K + 2); if (h > 0.34f) continue; var (u, v) = At((d + 0.5f) / drops); if (u > -5 && v > -5 && u < c.X + 5 && v < c.Y + 5) dew.Line(u, v, u, v, 1 + 4.4f * h, 1, 0.9f); }
        }
        var silk = Ink.Mix(c.Hi, c.Accent, 0.25f).At(0.33f); return (x, y) => Ink.Mix(Ink.Mix(c.Lo.At(0.14f), c.Soft(x, y).At(0.235f), 0.35f + 0.6f * Exp(-Len(x - cx, y - cy) / 420)), silk, p[x, y] * 0.75f) is var k ? Ink.Mix(k, silk.At(0.375f), dew[x, y]) : default;
    }

    static Shade CanyonWall(Canvas c)
    {
        float slope = c.R(1, -0.12f, 0.12f), gx = c.X * c.R(2, 0.35f, 0.7f); return (x, y) =>
        {
            float side = x < gx ? -1 : 1, rim = Abs(x - gx - 60 * Noise(y / 150, 1, c.K)) - (26 + 120 * Pow(1 - y / c.Y, 1.6f)); if (rim < 0) return Ink.Mix(c.Accent.At(0.3f), c.T(1).At(0.25f), y / c.Y).Lift(-0.05f * Exp(rim / 8) + 0.02f);
            float flute = Noise(x / 44, y / 420, c.K + 2) + 0.45f * Noise(x / 17, y / 260, c.K + 3), v = y + slope * side * x + 34 * Noise(x / 280, y / 400, c.K) + 9 * flute, t = v / 25 + 2.2f * Noise(v / 95, 5, c.K); int i = (int)Floor(t); float f = t - i, h = Hash(i, 6, c.K), hard = Hash(i, 7, c.K) > 0.5f ? 1 : 0; var k = Ink.Mix(Pal(c, (int)(h * 40)), c.Base, 0.35f).At(0.215f + 0.075f * h);
            return Ink.Mix(k, c.Soft(x, y), 0.2f).Lift(0.055f * flute * (0.6f + 0.6f * hard) + 0.028f * hard * Exp(-f * 7) - 0.055f * Exp(-(1 - f) * 9) * hard + 0.012f * Noise(x / 5, y / 3) - 0.07f * Exp(-rim / 18) + 0.02f * side);
        };
    }

    static Shade Islands(Canvas c)
    {
        var sea = Ink.Mix(c.Base, c.T(1), 0.5f).At(0.165f); var shore = Ink.Mix(c.T(1), c.Accent, 0.2f).At(0.275f); var sand = Ink.Mix(c.Hi, c.Accent, 0.4f).At(0.345f); var land = c.T(2).Rich(1.2f).At(0.225f); if (Abs(land.A - shore.A) + Abs(land.B - shore.B) < 0.03f) land = c.Accent.At(0.215f); float rx = c.X * c.R(1, 0.1f, 0.9f), ry = c.Y * c.R(2, 0.1f, 0.9f);
        float H(float x, float y) => Clouds(x / 330, y / 330, 6, c.K) + 0.07f; return (x, y) =>
        {
            float h = H(x, y), w = 0.008f; if (h > 0.19f) { float lit = (h - H(x + 3, y + 3)) * 2.6f; var g = Ink.Mix(land, sand, 0.35f * Step(0.42f, 0.62f, h)); return Ink.Mix(sand, g.Lift(Math.Clamp(lit, -0.05f, 0.05f) + 0.02f * Floor((h - 0.19f) * 11)), Step(0.205f - w, 0.205f + w, h)); }
            float depth = Floor(Math.Clamp(h + 0.25f, 0, 0.44f) / 0.088f) / 5; var k = Ink.Mix(sea, shore, depth); float a = Atan2(y - ry, x - rx) * 16 / (2 * PI), line = Abs(a - Round(a)) * 2 * PI / 16 * Len(x - rx, y - ry); if (line < 0.7f && Frac(Len(x - rx, y - ry) / 13) < 0.55f) k = k.Lift(0.035f); return Ink.Mix(k, sand, 0.9f * Step(0.176f, 0.19f, h));
        };
    }

    static Shade CrystalCave(Canvas c)
    {
        var s = new Sheet(c, (x, y) => Ink.Mix(c.Lo.At(0.14f), c.Soft(x, y), 0.5f)); float[] bx = [c.X * c.R(1, 0, 0.35f), c.X * c.R(2, 0.65f, 1), c.X * c.R(3, 0.3f, 0.7f)]; float[] by = [c.Y * 1.03f, c.Y * c.R(4, 0.75f, 1.05f), -c.Y * 0.05f]; for (int g = 0; g < 3; g++)
        {
            int n = 17; foreach (int i in Enumerable.Range(0, n).OrderBy(q => Hash(q, g, c.K))) { float mid = by[g] < 0 ? PI / 2 : -PI / 2, a = mid + (i - (n - 1) / 2f) / n * 2.7f + 0.16f * (Hash(i, g, c.K + 1) - 0.5f), l = c.Y * (0.24f + 0.42f * Hash(i, g, c.K + 2)) * (1 - 0.3f * Abs(a - mid) / 1.4f), w = l * (0.05f + 0.05f * Hash(i, g, c.K + 3)), cut = 0.2f + 0.5f * Hash(i, g, c.K + 4), ca = Cos(a), sa = Sin(a), ox = bx[g], oy = by[g]; var ink = Ink.Mix(Pal(c, i), c.Accent, 0.25f).Rich(1.25f);
                s.Stamp(ox + ca * l / 2, oy + sa * l / 2, l / 2 + w + 4, (dx, dy, k) => { float u = dx * ca + dy * sa + l / 2, v = dy * ca - dx * sa, tip = l - w * 2.1f, half = u < tip ? w : w * (l - u) / (w * 2.1f), d = Max(Abs(v) - half, -u); if (d > 1) return k; float seam = (cut - 0.5f) * 1.2f * half, e1 = Abs(v - seam), face = v < seam ? 0.045f : -0.03f; if (u > tip) face += v < seam ? 0.02f : 0.012f; float glint = 0.05f * Exp(-e1 / 0.9f) + 0.035f * Exp(d / 1.1f) + 0.03f * Exp(-Pow((u / l - 0.6f + v / l) * 9, 2)); return Ink.Mix(k, Ink.Mix(ink.At(0.255f), c.Lo, 0.55f * Step(l * 0.6f, 0, u)).Lift(face + glint + 0.015f * Noise(u / 40, v / 6, i)), In(c, d) * 0.93f); }); }
        }
        return s.Done();
    }

    static Shade Dandelions(Canvas c)
    {
        var p = new Plate(c); int s = 0; float R(float a, float b) => a + (b - a) * Hash(++s, 7, c.K); void Seed(float x, float y, float a, float l, float k) { float ex = x + Cos(a) * l, ey = y + Sin(a) * l; p.Line(x, y, ex, ey, 0.55f, 0.55f * k); p.Line(x, y, x - Cos(a) * l * 0.16f, y - Sin(a) * l * 0.16f, 1.6f, 0.9f * k); for (int i = -4; i <= 4; i++) { float b = a + i * 0.24f; p.Line(ex, ey, ex + Cos(b) * l * 0.42f, ey + Sin(b) * l * 0.42f, 0.45f, 0.75f * k); } }
        for (int h = 0; h < 4; h++) { float x = c.X * (h + R(0.15f, 0.85f)) / 4, y = c.Y * R(0.25f, 0.72f), r = c.Y * R(0.08f, 0.17f), lean = R(-60, 60); p.Curve(t => (x + lean * t * t, y + (c.Y + 20 - y) * t), 20, 2.2f, 0.7f); int n = 62; for (int i = 0; i < n; i++) { float a = i * 2.39996f, d = Sqrt((i + 0.5f) / n); if (h % 2 == 1 && a % (2 * PI) < 1.3f && d > 0.4f) continue; float sx = x + Cos(a) * r * 0.16f * d, sy = y + Sin(a) * r * 0.16f * d; Seed(sx, sy, a, r * (0.35f + 0.65f * d), 0.45f + 0.55f * d); } p.Line(x, y, x, y, r * 0.1f, 1); }
        for (int i = 0; i < 30; i++) Seed(c.X * R(0, 1), c.Y * R(0, 0.95f), -PI / 2 + R(-0.9f, 0.9f), R(16, 44), R(0.45f, 1)); var down = Ink.Mix(c.Hi, c.Accent, 0.2f).At(0.36f); return (x, y) => Ink.Mix(Ink.Mix(c.Base, c.Soft(x, y), 0.7f).At(0.17f + 0.06f * y / c.Y), down, p[x, y] * 0.92f);
    }

    static Shade Fire(Canvas c)
    {
        var night = c.Lo.At(0.13f); var red = Ink.Mix(c.Accent, c.T(1), 0.35f).Rich(1.4f).At(0.225f); var hot = c.Accent.Rich(1.2f).At(0.315f); var tip = Ink.Mix(c.Accent, c.Hi, 0.55f).At(0.375f); return (x, y) =>
        {
            float up = (c.Y - y) / c.Y, sway = 60 * Noise(x / 260, y / 210, c.K) * up, u = (x + sway) / 120, v = y / 250, q = Noise(u, v * 1.1f, c.K + 1), n = 0.62f * Noise(u + 0.75f * q, v + 0.3f * q, c.K + 2) + 0.36f * Noise(u * 2.2f + q, v * 1.7f, c.K + 3) + 0.18f * Noise(u * 4.7f + q, v * 3.1f, c.K + 4), heat = 1.12f - up * 1.62f + n * 1.25f * (0.4f + up) + 0.16f * Noise(x / 330, 2, c.K + 5);
            var k = Ink.Mix(night, red, Step(0.02f, 0.3f, heat)); k = Ink.Mix(k, hot, Step(0.3f, 0.62f, heat)); k = Ink.Mix(k, tip, Step(0.68f, 1.12f, heat)); float gx = 46, gy = 62; int i = (int)Floor(x / gx), j = (int)Floor(y / gy); float e = Len(x - (i + Hash(i, j, c.K + 6)) * gx, (y - (j + Hash(i, j, c.K + 7)) * gy) * 0.7f); return Hash(i, j, c.K + 8) < 0.3f ? Ink.Mix(k, tip, 0.85f * Exp(-e * e / 2.4f)) : k;
        };
    }

    static Shade Sunflower(Canvas c)
    {
        float cx = c.X * c.R(1, 0.35f, 0.72f), cy = c.Y * c.R(2, 0.35f, 0.65f), gap = c.R(3, 12.5f, 17); var s = new Sheet(c, (x, y) => Ink.Mix(c.Lo.At(0.145f), c.Soft(x, y), 0.35f)); int n = (int)Pow(Len(c.X, c.Y) * 0.72f / gap, 2); Ink a = c.T(1), b = c.Accent; for (int i = 0; i < n; i++)
        {
            float r = gap * Sqrt(i + 0.6f), t = i * 2.3999632f, x = cx + r * Cos(t), y = cy + r * Sin(t); if (x < -20 || y < -20 || x > c.X + 20 || y > c.Y + 20) continue; float size = gap * (0.62f + 0.16f * Sin(r / 62)), m = 0.5f + 0.5f * Sin(r / 88 + (i % 21) * 2 * PI / 21), ct = Cos(t), st = Sin(t); var ink = Ink.Mix(Ink.Mix(a, b, m), c.Sharp(Math.Clamp(x, 0, c.X), Math.Clamp(y, 0, c.Y)), 0.3f).At(0.2f + 0.12f * (i % 34) / 34f + 0.03f * m);
            s.Stamp(x, y, size * 1.5f, (dx, dy, k) => { float u = dx * ct + dy * st, v = dy * ct - dx * st, d = Abs(u) / (size * 1.15f) + Abs(v) / (size * 0.72f); float e = (Pow(Abs(u) / (size * 1.15f), 1.5f) + Pow(Abs(v) / (size * 0.72f), 1.5f) - 1) * size * 0.5f; return e > 1 ? k : Ink.Mix(k, ink.Lift(0.05f * (-dx - dy) / size + 0.03f * Exp(-Abs(v) / 1.2f)), In(c, e)); });
        }
        return s.Done();
    }

    static Shade Shells(Canvas c)
    {
        var s = new Sheet(c, (x, y) => Ink.Mix(c.Base, c.Soft(x, y), 0.45f).Lift(-0.04f + 0.01f * Sin((y + 20 * Noise(x / 90, y / 60, c.K)) / 4.6f))); foreach (var (x, y, n) in Sheet.Scatter(c, 112, 1))
        {
            float h = Hash(n, 5, c.K), r = 20 + 44 * h, a = Hash(n, 6, c.K) * 6.3f; int ribs = 9 + (int)(Hash(n, 7, c.K) * 5); var ink = Ink.Mix(Pal(c, (int)(Hash(n, 8, c.K) * 30)), c.Hi, 0.35f).At(0.235f + 0.08f * h); var band = Ink.Mix(c.Accent, ink, 0.45f); bool spiral = Hash(n, 9, c.K) > 0.72f;
            s.Stamp(x, y, r * 1.35f, (dx, dy, k) =>
            {
                var (u, v) = Turn(dx, dy, a); if (spiral) { float q0 = Len(u, v), t0 = Atan2(v, u), turn = Log(q0 / r + 0.001f) / 0.2f - t0, w0 = Frac(turn / (2 * PI)); float edge = r * Exp(0.2f * (t0 - PI)) * 1.0f; if (q0 > edge) return k.Lift(-0.03f * Exp(-(q0 - edge) / 5)); return Ink.Mix(k, Ink.Mix(ink, band, 0.4f * Step(0.6f, 0.9f, w0)).Lift(0.075f * Sin(PI * w0) - 0.05f + 0.012f * Sin(t0 * 34)), In(c, q0 - edge)); }
                v += r * 0.62f; float q = Len(u, v), t = Atan2(u, v), wide = 1.02f; if (Abs(t) > wide + 0.1f || v < -r * 0.12f) return k; float f = Frac(t / wide * ribs / 2 + 0.5f), lim = r * 1.42f * (1 - 0.16f * t * t) + r * 0.055f * Sin(PI * f), d = Max(q - lim, (Abs(t) - wide) * q); float ear = Box(u, v - r * 0.08f, r * 0.3f, r * 0.1f, 2); if (d > 1 && ear > 1) return k.Lift(-0.03f * Exp(-Max(0, d) / 5)); var w = ink.Lift(0.07f * Sin(PI * f) - 0.045f); w = Ink.Mix(w, band, 0.5f * Step(0.2f, 0.9f, Sin(q / r * 13 + n))); return Ink.Mix(k, w.Lift(-0.03f * (1 - q / lim)), In(c, Min(d, ear)));
            });
        }
        return s.Done();
    }

    // ── places and things ──

    static Shade RecordShelf(Canvas c)
    {
        float h = c.Y / (int)c.R(1, 2, 4.99f); var board = Ink.Mix(c.Lo, c.Accent, 0.12f).At(0.165f); return (x, y) =>
        {
            int row = (int)(y / h); float v = y - row * h; if (v > h - 15) return board.Lift(0.045f * Exp(-(v - h + 15) / 2.5f) + 0.012f * Noise(x / 60, v / 2, row)); float t = x / 13.5f; int i = (int)Floor(t); float edge = i * 13.5f; int at = i; if (Hash(i, row, c.K) > 0.7f) { } else if (Hash(i - 1, row, c.K) > 0.7f) { at = i - 1; edge -= 13.5f; } float w = Hash(at, row, c.K) > 0.7f ? 27 : 13.5f; if (at == i && Hash(i - 1, row, c.K) > 0.7f && Hash(i, row, c.K) > 0.7f) { edge = i * 13.5f; }
            float u = x - edge, q = Hash(at, row, c.K + 1), top = 9 + 11 * Hash(at, row, c.K + 2); if (v < top) return c.Lo.At(0.13f).Lift(0.02f * v / top); var k = Ink.Mix(Pal(c, (int)(q * 60)), c.T(0), 0.2f).At(0.18f + 0.14f * Hash(at, row, c.K + 3)); float z = (v - top) / (h - 15 - top); float a = 0.1f + 0.25f * Hash(at, row, c.K + 4); var mark = k.L > 0.25f ? k.Lift(-0.09f) : k.Lift(0.11f);
            if (Abs(z - a) < 0.012f || Abs(z - 0.93f) < 0.008f) k = mark; if (z > a + 0.05f && z < a + 0.2f + 0.35f * Hash(at, row, c.K + 5) && Abs(u - w / 2) < 2.1f && Hash((int)(v / 3.4f), at, c.K + 6) > 0.24f) k = mark; return k.Lift(0.055f * (Sin(PI * Math.Clamp(u / w, 0, 1)) - 0.62f) - 0.03f * Exp(-(v - top) / 7));
        };
    }

    static Shade RadioDial(Canvas c)
    {
        float needle = c.X * c.R(1, 0.3f, 0.75f); int rows = 5; float h = c.Y / rows; var panel = Ink.Mix(c.Base, c.Accent, 0.3f); var ink = Ink.Mix(c.Hi, c.Accent, 0.35f).At(0.36f); return (x, y) =>
        {
            float glow = Exp(-Pow((x - c.X / 2) / (c.X * 0.42f), 2)) * (0.6f + 0.4f * Exp(-Pow((y - c.Y * 0.45f) / (c.Y * 0.4f), 2))); var k = Ink.Mix(c.Lo.At(0.14f), panel.At(0.265f), glow); int r = (int)(y / h); float v = y - r * h - h * 0.5f, step = 11 + 3.2f * r, t = (x + 40 * Hash(r, 1, c.K)) / step * (1 + 0.12f * Sin(x / c.X * 2 + r)); int i = (int)Round(t); float d = Abs(t - i) * step, len = i % 10 == 0 ? h * 0.24f : i % 5 == 0 ? h * 0.17f : h * 0.09f; float m = Step(i % 10 == 0 ? 1.7f : 1.1f, 0.4f, d) * (v < 4 && v > 4 - len ? 1 : 0); m = Max(m, Step(1.3f, 0.5f, Abs(v - 4)));
            int block = (int)Floor(t / 10 + 0.5f); float bx = (t - block * 10) * step, by = v - 21; if (Abs(bx) < 15 && Abs(by) < 6.5f) { int col = (int)Floor((bx + 15) / 10); float gx = Frac((bx + 15) / 10) * 10 - 4.5f; int digit = (int)(Hash(block, col, c.K + r) * 1023) | 9; float seg = 99; if ((digit & 1) != 0) seg = Min(seg, Abs(by + 5.5f) + Max(0, Abs(gx) - 3)); if ((digit & 2) != 0) seg = Min(seg, Abs(by) + Max(0, Abs(gx) - 3)); if ((digit & 8) != 0) seg = Min(seg, Abs(by - 5.5f) + Max(0, Abs(gx) - 3)); if ((digit & 16) != 0) seg = Min(seg, Abs(gx + 3) + Max(0, by)); if ((digit & 32) != 0) seg = Min(seg, Abs(gx - 3) + Max(0, by)); if ((digit & 64) != 0) seg = Min(seg, Abs(gx + 3) + Max(0, -by)); seg = Min(seg, Abs(gx - 3) + Max(0, -by)); m = Max(m, 0.8f * Step(1.3f, 0.4f, seg)); }
            k = Ink.Mix(k, r == 2 ? c.Accent.At(0.36f) : ink, m * (0.35f + 0.65f * glow)); float n = Abs(x - needle); k = k.Lift(-0.05f * Exp(-Abs(x - needle - 7) / 3)); return Ink.Mix(k, c.Accent.Rich(1.4f).At(0.355f), Step(2.4f, 1.4f, n)).Lift(0.03f * Exp(-n / 26) + (y < 3 ? 0.03f : 0));
        };
    }

    static Shade SpeakerCone(Canvas c)
    {
        float r = c.Y * c.R(1, 0.44f, 0.58f), cx = c.X * c.R(2, 0.3f, 0.78f), cy = c.Y * c.R(3, 0.42f, 0.58f); var box = Ink.Mix(c.Base, c.Lo, 0.3f); var cone = Ink.Mix(c.T(1), c.Lo, 0.35f); var metal = Ink.Mix(c.Hi, c.Accent, 0.35f); return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, d = Len(dx, dy) / r, lean = -(dx * 0.55f + dy * 0.83f) / (r * Max(d, 0.02f)), hair = 0.006f * Noise(x / 2, y / 2); if (d > 1.1f) { var k = box.At(0.2f).Lift(0.018f * Clouds(x / 150, y / 4, 3, c.K) + hair - 0.05f * Exp(-(d - 1.1f) * r / 16)); return k; }
            if (d > 0.99f) { float a = Atan2(dy, dx) * 8 / (2 * PI), q = Abs(a - Round(a)) * 2 * PI / 8 * d * r; var k = metal.At(0.25f).Lift(0.05f * lean + 0.03f * Exp(-Abs(d - 1.09f) * r / 2)); float hole = Len(q, (d - 1.045f) * r); return hole < r * 0.026f ? c.Lo.At(0.13f + 0.1f * hole / (r * 0.026f)) : k; } if (d > 0.8f) { float q = (d - 0.895f) / 0.095f; return c.Lo.At(0.185f).Lift(0.075f * (1 - q * q) - 0.045f - 0.06f * q * lean); }
            if (d > 0.27f) { float q = (d - 0.27f) / 0.53f, rib = 0.007f * Sin(d * r / 5.5f * PI) + 0.012f * (Abs(Frac(q * 3) - 0.5f) < 0.04f ? 1 : 0); return cone.At(0.16f + 0.085f * q).Lift(-0.055f * lean * (0.4f + q) + rib + hair + 0.02f * Noise(Atan2(dy, dx) * 26, d * 3, c.K)); } { float z = Sqrt(1 - d * d / (0.0729f)); return metal.At(0.245f).Lift(0.08f * lean * (1 - z) + 0.06f * Exp(-(Pow(dx / r + 0.09f, 2) + Pow(dy / r + 0.12f, 2)) * 150) - 0.05f * Exp(-(0.27f - d) * r / 3)); }
        };
    }

    static Shade MixingDesk(Canvas c)
    {
        float w = c.R(1, 66, 86), knob = w * 0.27f, sect = w * 0.92f; var face = Ink.Mix(c.Base, c.Lo, 0.35f).At(0.195f); var light = Ink.Mix(c.Hi, c.Accent, 0.2f).At(0.35f); return (x, y) =>
        {
            int i = (int)Floor(x / w); float u = x - (i + 0.5f) * w; var k = face.Lift(0.012f * ((i & 1) - 0.5f) + 0.005f * Noise(x / 2, y / 40) - 0.05f * Exp(-(w / 2 - Abs(u)) / 1.3f)); int rows = (int)(c.Y * 0.58f / sect), j = (int)Floor(y / sect); if (j < rows)
            {
                float v = y - (j + 0.5f) * sect, d = Len(u, v), a = -PI / 2 + (Hash(i, j, c.K) - 0.5f) * 4.4f, t = Atan2(v, u); var cap = Pal(c, j).Rich(1.1f); for (int q = -5; q <= 5; q++) { float b = -PI / 2 + q * 0.44f; if (Seg(u, v, Cos(b) * knob * 1.28f, Sin(b) * knob * 1.28f, Cos(b) * knob * 1.44f, Sin(b) * knob * 1.44f) < 0.8f) return light.Lift(-0.08f); } if (d < knob + 9) k = k.Lift(-0.045f * Exp(-Max(0, Len(u - 3, v - 5) - knob) / 4)); if (d < knob + 1) { var n = d > knob * 0.72f ? c.Lo.At(0.165f).Lift(0.05f * (-u - v) / knob * 0.6f + 0.012f * Sin(t * 26)) : cap.At(0.25f).Lift(0.045f * (-u - v) / knob); if (Seg(u, v, Cos(a) * knob * 0.3f, Sin(a) * knob * 0.3f, Cos(a) * knob * 0.92f, Sin(a) * knob * 0.92f) < 1.5f) n = light; k = Ink.Mix(k, n, In(c, d - knob)); } return k;
            }
            float top = rows * sect + 34, bottom = c.Y - 24, at = bottom - (bottom - top) * (0.12f + 0.76f * c.Light((i + 0.5f) * w, c.Y * 0.5f) * (0.5f + 0.5f * Hash(i, 9, c.K)) + 0.1f * Hash(i, 8, c.K)); if (y < top - 14) { float led = Len(u + w * 0.2f, y - top + 24) - 3.2f, led2 = Len(u - w * 0.2f, y - top + 24) - 3.2f; bool on = Hash(i, 7, c.K) > 0.45f; k = Ink.Mix(k, on ? c.Accent.Rich(1.3f).At(0.355f) : c.Lo, In(c, led)); return Ink.Mix(k, c.T(2).At(on ? 0.2f : 0.33f), In(c, led2)); }
            if (y > top && y < bottom) { if (Abs(u) < 2) k = c.Lo.At(0.128f); float s = Frac((y - top) / ((bottom - top) / 10)) * (bottom - top) / 10; if (Abs(u) > w * 0.2f && Abs(u) < w * 0.31f && s < 1.2f) k = light.Lift(-0.09f); } float bx = Box(u, y - at, w * 0.2f, 15, 3); k = k.Lift(-0.05f * Exp(-Max(0, Box(u - 2, y - at - 6, w * 0.2f, 15, 3)) / 5)); if (bx < 1) { var cap = Abs(y - at) < 1.4f ? light : Ink.Mix(c.Hi, Pal(c, 4 - Hash(i, 6, c.K) * 0.0f > 0 ? i : 0), 0.35f).At(0.285f).Lift(-0.045f * (y - at) / 15 * ((y > at) ? 1 : -0.8f)); k = Ink.Mix(k, cap, In(c, bx)); } return k;
        };
    }

    static Shade NeedleMeters(Canvas c)
    {
        int n = c.X > 1100 ? 3 : 2; float w = c.X / n, h = c.Y / 2; var wood = c.Lo.At(0.165f); var face = Ink.Mix(c.Hi, c.Accent, 0.4f).At(0.315f); var ink = c.Lo.At(0.135f); return (x, y) =>
        {
            int i = (int)Math.Clamp(x / w, 0, n - 1), j = y < h ? 0 : 1; float u = x - (i + 0.5f) * w, v = y - (j + 0.5f) * h, bw = w * 0.42f, bh = h * 0.38f, d = Box(u, v, bw, bh, 12); if (d > 0) return Ink.Mix(wood, c.Base, 0.3f).Lift(0.016f * Clouds(x / 260, y / 9, 4, c.K) + (d < 11 ? 0.055f * -Sign(v * bw - 0 * u) * 0.5f + 0.012f : -0.03f * Exp(-(d - 11) / 8)));
            float py = bh * 1.12f, r = bh * 1.62f, q = Len(u, v - py), a = Atan2(u, py - v), lit = Exp(-(u * u / (bw * bw) + Pow((v + bh * 0.2f) / bh, 2)) * 0.75f); var k = face.At(0.21f + 0.125f * lit); float t = a / 0.62f; if (Abs(t) < 1) { bool red = t > 0.42f; var mark = red ? c.Accent.Rich(1.5f).At(0.235f) : ink; k = Ink.Mix(k, mark, Step((red ? 4.5f : 1.6f) + 0.8f, red ? 3.7f : 0.8f, Abs(q - r))); float g = (t + 1) * 10, f = Abs(g - Round(g)) * 0.062f * q; bool big = (int)Round(g) % 2 == 0; if (q > r && q < r + (big ? 17 : 9)) k = Ink.Mix(k, mark, Step(big ? 1.9f : 1.2f, 0.5f, f)); }
            float at = 0.62f * (-0.85f + 1.5f * Hash(i, j, c.K)), nd = Abs(u * Cos(at) - (py - v) * Sin(at)); k = k.Lift(-0.035f * Exp(-Abs(nd - 7) / 3) * (q < r ? 1 : 0)); if (q < r + 12) k = Ink.Mix(k, ink, Step(2, 1, nd)); if (Len(u, v - bh) < bh * 0.26f) k = ink.Lift(0.035f); return k.Lift(-0.055f * Exp(d / 7) + 0.022f * Step(1.5f, 0, Abs(u + v * 0.7f + bw * 0.3f) - bw * 0.16f));
        };
    }

    static Shade Arcade(Canvas c)
    {
        float z = c.R(1, 4.4f, 6.4f), cell = z * 13; var night = c.Lo.At(0.13f); return (x, y) =>
        {
            float drift = 0; int j = (int)Floor(y / (z * 12)); drift = (j & 1) * z * 4; int i = (int)Floor((x + drift) / cell); int px = (int)Floor(Frac((x + drift) / cell) * 13), py = (int)Floor(Frac(y / (z * 12)) * 12); float star = Hash((int)(x / z), (int)(y / z), c.K + 9); var k = star > 0.9965f ? night.Lift(0.13f) : night.Lift(0.012f * y / c.Y); float grid = Frac(y / 3) < 0.4f ? -0.01f : 0;
            if (px < 11 && py < 8 && Hash(i, j, c.K) < 0.72f) { int m = Math.Abs(px - 5), kind = (int)(Hash(j, 1, c.K) * 5) * 7 + (int)(Hash(i, j, c.K + 2) * 2); float f = Hash(m * 9 + py, kind, c.K + 3); bool on = py is > 0 and < 6 ? (m < 5 ? f < 0.68f - 0.05f * m : f < 0.3f) : f < 0.42f - 0.02f * m; if (py == 3 && m == 2) on = false; if (py is 2 or 4 && m < 3) on = true; if (py == 3 && m < 2) on = true; if (on) { float ex = Frac(Frac((x + drift) / cell) * 13), ey = Frac(Frac(y / (z * 12)) * 12); k = Pal(c, j + (kind % 3)).Rich(1.35f).At(0.27f + 0.055f * (1 - py / 8f)).Lift(ex < 0.12f || ey < 0.12f ? -0.03f : 0); } }
            else if (py is 9 or 10 && px == 5 && Hash(i, j, c.K + 4) < 0.2f) k = c.Accent.At(0.36f); return k.Lift(grid);
        };
    }

    static Shade NightDrive(Canvas c)
    {
        float hy = c.Y * c.R(1, 0.42f, 0.54f), vx = c.X * c.R(2, 0.4f, 0.66f), bend = c.R(3, -1, 1); var sky = c.Lo.At(0.14f); var glow = Ink.Mix(c.Accent, c.T(1), 0.5f).At(0.285f); var white = Ink.Mix(c.Hi, c.Accent, 0.2f).At(0.365f); return (x, y) =>
        {
            if (y < hy) { float hill = hy - 26 - 46 * Abs(Clouds(x / 260, 1, 4, c.K)); if (y > hill) return sky.At(0.128f); return Ink.Mix(sky, glow, 0.85f * Exp(-(hy - y) / 130)).Lift(StarDust(c, x, y, 0.12f)); }
            float z = 1 / (y - hy + 2.5f), far = z * 60, mid = vx + bend * far * far * 26 + (c.X * 0.5f - vx) * 0 , u = (x - mid) * z, w = z * 1.2f; var k = Abs(u) < 2.5f ? c.Lo.At(0.165f).Lift(0.012f * Noise(x / 2, y / 2) + 0.05f * Exp(-u * u * 1.1f) * Exp(-far * 1.4f)) : Ink.Mix(sky, c.T(1), 0.35f).At(0.142f).Lift(0.02f * Noise(u * 3, 90 * z, c.K)); float seg = Frac(z * 420), dash = Step(0.05f + w, 0.05f - w * 0.5f, Abs(u)) * (seg < 0.52f ? 1 : 0) * Step(1.2f, 0.4f, far), edge = Step(0.045f + w, 0.045f - w * 0.5f, Abs(Abs(u) - 2.3f)); k = Ink.Mix(k, white, 0.92f * Max(dash, edge * 0.75f));
            foreach (var (at, back) in new[] { (-1.15f, 0), (1.15f, 1) }) for (int q = 0; q < 2; q++) { float o = at + (q - 0.5f) * 0.42f, d = Abs(u - o); if (back == 1 ? far < 0.05f : far < 0.05f) { } var beam = back == 1 ? c.Accent.Rich(1.5f).At(0.33f) : white; float trail = Exp(-d / (0.05f + w * 0.4f)) * Step(0.0f, 0.9f, far) + 0.35f * Exp(-d * 5) * Step(0, 1.2f, far); k = Ink.Mix(k, beam, Math.Clamp(trail * 0.8f, 0, 0.9f)); } float post = Frac(z * 160), side = Abs(Abs(u) - 2.95f); if (side < 0.05f + w && post < 0.09f) k = Ink.Mix(k, c.Accent.At(0.35f), 0.9f); return Ink.Mix(k, glow, 0.6f * Exp(-(y - hy) / 14));
        };
    }

    static Shade Curtain(Canvas c)
    {
        float hy = c.Y * c.R(1, 0.6f, 0.7f), p = c.R(2, 0, 9), s = c.R(3, 0.62f, 0.95f); var drape = Ink.Mix(c.Accent, c.T(1), 0.35f).Rich(1.2f); Ink a = Ink.Mix(c.Hi, c.T(1), 0.2f).At(0.33f), b = c.Lo.At(0.14f); return (x, y) =>
        {
            if (y < hy) { float u = x / 46 + 0.8f * Noise(x / 210, y / 900, c.K) + p, f = 0.5f + 0.5f * Sin(u * 2 * PI + 1.1f * Sin(u * 2.3f)), fine = Sin(u * 13.7f); float spot = Exp(-Pow((x - c.X * 0.55f) / (c.X * 0.3f), 2) - Pow((y - hy * 0.72f) / (hy * 0.6f), 2)); return drape.At(0.15f + 0.115f * f * f).Lift(0.055f * spot * f + 0.008f * fine - 0.04f * Exp(-(hy - y) / 14)); }
            float z = 1 / (y - hy + 34), gx = (x - c.X / 2) * z * s * 3.4f, gz = z * 640 * s, q = Floor(gx + gz) + Floor(gx - gz), w = z * 1.3f; bool on = ((int)q & 1) == 0; float e = Min(Abs(gx + gz - Round(gx + gz)), Abs(gx - gz - Round(gx - gz))); var t = on ? a : b; var k = Ink.Mix(Ink.Mix(a, b, 0.5f), t, Step(0, w * 1.6f, e)); float refl = 0.5f + 0.5f * Sin((x / 46 + p) * 2 * PI + 1.1f * Sin((x / 46 + p) * 2.3f)); return Ink.Mix(k, drape.At(0.2f + 0.06f * refl), 0.42f * Exp(-(y - hy) / 85)).Lift(-0.05f * Step(0.2f, 0.6f, Abs(x / c.X - 0.55f)) - 0.05f * Exp(-(y - hy) / 5));
        };
    }

    static Shade Lanterns(Canvas c)
    {
        var s = new Sheet(c, (x, y) => Ink.Mix(c.Lo.At(0.135f), c.Soft(x, y).At(0.2f), y / c.Y).Lift(StarDust(c, x, y, 0.09f))); foreach (var (x, y, n) in Sheet.Scatter(c, 158, 1).OrderBy(q => Hash(q.n, 5, c.K)))
        {
            float h = Hash(n, 5, c.K), r = 12 + 46 * h * h; if (Hash(n, 6, c.K) > 0.8f) continue; var ink = Pal(c, (int)(Hash(n, 7, c.K) * 30) + 4).Rich(1.3f); bool tall = Hash(n, 8, c.K) > 0.6f; float ry = tall ? r * 1.35f : r * 0.88f, dim = 0.5f + 0.5f * h;
            s.Stamp(x, y, r * 4.4f, (dx, dy, k) => { float d = Len(dx, dy * r / ry); k = Ink.Mix(k, ink.At(0.29f), 0.5f * dim * Exp(-Max(0, d - r) / (r * 0.75f))); if (h > 0.35f && Abs(dx) < 0.8f && dy < -ry) k = k.Lift(0.03f); if (d < r + 1) { float q = dx / Max(1, Sqrt(Max(1, r * r - dy * dy * r * r / (ry * ry)))), rib = Abs(Frac(dy / (ry * 0.19f)) - 0.5f), z = 1 - d / r; k = Ink.Mix(k, Ink.Mix(ink, c.Hi, 0.35f * z).At(0.255f + 0.12f * Sqrt(Max(0, z)) * dim).Lift(-0.03f * Step(0.36f, 0.5f, rib) - 0.02f * q * q), In(c, d - r)); } float cap = Box(dx, Abs(dy) - ry, r * 0.36f, r * 0.09f, 1); k = Ink.Mix(k, c.Lo.At(0.14f), In(c, cap)); if (dy > ry && dy < ry + r * 0.95f) k = Ink.Mix(k, ink.At(0.25f), dim * In(c, Abs(dx) - r * 0.1f * (0.5f + (dy - ry) / r) + (Frac(dx / 2.4f) < 0.3f ? 1 : 0))); return k; });
        }
        return s.Done();
    }

    static Shade Balloons(Canvas c)
    {
        var sky = Ink.Mix(c.Base, c.T(1), 0.4f).At(0.2f); var s = new Sheet(c, (x, y) => { float n = Clouds(x / 290, y / 95, 5, c.K); return Ink.Mix(Ink.Mix(sky, Ink.Mix(c.Accent, c.Hi, 0.5f).At(0.29f), Pow(y / c.Y, 2)), c.Hi.At(0.31f), 0.5f * Step(0.12f, 0.5f, n)); }); foreach (var (x, y, n) in Sheet.Scatter(c, 232, 1).OrderBy(q => Hash(q.n, 5, c.K)))
        {
            float h = Hash(n, 5, c.K), r = 15 + 72 * h * h, far = 0.55f * (1 - h); if (Hash(n, 6, c.K) > 0.78f) continue; Ink a = Pal(c, n + 4).Rich(1.25f).At(0.315f), b = Ink.Mix(c.Hi, Pal(c, n + 1), 0.6f).At(0.235f); int style = (int)(Hash(n, 7, c.K) * 4);
            s.Stamp(x, y, r * 2.15f, (dx, dy, k) =>
            {
                float t = (dy + r) / (r * 2.35f), half; if (t is > 0 and < 1) { half = dy < r * 0.15f ? Sqrt(Max(0, r * r - Pow(dy - 0, 2))) : r * 0.989f * Pow(Max(0, 1 - Pow((dy - r * 0.15f) / (r * 1.24f), 1.7f)), 0.8f) + r * 0.1f; float d = Abs(dx) - half; if (d < 1) { float q = Asin(Math.Clamp(dx / Max(1, half), -1, 1)) / PI * 7 + 0.5f; int g = (int)Floor(q); var w = style switch { 0 => (g & 1) == 0 ? a : b, 1 => Abs(dy + r * 0.1f) < r * 0.24f ? b : a, 2 => Frac((dy / r + Abs(Frac(q) - 0.5f) * 0.5f) * 2.2f) < 0.5f ? a : b, _ => dy < -r * 0.25f || ((g & 1) == 0 && dy < r * 0.7f) ? a : b }; w = w.Lift(-0.045f * dx / Max(1, half) - 0.03f * t + 0.012f * Sin(PI * Frac(q)) - 0.03f * Step(0.7f, 1, Abs(dx) / Max(1, half))); return Ink.Mix(k, Ink.Mix(w, sky.At(0.25f), far), In(c, d)); } }
                float by = dy - r * 1.72f, bx = Box(dx, by, r * 0.16f, r * 0.13f, 2); if (dy > r * 1.3f && by < 0 && Abs(Abs(dx) - r * 0.13f) < 0.7f) return Ink.Mix(k, c.Lo, 0.8f * (1 - far)); return Ink.Mix(k, Ink.Mix(c.Lo.At(0.155f), sky, far), In(c, bx));
            });
        }
        return s.Done();
    }

    static Shade Umbrellas(Canvas c)
    {
        var s = new Sheet(c, (x, y) => Ink.Mix(c.Lo.At(0.14f), c.Soft(x, y).At(0.2f), 0.7f).Lift(0.02f * Noise(x / 60, y / 14, c.K) + (Hash((int)(x / 3), (int)(y / 26), c.K) > 0.982f ? 0.035f : 0))); foreach (var (x, y, n) in Sheet.Scatter(c, 128, 1))
        {
            float r = 46 + 42 * Hash(n, 5, c.K), a = Hash(n, 6, c.K) * 6.3f; int style = (int)(Hash(n, 7, c.K) * 4); Ink p = Pal(c, (int)(Hash(n, 8, c.K) * 30)).Rich(1.2f).At(0.285f), q = style == 0 ? Ink.Mix(c.Hi, p, 0.25f).At(0.335f) : p.Lift(-0.035f);
            s.Stamp(x, y, r + 14, (dx, dy, k) => { float t = Atan2(dy, dx) + a, g = t * 8 / (2 * PI); int i = (int)Floor(g); float f = Frac(g) - 0.5f, d = Len(dx, dy), lim = r * (0.86f + 0.14f * Pow(Abs(f) * 2, 2)), e = d - lim; if (e > 1) return k.Lift(-0.05f * Exp(-Max(0, Len(dx - 5, dy - 8) - r * 0.92f) / 6)); var w = (i & 1) == 0 ? p : q; if (style == 2 && Abs(d / lim - 0.78f) < 0.08f) w = c.Accent.At(0.33f); if (style == 3 && Len(Frac(dx / 15) - 0.5f, Frac(dy / 15) - 0.5f) < 0.2f) w = c.Hi.At(0.35f); float b = (i + 0.5f) * PI / 4 - a; w = w.Lift(0.045f * -(Cos(b) * 0.6f + Sin(b) * 0.8f) + 0.02f * (0.5f - Abs(f)) + 0.03f * Exp(-(0.5f - Abs(f)) * d * 0.7f) - 0.02f * d / r); if (d < 3.6f) w = c.Lo.At(0.15f); return Ink.Mix(k, w, In(c, e)); });
        }
        return s.Done();
    }

    static float Pip(int kind, float x, float y, float r)
    {
        x = Abs(x); switch (kind & 3)
        {
            case 0: return Min(Len(x - r * 0.45f, y + r * 0.3f) - r * 0.52f, Max(0.76f * x + 0.65f * (y - r * 0.95f), -y - r * 0.12f)); case 1: return (x / 0.74f + Abs(y) - r) * 0.62f;
            case 2: return Min(Min(Len(x, y + r * 0.45f), Len(x - r * 0.46f, y - r * 0.2f)) - r * 0.44f, Max(x - r * 0.08f - Max(0, y - r * 0.2f) * 0.35f, Abs(y - r * 0.45f) - r * 0.5f)); default: return Min(Min(Len(x - r * 0.42f, y - r * 0.2f) - r * 0.47f, Max(0.76f * x - 0.65f * (y + r * 0.95f), y - r * 0.05f)), Max(x - r * 0.07f - Max(0, y - r * 0.2f) * 0.35f, Abs(y - r * 0.5f) - r * 0.45f));
        }
    }

    static Shade Cards(Canvas c)
    {
        var felt = Ink.Mix(c.T(1), c.Base, 0.4f).At(0.175f); var s = new Sheet(c, (x, y) => felt.Lift(0.01f * Noise(x / 1.8f, y / 1.8f) + 0.025f * Noise(x / 300, y / 300, c.K))); Ink paper = Ink.Mix(c.Hi, c.T(1), 0.1f).At(0.345f), red = c.Accent.Rich(1.4f).At(0.235f), black = c.Lo.At(0.14f); foreach (var (x, y, n) in Sheet.Scatter(c, 134, 1))
        {
            if (Hash(n, 5, c.K) > 0.8f) continue; float a = (Hash(n, 6, c.K) - 0.5f) * 2.6f; const float w = 50, h = 71; int suit = (int)(Hash(n, 7, c.K) * 4), many = 1 + (int)(Hash(n, 8, c.K) * 5); bool back = Hash(n, 9, c.K) > 0.68f; var ink = suit < 2 ? red : black;
            s.Stamp(x, y, 90, (dx, dy, k) =>
            {
                var (u, v) = Turn(dx, dy, a); float d = Box(u, v, w, h, 8); if (d > 1) return k.Lift(-0.055f * Exp(-Max(0, d) / 7)); Ink f = paper.Lift(-0.014f * (u + v) / h); if (back) { if (Box(u, v, w - 7, h - 7, 4) < 0) { float p = Frac((u + v) / 13) - 0.5f, q = Frac((u - v) / 13) - 0.5f; f = Abs(p) < 0.1f || Abs(q) < 0.1f ? paper : Ink.Mix(c.T(2), c.Accent, 0.4f).At(0.215f); } } else { float e = Min(Pip(suit, u + w - 12, v + h - 24, 6), Pip(suit, -(u - w + 12), -(v - h + 24), 6)); if (many == 1) e = Min(e, Pip(suit, u, v, 25)); else for (int i = 0; i < many; i++) { float py = (i - (many - 1) / 2f) * 104 / many; e = Min(e, many > 3 ? Min(Pip(suit, u - 17, v - py, 9), Pip(suit, u + 17, v - py, 9)) : Pip(suit, u, v - py, 13)); } f = Ink.Mix(f, ink, In(c, e)); }
                return Ink.Mix(k, f.Lift(-0.03f * Exp(d / 1.2f)), In(c, d));
            });
        }
        return s.Done();
    }

    static Shade Clockwork(Canvas c)
    {
        var s = new Sheet(c, (x, y) => c.Lo.At(0.15f).Lift(0.02f * Noise(x / 200, y / 200, c.K) + 0.012f * Noise(x / 60, y * 0.8f, 3))); int seed = 0; float R(float a, float b) => a + (b - a) * Hash(++seed, 5, c.K); for (int layer = 0; layer < 3; layer++)
        {
            float x = c.X * R(0, 1), y = c.Y * R(0, 1), turn = R(0, 6), m = 5.6f + layer * 1.2f; int teeth = (int)R(14, 34); for (int g = 0; g < 15; g++)
            {
                float r = teeth * m / 2, gx = x, gy = y, ang = turn; int T = teeth, arms = 3 + (int)R(0, 4); var brass = Ink.Mix(Pal(c, g + layer), c.Accent, 0.45f).At(0.2f + 0.045f * layer); float hub = Max(6, r * 0.2f), rim = r - m * 2.6f; bool solid = r < 42; float phase = ang;
                s.Stamp(gx, gy, r + m + 9, (dx, dy, k) =>
                {
                    float d = Len(dx, dy), t = Atan2(dy, dx) - phase, f = Abs(Frac(t * T / (2 * PI)) - 0.5f) * 2, edge = r + m * 0.85f * (1 - 2 * Step(0.3f, 0.7f, f)); float e = d - edge; if (e > 1) return k.Lift(-0.045f * Exp(-Max(0, Len(dx - 4, dy - 6) - r) / 5)); if (d < hub * 0.36f) return c.Lo.At(0.135f); float hole = solid ? -9 : Min(rim - d, d - hub * 1.5f); if (hole > 0) { float q = t * arms / (2 * PI), w = Abs(q - Round(q)) * 2 * PI / arms * d; if (w > r * 0.09f + 2) return k.Lift(-0.02f); }
                    float lean = -(dx + dy) / (d + 1) * 0.7f, bev = Exp(e / 1.8f) + (hole > -3 && !solid ? Exp(-Abs(hole) / 1.8f) * -0.7f : 0) + (Abs(d - hub) < 2 ? 0.8f : 0); return Ink.Mix(k, brass.Lift(0.045f * lean * bev + 0.02f * lean + 0.012f * Noise(d * 0.7f, 3, T) + 0.014f * Cos(t * 2 + 1)), In(c, e));
                });
                int next = (int)R(9, 40); float b = R(0, 6.28f), dist = (teeth + next) * m / 2; for (int tries = 0; tries < 5 && (x + Cos(b) * dist < 0 || x + Cos(b) * dist > c.X || y + Sin(b) * dist < 0 || y + Sin(b) * dist > c.Y); tries++) b += 1.3f; x += Cos(b) * dist; y += Sin(b) * dist; turn = b + PI + PI / next - (turn - b) * -teeth / (float)next; teeth = next;
            }
        }
        return s.Done();
    }

    static Shade FilmStrip(Canvas c)
    {
        var s = new Sheet(c, (x, y) => c.Soft(x, y).Lift(-0.05f)); int n = 4; for (int i = 0; i < n; i++)
        {
            float a = c.R(i * 4 + 1, -0.42f, 0.42f), y0 = c.Y * (i + 0.5f) / n + c.R(i * 4 + 2, -30, 30), w = c.R(i * 4 + 3, 62, 92), off = c.R(i * 4 + 4, 0, 200), frame = w * 1.9f; int id = i; s.Stamp(c.X / 2, y0, c.X * 0.62f, (dx, dy, k) =>
            {
                var (u, v) = Turn(dx, dy, a); v += 16 * Sin(u / 260 + id * 2); float d = Abs(v) - w; if (d > 1) return k.Lift(d < 40 ? -0.045f * Exp(-Max(0, Abs(v - 8) - w) / 10) : 0); float e = w - Abs(v); var f = c.Lo.At(0.14f).Lift(0.018f * Exp(-e / 2)); if (e < 17) { float h = Box((Frac(u / 17) - 0.5f) * 17, e - 9, 4.4f, 5, 1.6f); return Ink.Mix(k, Ink.Mix(f, k.Lift(0.01f), In(c, h)), In(c, d)); }
                float t = (u + off) / frame; int q = (int)Floor(t); float fu = Frac(t), fv = (v + w - 20) / (2 * w - 40), b = Box((fu - 0.5f) * frame, v, frame / 2 - 4, w - 20, 3); if (b < 1) { float z = 0.3f + 0.5f * Hash(q, id, c.K), ox = Hash(q, id, c.K + 1) * (1 - z), oy = Hash(q, id, c.K + 2) * (1 - z), px = (ox + fu * z) * c.X, py = (oy + fv * z) * c.Y; var pic = c.Sharp(px, py).Rich(1.25f); pic = pic.At(0.17f + 0.17f * c.Light(px, py)); f = Ink.Mix(f, pic, In(c, b)); } return Ink.Mix(k, f, In(c, d));
            });
        }
        return s.Done();
    }

    static Shade FogBridge(Canvas c)
    {
        float deck = c.Y * c.R(1, 0.58f, 0.68f), span = c.X * c.R(2, 0.5f, 0.68f), first = c.X * c.R(3, 0.08f, 0.3f), tall = c.Y * c.R(4, 0.4f, 0.5f); var fog = Ink.Mix(c.Hi, c.T(1), 0.4f).At(0.305f); var steel = Ink.Mix(c.Accent, c.Lo, 0.55f).At(0.155f); return (x, y) =>
        {
            var k = Ink.Mix(c.Base.At(0.215f), fog, Step(0, deck, y)); float hill = Hills(c, x, 2, 0.56f, 60); k = Ink.Mix(k, fog.Lift(-0.045f), 0.7f * Step(-2, 2, y - hill)); if (y > deck + 46) { float z = y - deck - 46; k = Ink.Mix(fog.Lift(-0.03f), c.Base.At(0.18f), Step(0, c.Y - deck, z)).Lift(0.03f * Noise(x / (20 + z * 0.4f), 300 / (z + 9), c.K)); }
            float t = (x - first) / span; int i = (int)Floor(t); float f = t - i, d = 99, top = deck - tall; float sag = top + (deck - 14 - top) * (1 - Pow(2 * f - 1, 2)); d = Min(d, Abs(y - sag) * 0.85f - 2); float hx = Abs(Frac(x / 21) - 0.5f) * 21; if (y > sag && y < deck) d = Min(d, hx - 0.45f); d = Min(d, Max(Abs(y - deck) - 4.5f, -99)); if (y > deck + 4 && y < deck + 17) d = Min(d, Min(Abs(y - deck - 16) - 1, Abs(Frac(x / 24) * 12 - Abs((y - deck - 4.5f))) * 0.7f - 0.7f)); float near = (x - first) - Round(t) * span; if (y > top - 8 && y < deck + 66) { float a = Abs(near), leg = 17 + (y - top) * 0.012f; d = Min(d, Abs(a - leg) - 5); if (a < leg) { float cross = Frac((y - top) / 62) * 62; d = Min(d, Abs(cross - 6) - 4.5f); } }
            float veil = Math.Clamp(0.12f + 0.75f * Step(0.0f, 0.5f, Clouds(x / 330, y / 110, 4, c.K + 3) + 0.4f * (y - deck) / (c.Y - deck) - 0.1f) + 0.35f * Abs(x - first - span * 0.5f) / c.X, 0, 0.9f); k = Ink.Mix(k, Ink.Mix(steel, fog, veil), In(c, d)); if (y > deck + 46) { float ry = 2 * (deck + 46) - y, a = Abs(near) - 17; if (Abs(a) < 7) k = Ink.Mix(k, steel, 0.35f * Exp(-(y - deck - 46) / 70)); } return k;
        };
    }

    static Shade Lighthouse(Canvas c)
    {
        bool flip = c.R(1) < 0.5f; float lx = c.X * c.R(2, 0.68f, 0.84f), top = c.Y * c.R(3, 0.26f, 0.36f), foot = c.Y * 0.74f, a0 = c.R(4, -0.16f, 0.1f); var night = c.Lo.At(0.14f); var beam = Ink.Mix(c.Accent, c.Hi, 0.45f).At(0.35f); Ink wall = Ink.Mix(c.Hi, c.T(1), 0.2f).At(0.335f), stripe = c.Accent.Rich(1.2f).At(0.24f); return (x, y) =>
        {
            if (flip) x = c.X - x; float dx = x - lx, dy = y - top; var k = Ink.Mix(night, c.T(1).At(0.235f), Step(0, c.Y * 0.8f, y)).Lift(StarDust(c, x, y, 0.13f)); float q = Len(dx, dy), sea = c.Y * 0.8f; float cloud = 0.7f + 0.6f * Clouds(x / 230, y / 100, 4, c.K); foreach (float a in new[] { PI + a0, a0 + 0.06f }) { float along = dx * Cos(a) + dy * Sin(a), off = Abs(dy * Cos(a) - dx * Sin(a)); if (along > 0) k = Ink.Mix(k, beam, Math.Clamp(cloud * 0.85f * Step(1.15f, 0.55f, off / (7 + along * 0.105f)) * Exp(-along / (c.X * 0.5f)), 0, 0.85f)); }
            if (y > sea) { float z = y - sea, n = Noise(x / (13 + z * 0.4f), 330 / (z + 7), c.K); k = Ink.Mix(c.T(1).At(0.225f), night, Step(0, c.Y - sea, z)).Lift(0.04f * n); k = Ink.Mix(k, beam, 0.6f * Step(0.15f, 0.5f, n) * Exp(-Pow((x - lx + 90) / 210, 2))); } float cliff = c.Y * 0.74f + Pow(Max(0, lx - 105 - x), 1.35f) * 0.55f + 13 * Clouds(x / 40, y / 60, 4, c.K); if (y > cliff) k = night.At(0.13f).Lift(0.03f * Max(0, Clouds(x / 26, y / 19, 4, c.K + 4)));
            float w = 15 + (y - top) * 0.045f; if (y > top + 15 && y < foot + 12 && Abs(dx) < w + 1) { float b = (y - top - 15) / (foot - top - 15) * 5; k = Ink.Mix(k, (((int)b & 1) == 0 ? wall : stripe).Lift(-0.075f * dx / w - 0.02f), In(c, Abs(dx) - w)); } k = Ink.Mix(k, night, In(c, Box(dx, dy - 13, 22, 3))); if (Box(dx, dy, 11, 11) < 0) k = Ink.Mix(beam.At(0.38f), night, Abs(Frac(dx / 7.4f) - 0.5f) > 0.43f ? 0.8f : 0); if (dy < -10 && dy > -26 && Abs(dx) < (dy + 26) * 0.95f) k = night.At(0.15f); return Ink.Mix(k, beam, 0.7f * Exp(-q / 22) * (Box(dx, dy, 11, 11) < 0 ? 0 : 1));
        };
    }

    static Shade Ferris(Canvas c)
    {
        var p = new Plate(c); var lamp = new Plate(c); float r = c.Y * c.R(1, 0.4f, 0.45f), cx = c.X * c.R(2, 0.32f, 0.72f), cy = c.Y * 0.47f, turn = c.R(3, 0, 1); const int n = 18; p.Ring(cx, cy, r, 1.7f); p.Ring(cx, cy, r * 0.9f, 1); p.Ring(cx, cy, r * 0.45f, 0.9f); for (int i = 0; i < n; i++) { float a = (i + turn) * 2 * PI / n, b = (i + 0.5f + turn) * 2 * PI / n; p.Line(cx, cy, cx + Cos(a) * r, cy + Sin(a) * r, 0.9f, 0.9f); p.Line(cx + Cos(a) * r * 0.9f, cy + Sin(a) * r * 0.9f, cx + Cos(b) * r, cy + Sin(b) * r, 0.6f, 0.7f); p.Line(cx + Cos(b) * r, cy + Sin(b) * r, cx + Cos(a + 2 * PI / n) * r * 0.9f, cy + Sin(a + 2 * PI / n) * r * 0.9f, 0.6f, 0.7f); for (int q = 1; q <= 9; q++) { float t = q / 9f * r; lamp.Line(cx + Cos(a) * t, cy + Sin(a) * t, cx + Cos(a) * t, cy + Sin(a) * t, 1.7f, q % 3 == 0 ? 1 : 0.8f, 4, i); } }
        for (int i = 0; i < 90; i++) { float a = i * 2 * PI / 90; lamp.Line(cx + Cos(a) * r, cy + Sin(a) * r, cx + Cos(a) * r, cy + Sin(a) * r, 2, 1, 4.6f, i / 5); } p.Line(cx, cy, cx - r * 0.5f, c.Y, 4); p.Line(cx, cy, cx + r * 0.5f, c.Y, 4); var night = c.Lo.At(0.14f); return (x, y) =>
        {
            var k = Ink.Mix(night, Ink.Mix(c.T(1), c.Accent, 0.3f).At(0.27f), Pow(y / c.Y, 1.6f)).Lift(StarDust(c, x, y, 0.08f) * (1 - y / c.Y)); int cell = (int)Floor(x / 72); float tent = c.Y * 0.95f - 46 * Hash(cell, 1, c.K) - 20 * (0.5f - Abs(Frac(x / 72) - 0.5f)) * 2; if (y > tent) k = Frac(x / 14.4f) < 0.5f ? night.Lift(-0.005f) : night.Lift(0.022f); k = Ink.Mix(k, Ink.Mix(c.Hi, c.T(1), 0.4f).At(0.255f), p[x, y] * 0.9f); for (int i = 0; i < n; i++) { float a = (i + turn) * 2 * PI / n, gx = x - cx - Cos(a) * r, gy = y - cy - Sin(a) * r - 13; if (Abs(gx) > 14 || Abs(gy) > 16) continue; float d = Min(Max(Len(gx, gy) - 11, -gy), Max(Len(gx, gy + 2) - 11, gy + 5)); k = Ink.Mix(k, Pal(c, i + 4).Rich(1.2f).At(0.31f), In(c, d)); }
            return Ink.Mix(k, Ink.Mix(Pal(c, lamp.Who(x, y)), c.Accent, 0.35f).Rich(1.2f).At(0.38f), Min(1, lamp[x, y]));
        };
    }

    static Shade Blinds(Canvas c)
    {
        float skew = c.R(1, 0.18f, 0.42f) * (c.R(2) < 0.5f ? -1 : 1), s = c.R(3, 25, 38), x0 = c.X * c.R(4, 0.08f, 0.28f), w = c.X * c.R(5, 0.5f, 0.66f), y0 = c.Y * 0.08f, h = c.Y * 0.8f; var wall = Ink.Mix(c.Base, c.Lo, 0.3f); var sun = Ink.Mix(c.Accent, c.Hi, 0.4f).At(0.35f); return (x, y) =>
        {
            float u = x - x0 - skew * (y - y0) * 0.6f, v = y - y0 - skew * u * 0.55f, blur = 1.6f + 3.4f * (u / w + v / h) * 0.6f; float pane = 1; foreach (float b in new[] { 0.5f }) pane = Min(pane, Step(4, 4 + blur, Abs(u - w * b))); float win = Step(0, blur * 2, Min(Min(u, w - u), Min(v, h - v))) * pane, f = Frac(v / s) * s, slat = Step(s * 0.36f - blur, s * 0.36f + blur, f) * Step(s, s - blur * 1.5f, f), cord = Min(Abs(u - w * 0.22f), Abs(u - w * 0.78f)); slat *= 0.35f + 0.65f * Step(0.4f, 1.6f + blur * 0.4f, cord);
            float leaf = 0, px = u - w * 0.98f, py = v - h * 0.9f; { float t = Math.Clamp(-px / (w * 0.5f), 0, 1), sx = -t * w * 0.5f, sy = -h * 0.62f * Pow(t, 0.7f); leaf = Step(1.5f + blur, -blur, Len(px - sx, py - sy) - 2); for (int i = 1; i < 9; i++) { float q = i / 9f, lx = -q * w * 0.5f, ly = -h * 0.62f * Pow(q, 0.7f), a = (i % 2 == 0 ? -2.6f : -1.0f) + 0.5f * (Hash(i, 1, c.K) - 0.5f), l = h * 0.085f * (1.25f - 0.5f * q); var (ru, rv) = Turn(px - lx, py - ly, a); ru -= l * 1.1f; leaf = Max(leaf, Step(blur, -blur, (Len(ru / l, rv / (l * 0.52f * (1 - 0.35f * ru / l))) - 1) * l * 0.5f)); } } float light = win * slat * (1 - 0.9f * leaf) * (0.75f + 0.25f * Exp(-u / w)); return Ink.Mix(Ink.Mix(wall, c.Soft(x, y), 0.4f).At(0.165f).Lift(0.006f * Noise(x / 2.4f, y / 2.4f) + 0.03f * Exp(-Pow((u / w - 0.5f) * 1.6f, 2) - Pow((v / h - 0.5f) * 1.8f, 2))), sun, light * 0.88f);
        };
    }

    static Shade ToyBricks(Canvas c)
    {
        float s = c.R(1, 36, 52); return (x, y) =>
        {
            int i = (int)Floor(x / s), j = (int)Floor(y / s); int bj = (int)Floor(j / 2f), oj = Mod(j, 2), sh = Mod(bj, 2) * 2 + (int)(Hash(bj, 1, c.K) * 3), bi = (int)Floor((i + sh) / 4f), oi = Mod(i + sh, 4); bool split = Hash(bi, bj, c.K) > 0.6f; int id = split ? bi * 2 + oi / 2 : bi * 2; int wide = split ? 2 : 4; if (split) oi %= 2; float q = Hash(id, bj, c.K + 2); var k = Ink.Mix(Pal(c, (int)(q * 50)), c.Sharp((i + 0.5f) * s, (j + 0.5f) * s), 0.3f).Rich(1.2f).At(0.21f + 0.09f * Hash(id, bj, c.K + 3));
            float u = Frac(x / s) * s, v = Frac(y / s) * s, bx = oi * s + u, by = oj * s + v, e = Min(Min(bx, wide * s - bx), Min(by, 2 * s - by)), d = Len(u - s / 2, v - s / 2), r = s * 0.31f, lean = -((u - s / 2) + (v - s / 2)) / (d + 1) * 0.7f; k = k.Lift(-0.075f * Exp(-e / 1.1f) + (by < 3.5f || bx < 3.5f ? 0.022f : 0)); if (d > r) return k.Lift(-0.05f * Exp(-Max(0, Len(u - s / 2 - 3, v - s / 2 - 4) - r) / 3.4f)); return k.Lift(0.022f + 0.055f * lean * Exp(-(r - d) / 2.2f) + 0.012f * lean * d / r);
        };
    }

    static Shade Jigsaw(Canvas c)
    {
        float s = c.R(1, 98, 140); float Edge(float along, float across, int a, int b, int k) { float side = Hash(a, b, c.K + k) < 0.5f ? 1 : -1, off = (Hash(a, b, c.K + k + 5) - 0.5f) * 0.12f; along -= 0.5f + off; across *= side; float line = across - 0.02f * Cos(along * 9), knob = Len(along, across - 0.13f) - 0.105f, neck = Max(Abs(along) - 0.052f, Abs(across - 0.03f) - 0.06f); float d = line < 0 ? line : line; float bump = Min(knob, neck); return side * (Max(-0, 1) * (bump < 0 ? -1 : 1) * Min(Abs(bump), Abs(line) + (Abs(along) < 0.05f && across is > -0.03f and < 0.1f ? 1 : 0)) * 0 + (bump < 0 ? bump : line)); }
        return (x, y) =>
        {
            float u = x / s, v = y / s; int i = (int)Floor(u), j = (int)Floor(v); float fu = u - i, fv = v - j; float l = Edge(fv, fu, i, j, 1), r = Edge(fv, fu - 1, i + 1, j, 1), t = Edge(fu, fv, i, j, 2), b = Edge(fu, fv - 1, i, j + 1, 2); int pi = i, pj = j; if (l < 0) pi--; else if (r > 0) pi++; if (t < 0) pj--; else if (b > 0) pj++; float e = Min(Min(Abs(l), Abs(r)), Min(Abs(t), Abs(b))) * s; float n = Hash(pi, pj, c.K); var k = c.Sharp((pi + 0.5f) * s, (pj + 0.5f) * s).Rich(1.15f); k = Ink.Mix(k, c.Sharp(x, y), 0.5f).At(0.17f + 0.13f * c.Light(x, y) + 0.035f * (n - 0.4f)); float lit = (l * 0 + (fu + fv < 1 ? 1 : -1)); return k.Lift(-0.095f * Exp(-e / 1.3f) + 0.022f * Exp(-Abs(e - 3.4f) / 1.5f) * lit + 0.004f * Noise(x / 2, y / 2));
        };
    }

    // ── gallery ──

    static Shade Enso(Canvas c)
    {
        float cx = c.X * c.R(1, 0.36f, 0.7f), cy = c.Y * c.R(2, 0.44f, 0.56f), r = c.Y * c.R(3, 0.27f, 0.35f), from = c.R(4, 0, 6.28f), dir = c.R(5) < 0.5f ? 1 : -1, w0 = r * c.R(6, 0.16f, 0.25f); var paper = Ink.Mix(c.Base, c.Soft(c.X / 2, c.Y / 2), 0.4f); bool light = paper.L < 0.25f; paper = paper.At(light ? 0.17f : 0.31f); var ink = light ? Ink.Mix(c.Hi, c.Accent, 0.5f).At(0.35f) : Ink.Mix(c.Lo, c.Accent, 0.15f).At(0.14f); var seal = c.Accent.Rich(1.4f).At(light ? 0.3f : 0.24f);
        return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, d = Len(dx, dy), t = (Atan2(dy, dx) - from) * dir / (2 * PI); t -= Floor(t); float rr = r * (1 + 0.05f * Sin(t * 5 + from) - 0.07f * t), w = w0 * (0.55f + 0.6f * Pow(Max(0, Sin(PI * Min(1, t * 1.05f + 0.12f))), 0.7f)) * Sqrt(Min(1, t / 0.035f + 0.02f)) * (t > 0.9f ? Max(0, 1 - (t - 0.9f) * 9) : 1), o = (d - rr) / w, hair = Noise(o * 9, t * 3.5f, c.K) * 0.6f + Noise(o * 23, t * 9, c.K + 1) * 0.5f, dry = Step(0.1f, 0.95f, t) * 1.05f, a = Step(1.02f, 0.93f, Abs(o) + 0.07f * Noise(t * 60, o, 3)) * Step(-0.62f + dry * 0.75f, -0.42f + dry * 0.75f, hair + 0.12f);
            var k = paper.Lift(0.010f * Noise(x / 2.6f, y / 2.6f) + 0.018f * Clouds(x / 240, y / 240, 4, c.K) + 0.01f * Step(0.62f, 0.75f, Noise(x / 34, y / 3.6f, c.K + 6))); k = Ink.Mix(k, ink.Lift((light ? -0.05f : 0.05f) * Max(0, hair) * t), a * 0.96f); for (int i = 0; i < 13; i++) { float b = from + dir * 2 * PI * (0.86f + 0.12f * Hash(i, 1, c.K)), q = r * (1 + 0.5f * (Hash(i, 2, c.K) - 0.35f)); k = Ink.Mix(k, ink, In(c, Len(x - cx - Cos(b) * q, y - cy - Sin(b) * q) - 1 - 5 * Pow(Hash(i, 3, c.K), 3))); } float sx = x - cx - r * 1.38f, sy = y - cy - r * 0.82f, sq = Box(sx, sy, 17, 17, 3); if (sq < 0) { bool cut = Abs(Frac(sx / 9.5f + 0.5f) - 0.5f) < 0.12f && Abs(sy) < 11 || Abs(Frac(sy / 11 + 0.1f) - 0.5f) < 0.1f && Abs(sx) < 11; k = cut ? k : seal; } return k;
        };
    }

    static Shade Chalk(Canvas c)
    {
        var p = new Plate(c); int s = 0; float R(float a, float b) => a + (b - a) * Hash(++s, 11, c.K); void L(float a, float b, float x, float y, int id = 0) => p.Curve(t => (a + (x - a) * t + 1.6f * Noise(t * 5, a), b + (y - b) * t + 1.6f * Noise(t * 5, b)), 8, 2.1f, 1, 0, id); for (int q = 0; q < 8; q++)
        {
            float x = c.X * ((q % 4 + 0.5f) / 4 + R(-0.04f, 0.04f)), y = c.Y * ((q / 4 + 0.5f) / 2 + R(-0.07f, 0.07f)), r = R(62, 104); int id = q % 3; switch ((int)((q + (int)(c.R(1) * 8)) % 8))
            {
                case 0: p.Ring(x, y, r, 2.2f, 1, id); L(x, y, x + r * 0.7f, y - r * 0.7f, id); L(x - r, y, x + r, y, id); p.Curve(t => (x + r * 0.3f * Cos(-t * 0.78f), y + r * 0.3f * Sin(-t * 0.78f)), 6, 2, 1, 0, id); break;
                case 1: L(x - r, y + r * 0.7f, x + r * 1.1f, y + r * 0.7f, id); L(x - r, y + r * 0.7f, x - r, y - r, id); p.Curve(t => (x - r + 2 * r * t, y + r * 0.6f - r * 1.4f * t * t), 16, 2.3f, 1, 0, 2); L(x - r - 5, y - r + 9, x - r, y - r, id); L(x - r + 5, y - r + 9, x - r, y - r, id); break;
                case 2: L(x - r, y + r * 0.6f, x + r, y + r * 0.6f, id); L(x + r, y + r * 0.6f, x + r, y - r * 0.8f, id); L(x + r, y - r * 0.8f, x - r, y + r * 0.6f, id); L(x + r - 13, y + r * 0.6f, x + r - 13, y + r * 0.6f - 13, id); L(x + r - 13, y + r * 0.6f - 13, x + r, y + r * 0.6f - 13, id); break;
                case 3: for (int i = 0; i < 4; i++) { float py = y - r * 0.8f + i * r * 0.5f, px = x - r; for (int g = 0; g < 7; g++) { if (R(0, 1) < 0.2f) { px += r * 0.22f; continue; } float w = r * R(0.1f, 0.2f), h = r * 0.17f, a = R(0, 6), b = R(1, 3); p.Curve(t => (px + w * (0.5f + 0.5f * Cos(a + t * 6 * b / 2)), py + h * Sin(a * 2 + t * 5 * b / 2)), 14, 1.8f, 1, 0, i == 2 ? 2 : id); px += w + r * 0.12f; } } break;
                case 4: p.Curve(t => (x + r * t * Cos(t * 15), y + r * t * Sin(t * 15)), 90, 1.5f, 1, 0, id); break;
                case 5: for (int i = 0; i < 3; i++) p.Curve(t => (x + r * (Cos(t * 2 * PI) * Cos(i * PI / 3) - 0.34f * Sin(t * 2 * PI) * Sin(i * PI / 3)), y + r * (Cos(t * 2 * PI) * Sin(i * PI / 3) + 0.34f * Sin(t * 2 * PI) * Cos(i * PI / 3))), 50, 2, 1, 0, i); p.Line(x, y, x, y, 5, 1, 0, 2); break;
                case 6: p.Curve(t => (x - r * 1.2f + 2.4f * r * t, y - r * 0.55f * Sin(t * 4 * PI)), 60, 2.2f, 1, 0, id); L(x - r * 1.25f, y, x + r * 1.3f, y, id); L(x - r * 1.2f, y - r * 0.8f, x - r * 1.2f, y + r * 0.8f, id); break;
                default: float d = r * 0.42f; L(x - r, y - d, x + d * 0.4f, y - d, id); L(x + d * 0.4f, y - d, x + d * 0.4f, y + r - d * 0.6f, id); L(x + d * 0.4f, y + r - d * 0.6f, x - r, y + r - d * 0.6f, id); L(x - r, y + r - d * 0.6f, x - r, y - d, id); L(x - r, y - d, x - r + d, y - r, id); L(x + d * 0.4f, y - d, x + d * 1.4f, y - r, id); L(x - r + d, y - r, x + d * 1.4f, y - r, id); L(x + d * 1.4f, y - r, x + d * 1.4f, y + r - d * 1.5f, id); L(x + d * 0.4f, y + r - d * 0.6f, x + d * 1.4f, y + r - d * 1.5f, id); break;
            }
        }
        var board = Ink.Mix(c.Base, c.T(1), 0.3f).At(0.175f); var chalk = Ink.Mix(c.Hi, c.T(1), 0.15f).Rich(0.7f).At(0.375f); return (x, y) => { float smear = Clouds(x / 210, y / 48 + x / 330, 5, c.K), dust = Hash((int)(x / 1.4f), (int)(y / 1.4f), 4), ink = p[x, y] * (dust > 0.22f ? 1 : 0.5f); var k = board.Lift(0.05f * Max(0, smear) + 0.008f * (dust - 0.5f)); return Ink.Mix(k, p.Who(x, y) == 2 ? c.Accent.At(0.375f) : chalk, ink); };
    }

    static Shade DripPainting(Canvas c)
    {
        var s = new Plate(c); int n = 0; float R(float a, float b) => a + (b - a) * Hash(++n, 12, c.K); for (int q = 0; q < 104; q++) { float x = c.X * R(-0.05f, 1.05f), y = c.Y * R(-0.05f, 1.05f), a = R(0, 6.3f), turn = R(-0.09f, 0.09f), w = 0.8f + 5.2f * Pow(R(0, 1), 2.2f); int id = q % 9, len = (int)R(28, 105); for (int i = 0; i < len; i++) { float st = R(6, 15), u = x + Cos(a) * st, v = y + Sin(a) * st, r = w * (0.55f + 0.75f * Abs(Noise(i / 5f, q))); s.Line(x, y, u, v, r, 1 + q * 0.01f, 0, id); if (R(0, 1) < 0.045f) s.Line(u, v, u, v, w * R(1.3f, 2.6f), 1 + q * 0.01f, 0, id); if (R(0, 1) < 0.11f) { float sx = u + R(-34, 34), sy = v + R(-34, 34); s.Line(sx, sy, sx + R(-3, 3), sy + R(-3, 3), R(0.6f, 2.6f), 1 + q * 0.01f, 0, id); } (x, y) = (u, v); a += turn + R(-0.42f, 0.42f); turn += R(-0.025f, 0.025f); } }
        var canvas = Ink.Mix(c.Base, c.Soft(c.X / 2, c.Y / 2), 0.4f); Ink[] ink = [.. Enumerable.Range(0, 9).Select(i => i % 4 == 1 ? c.Lo.At(0.135f) : i % 4 == 3 ? Ink.Mix(c.Hi, Pal(c, i), 0.2f).At(0.35f) : Pal(c, i / 2 + 3).Rich(1.3f).At(0.225f + 0.025f * (i % 5)))]; canvas = canvas.At(0.215f); return (x, y) => Ink.Mix(canvas.Lift(0.008f * Sin(x * 1.7f) * Sin(y * 1.7f)), ink[s.Who(x, y) % 9], Min(1, s[x, y]));
    }

    static Shade DeStijl(Canvas c)
    {
        var black = c.Lo.At(0.128f); float w = c.R(1, 5, 8); Ink[] ink = [c.T(0), c.T(0).Lift(0.018f), c.T(0).Lift(-0.02f), c.Accent.Rich(1.25f).At(0.325f), c.T(1).Rich(1.3f).At(0.265f), c.T(2).Rich(1.3f).At(0.225f), Ink.Mix(c.Hi, c.T(1), 0.2f).At(0.34f)]; return (x, y) =>
        {
            float x0 = 0, y0 = 0, x1 = c.X, y1 = c.Y; int id = 1; for (int d = 0; d < 7; d++) { float dx = x1 - x0, dy = y1 - y0, h = Hash(id, d, c.K); if (d > 2 && h < 0.26f || dx < 120 && dy < 120) break; float t = 0.27f + 0.46f * Hash(id, d, c.K + 1); if (dx > dy * (0.75f + 0.6f * h)) { float m = x0 + dx * t; if (x < m) { x1 = m; id = id * 2; } else { x0 = m; id = id * 2 + 1; } } else { float m = y0 + dy * t; if (y < m) { y1 = m; id = id * 2; } else { y0 = m; id = id * 2 + 1; } } }
            float e = Min(Min(x0 > 0 ? x - x0 : 99, x1 < c.X ? x1 - x : 99), Min(y0 > 0 ? y - y0 : 99, y1 < c.Y ? y1 - y : 99)); float q = Hash(id, 9, c.K); var k = ink[q < 0.46f ? (int)(q / 0.46f * 3) : 3 + (int)((q - 0.46f) / 0.5401f * 4)]; return Ink.Mix(k.Lift(0.005f * Noise(x / 60, y * 0.8f, id)), black, Step(w / 2 + c.Px, w / 2 - c.Px, e));
        };
    }

    static Shade Discs(Canvas c)
    {
        var s = new Sheet(c, (x, y) => c.Soft(x, y).Lift(-0.03f)); for (int i = 0; i < 11; i++)
        {
            float x = c.X * (0.05f + 0.9f * Frac(c.R(1) + i * 0.618f)), y = c.Y * c.R(i * 5 + 2, 0.02f, 0.98f), r = c.Y * c.R(i * 5 + 3, 0.12f, 0.36f), a = c.R(i * 5 + 4, 0, 3.14f); int n = 3 + (int)(c.R(i * 5 + 5) * 3), id = i; s.Stamp(x, y, r + 1, (dx, dy, k) => { float d = Len(dx, dy); if (d > r + 1) return k; var (u, v) = Turn(dx, dy, a); int ring = Math.Min(n - 1, (int)(d / r * n)), side = (u > 0 ? 1 : 0) + (v > 0 && (ring & 1) == 0 ? 2 : 0); float h = Hash(id * 9 + ring, side, c.K); var ink = Ink.Mix(Pal(c, (int)(h * 60)), c.Accent, h > 0.86f ? 0.8f : 0).Rich(1.3f).At(0.19f + 0.14f * Hash(id * 9 + ring, side, c.K + 1)); float f = Frac(d / r * n) * r / n; return Ink.Mix(k, ink.Lift(-0.012f * Exp(-f / 5)), 0.82f * In(c, d - r)); });
        }
        return s.Done();
    }

    static Shade PopArt(Canvas c)
    {
        int nx = 3, ny = 2; float gap = 9, w = c.X / nx, h = c.Y / ny; var set = Enumerable.Range(0, nx * ny).Select(i => { var hue = Spin(c.Accent, (i - 2) * 0.85f); var a = Ink.Mix(Pal(c, i + 1), hue, 0.6f).Rich(1.4f); return (dark: Ink.Mix(c.Lo, a, 0.35f).At(0.145f), mid: a.At(0.235f), high: Ink.Mix(Pal(c, i + 3), Spin(hue, 2.4f), 0.55f).Rich(1.4f).At(0.335f), dot: Pal(c, i + 2).Rich(1.3f).At(0.29f)); }).ToArray(); return (x, y) =>
        {
            int i = Math.Clamp((int)(x / w), 0, nx - 1), j = Math.Clamp((int)(y / h), 0, ny - 1); float u = x - i * w, v = y - j * h, e = Min(Min(u, w - u), Min(v, h - v)); if (e < gap / 2) return c.Lo.At(0.13f); var p = set[j * nx + i]; float mis = ((i + j) & 1) == 0 ? 5 : -5, l = c.Light(u / w * c.X, v / h * c.Y), l2 = c.Light(Math.Clamp((u + mis) / w, 0, 1) * c.X, v / h * c.Y); var k = l2 > 0.56f ? p.high : p.mid; if (l2 is > 0.34f and < 0.72f) { float g = 8, dx = Frac((u + v) / g / 1.414f) - 0.5f, dy = Frac((u - v) / g / 1.414f) - 0.5f; if (Len(dx, dy) < 0.32f) k = p.dot; } return Ink.Mix(k, p.dark, Step(0.32f, 0.27f, l));
        };
    }

    static Shade Banknote(Canvas c)
    {
        var p = new Plate(c); var back = new Plate(c); for (int i = 0; i < 4; i++)
        {
            float x = c.X * (i % 2 == 0 ? c.R(i * 5 + 1, 0, 0.42f) : c.R(i * 5 + 1, 0.58f, 1)), y = c.Y * (i < 2 ? c.R(i * 5 + 2, 0.05f, 0.45f) : c.R(i * 5 + 2, 0.55f, 0.95f)), r = c.Y * c.R(i * 5 + 3, 0.2f, 0.34f); int n = 5 + (int)(c.R(i * 5 + 4) * 7), id = i; void Band(float from, float to, int many, float w) { for (int j = 0; j < many; j++) { float at = j * 2 * PI / many; p.Curve(t => { float a = t * 2 * PI, q = r * ((from + to) / 2 + (to - from) / 2 * Sin(a * n + at)); return (x + Cos(a) * q, y + Sin(a) * q); }, 46 * n / 2, w, 0.9f, 0, id); } }
            Band(0.66f, 1, 9, 0.75f); Band(0.36f, 0.7f, 6, 0.7f); Band(0.06f, 0.4f, 5, 0.65f); p.Ring(x, y, r * 1.04f, 1.1f, 0.9f, id);
        }
        for (float y = -30; y < c.Y + 30; y += 15) { float y0 = y; back.Curve(t => (t * c.X, y0 + 21 * Sin(t * c.X / 74) + 10 * Sin(t * c.X / 200 + y0 / 90)), 170, 0.6f, 0.6f); back.Curve(t => (t * c.X, y0 - 21 * Sin(t * c.X / 74) + 10 * Sin(t * c.X / 200 + y0 / 90)), 170, 0.6f, 0.6f); }
        var paper = Ink.Mix(c.Base, c.Soft(c.X / 2, c.Y / 2), 0.4f); Ink a1 = Ink.Mix(c.Hi, c.T(1), 0.45f).At(0.335f), b1 = c.Accent.Rich(1.1f).At(0.335f); return (x, y) => { var k = Ink.Mix(paper, c.Soft(x, y), 0.5f).At(0.18f); float m = p[x, y]; k = Ink.Mix(k, a1.At(0.27f), back[x, y] * 0.7f); return Ink.Mix(k, (p.Who(x, y) & 1) == 0 ? b1 : a1, m); };
    }

    static Shade TieDye(Canvas c)
    {
        float cx = c.X * c.R(1, 0.36f, 0.68f), cy = c.Y * c.R(2, 0.38f, 0.62f), arms = 3 + (int)(c.R(3) * 4), wind = c.R(4) < 0.5f ? 1 : -1; Ink[] ink = [.. Enumerable.Range(0, 6).Select(i => Ink.Mix(Pal(c, i + 3), Spin(c.Accent, i * 0.8f - 2), 0.35f).Rich(1.35f).At(0.225f + 0.02f * (i % 4)))]; var cloth = Ink.Mix(c.Hi, c.T(1), 0.2f).At(0.345f); return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, r = Len(dx, dy) + 1, a = Atan2(dy, dx), n = Clouds(x / 62, y / 62, 5, c.K), t = (a / (2 * PI) * arms + wind * Sqrt(r) * 0.32f) * 2 + 0.75f * n, k0 = Floor(t), f = t - k0; int i = Mod((int)k0, (int)arms * 2) % 6; float ring = Sin(r / 17 + 5 * n + a * 2), bleed = Step(0.32f, 0.5f, Abs(f - 0.5f) + 0.17f * n + 0.06f * ring); var k = Ink.Mix(ink[i], ink[(i + 1) % 6], Step(0.55f, 1.05f, f + 0.3f * n)); return Ink.Mix(k.Lift(0.022f * ring + 0.02f * n), cloth, 0.72f * bleed * (0.55f + 0.45f * Sin(r / 9 + 9 * n)) + 0.6f * Exp(-r / 34)).Lift(0.004f * Sin(x * 2) * Sin(y * 2));
        };
    }

    static Shade Shibori(Canvas c)
    {
        float s = c.R(1, 128, 190); int style = (int)(c.R(2) * 3); var dye = Ink.Mix(c.Base, c.T(1), 0.4f).Rich(1.3f).At(0.175f); var cloth = Ink.Mix(c.Hi, c.T(1), 0.35f).At(0.34f); return (x, y) =>
        {
            float n = Clouds(x / 40, y / 40, 4, c.K), u = Abs(Frac(x / s) - 0.5f) * 2, v = Abs(Frac(y / s) - 0.5f) * 2, m = 0; u += 0.05f * n; v += 0.05f * n; if (style == 0) { m = Exp(-Abs(u - v) * 11) + Exp(-Abs(u + v - 1) * 13) + 0.8f * Exp(-Min(Abs(1 - u), Abs(1 - v)) * 14); } else if (style == 1) { float d = Len(u, v), w = Sin(d * 15 + 1.5f * n) * 0.5f + 0.5f; m = Pow(w, 3) * Exp(-d * 1.1f) * 1.5f + 0.7f * Exp(-Abs(1 - Max(u, v)) * 12); float a = Atan2(v, u) * 14; m *= 0.75f + 0.25f * Sin(a + 6 * n); } else { float q = Abs(u + v - 1), w = 0.5f + 0.5f * Sin((u - v) * 13 + 2 * n); m = Pow(w, 4) * 0.8f + Exp(-q * 10); }
            m *= 0.72f + 0.8f * Clouds(x / 90, y / 90, 4, c.K + 5); return Ink.Mix(Ink.Mix(dye, c.Soft(x, y), 0.25f).At(0.175f).Lift(0.025f * n), cloth, Math.Clamp(m, 0, 0.92f)).Lift(0.005f * Sin(x * 1.9f) + 0.005f * Sin(y * 1.9f));
        };
    }

    static Shade CrossStitch(Canvas c)
    {
        float s = c.R(1, 11, 14); var cloth = Ink.Mix(c.Base, c.Hi, 0.2f).At(0.2f); return (x, y) =>
        {
            int i = (int)Floor(x / s), j = (int)Floor(y / s); float u = Frac(x / s) - 0.5f, v = Frac(y / s) - 0.5f, hole = Len(0.5f - Abs(u), 0.5f - Abs(v)); var bg = cloth.Lift(0.012f * Sin(x * 2.1f) * Sin(y * 2.1f)); if (hole < 0.13f) return bg.Lift(-0.06f); float px = (i + 0.5f) * s, py = (j + 0.5f) * s, l = c.Light(px, py); int border = Math.Min(Math.Min(i, j), Math.Min((int)(c.X / s) - i, (int)(c.Y / s) - j)); Ink ink; if (border < 7) { if (border is 1 or 5 || border == 3 && ((i + j) & 1) == 0) ink = c.Accent.At(0.3f); else return bg; } else { ink = c.Sharp(px, py).Rich(1.3f); ink = ink.At(0.165f + 0.045f * Round(l * 3.6f)); }
            float a = Abs(u - v) * 0.707f, b = Abs(u + v) * 0.707f; if (b < 0.15f) return ink.Lift(0.055f * (0.5f - b / 0.15f) + 0.012f * Sin((u - v) * 24)); if (a < 0.15f) return ink.Lift(-0.015f + 0.045f * (0.5f - a / 0.15f) - 0.04f * Exp(-(b - 0.15f) * 22) + 0.012f * Sin((u + v) * 24)); return bg.Lift(-0.03f * Exp(-(Min(a, b) - 0.15f) * 14));
        };
    }

    static Shade Rug(Canvas c)
    {
        float s = c.R(1, 5.4f, 7); Ink field = c.T(0).At(0.2f), a = Ink.Mix(c.Accent, c.T(1), 0.2f).Rich(1.2f).At(0.285f), b = c.T(1).Rich(1.2f).At(0.24f), d1 = c.Lo.At(0.145f), cream = Ink.Mix(c.Hi, c.T(1), 0.2f).At(0.335f); int seed = (int)(c.R(2) * 90); int W = (int)(c.X / s), H = (int)(c.Y / s); return (x, y) =>
        {
            int i = (int)(x / s), j = (int)(y / s), mx = Math.Min(i, W - i), my = Math.Min(j, H - j), e = Math.Min(mx, my), run = my < mx ? i - W / 2 : j - H / 2; Ink k; if (e < 2) k = Frac(run / 2f) < 0.5f ? cream : d1; else if (e < 4) k = a; else if (e < 15) { int u = Math.Abs(Mod(run, 14) - 7), v = Math.Abs(e - 9); k = u + v < 3 ? cream : u + v < 5 ? a : u + v == 6 ? d1 : b; } else if (e < 17) k = d1; else if (e < 19) k = ((run + e) & 3) < 2 ? cream : a; else if (e < 21) k = d1; else
            {
                int px = Math.Abs(i - W / 2), py = Math.Abs(j - H / 2), m = px * 2 / 3 + py, R = H / 2 - 24; if (m < R) { int q = (R - m) / 3; k = (q % 5) switch { 0 => cream, 1 => d1, 2 => a, 3 => ((px + py) & 3) == 0 ? cream : a, _ => b }; if (m < R / 4) k = Math.Abs(px - py) < 2 || px < 1 || py < 1 ? cream : a; } else { int g = 18, gx = Mod(i - W / 2, g) - g / 2, gy = Mod(j - H / 2 + (Mod((int)Floor((i - W / 2) / (float)g), 2) * g / 2), g) - g / 2, u = Math.Abs(gx), v = Math.Abs(gy); int h = (int)(Hash((int)Floor((i - W / 2) / (float)g), seed, c.K) * 3); k = u + v < 2 ? cream : u + v < 5 ? (h == 0 ? a : h == 1 ? b : cream) : u == v && u < 7 ? a : (u == 0 || v == 0) && u + v < 8 ? d1 : field; } }
            return Ink.Mix(k, c.Soft(x, y), 0.15f).Lift(0.045f * (Hash(i, j, 4) - 0.5f) + 0.03f * (0.5f - Frac(y / s)) + 0.012f * (0.5f - Abs(Frac(x / s) - 0.5f)) + 0.018f * Noise(j / 9f, 3, c.K));
        };
    }

    static Shade Sequins(Canvas c)
    {
        float s = c.R(1, 25, 35), h = s * 0.5f, R = s * 0.56f; return (x, y) =>
        {
            float wave = Noise(x / 270, y / 210, c.K) * 1.7f; for (int j = (int)Ceiling((y - R) / h); j * h < y + R; j++)
            {
                float sh = (j & 1) * s / 2; int i = (int)Floor((x - sh) / s); float cx = (i + 0.5f) * s + sh, dx = (x - cx) / R, dy = (y - j * h) / R, d = Len(dx, dy); if (d > 1) continue; float t = Hash(i, j, c.K), a = Hash(i, j, c.K + 1) * 6.28f, turn = 0.5f * Cos(a) * -0.5f + 0.5f * Sin(a) * -0.8f + 0.55f * wave * (0.4f + t) - 0.1f; var ink = Ink.Mix(c.Sharp(Math.Clamp(cx, 0, c.X), Math.Clamp(j * h, 0, c.Y)), Pal(c, (int)(t * 50)), 0.35f).Rich(1.35f).At(0.232f).Lift(0.085f * turn + 0.035f * (Cos(a) * dx + Sin(a) * dy)); if (t > 0.955f) ink = Ink.Mix(ink, c.Hi, 0.75f).At(0.375f); return ink.Lift(0.03f * Step(0.8f, 0.92f, d) - 0.085f * Step(0.94f, 1, d) + 0.02f * Exp(-Pow((dy - 0.45f + dx * 0.3f) * 6, 2)));
            }
            return c.Lo.At(0.14f);
        };
    }

    static Shade Paisley(Canvas c)
    {
        var tail = Enumerable.Range(1, 14).Select(i => { float t = i / 14f; return (1.25f * Pow(t, 2.3f) - 0.3f * t, -(2.15f * t - 0.75f * t * t * t), 0.97f * Pow(1 - t, 0.9f) + 0.045f); }).ToArray(); var s = new Sheet(c, (x, y) => { var k = Ink.Mix(c.Base, c.Soft(x, y), 0.4f).Lift(-0.045f); float d = Len(Frac(x / 23 + (int)Floor(y / 20) * 0.5f) - 0.5f, (Frac(y / 20) - 0.5f) * 0.87f) * 23; return Ink.Mix(k, c.T(1).At(0.265f), 0.75f * In(c, d - 1.9f)); }); foreach (var (x, y, n) in Sheet.Scatter(c, 176, 1))
        {
            float r = 42 + 28 * Hash(n, 5, c.K), a = Hash(n, 6, c.K) * 6.3f, side = Hash(n, 7, c.K) < 0.5f ? 1 : -1; Ink p = Pal(c, (int)(Hash(n, 8, c.K) * 30)).Rich(1.2f).At(0.25f), q = Ink.Mix(c.Accent, c.Hi, 0.25f).At(0.335f), dark = c.Lo.At(0.15f);
            float Drop(float u, float v, float z) { u /= z; v /= z; float best = Len(u, v) - 1; if (v < 0.4f) foreach (var (cx, cy, rr) in tail) best = Min(best, Len(u - cx, v - cy) - rr); return best * z; }
            s.Stamp(x, y, r * 2.4f, (dx, dy, k) =>
            {
                var (u, v) = Turn(dx, dy, a); u *= side; v -= r * 0.45f; float d = Drop(u, v, r); if (d > 5) return k; float t = v > 0 ? Atan2(v, u) : (u > 0.35f * -v ? v / r : PI - v / r), rim = Frac(t * 3.6f) - 0.5f; if (d > 1) return Abs(rim) < 0.24f ? Ink.Mix(k, q, In(c, d - 4)) : k; float inner = Drop(u, v, r * 0.66f), core = Drop(u, v, r * 0.44f), w = d / r; var ink = dark; if (w < -0.045f) ink = p; if (w is < -0.13f and > -0.23f) ink = Abs(Frac(t * 4) - 0.5f) < 0.2f ? q : dark; if (inner < 0) ink = p.Lift(-0.05f); if (Abs(inner) < 1.3f) ink = q; if (core < 0) ink = Ink.Mix(p, c.T(2), 0.5f).At(0.28f);
                float fl = Len(u, v) / r, lim = 0.3f * (0.66f + 0.34f * Cos(t * 7)); if (fl < lim) ink = q; if (fl < 0.09f) ink = dark; return Ink.Mix(k, ink, In(c, d));
            });
        }
        return s.Done();
    }

    static Shade Damask(Canvas c)
    {
        float s = c.R(1, 190, 270); var ground = Ink.Mix(c.Base, c.T(1), 0.2f); var satin = ground.Lift(ground.L > 0.27f ? -0.06f : 0.062f); return (x, y) =>
        {
            int col = (int)Floor(x / s); float u = Abs(Frac(x / s) - 0.5f) * 2, yy = y / (s * 1.35f) + (col & 1) * 0.5f, v = Frac(yy) * 2 - 1, av = Abs(v), m = 9; float ogee = 0.93f * Pow(Cos(v * PI / 2), 0.75f); m = Min(m, Abs(u - ogee) - 0.045f); float px = u, py = v; float r = Len(px, py + 0.1f), a = Atan2(px, -(py + 0.1f)); m = Min(m, r - 0.44f * (0.55f + 0.45f * Pow(Abs(Cos(a * 2.5f)), 0.6f))); if (r is > 0.12f and < 0.17f) m = 1; for (int i = 0; i < 3; i++) { float cy = 0.42f + 0.17f * i, q = Len((px - 0.18f * (1 - i * 0.28f)) * 1.0f, py - cy); float leaf = Max(Len(px + 0.05f, py - cy) - 0.36f * (1 - 0.24f * i), 0.29f * (1 - 0.24f * i) - Len(px + 0.05f, py - cy - 0.085f)); m = Min(m, leaf); } m = Min(m, Max(px - 0.02f, Abs(py - 0.55f) - 0.42f)); m = Min(m, Len(px, py + 0.72f) - 0.09f); m = Min(m, Max(Len(px - 0.0f, py + 0.6f) - 0.3f, 0.24f - Len(px, py + 0.52f)));
            float k = Step(0.006f, -0.006f, m), sheen = 0.5f + 0.5f * Sin((x * 0.6f + y) / 230 + Noise(x / 260, y / 260, c.K) * 2); var g = Ink.Mix(ground, c.Soft(x, y), 0.3f).Lift(0.008f * Sin(y * 2.6f)); return Ink.Mix(g, satin.Lift(0.025f * sheen + 0.006f * Sin(x * 2.2f)), k);
        };
    }

    static Shade Azulejo(Canvas c)
    {
        float s = c.R(1, 126, 176); Ink glaze = Ink.Mix(c.Hi, c.T(1), 0.2f).At(0.335f), blue = Ink.Mix(c.T(1), c.Base, 0.3f).Rich(1.3f).At(0.19f), mid = c.T(1).Rich(1.2f).At(0.265f), gold = c.Accent.Rich(1.15f).At(0.305f); int na = 4 + (int)(c.R(2) * 3); return (x, y) =>
        {
            int i = (int)Floor(x / s), j = (int)Floor(y / s); float u = Abs(Frac(x / s) - 0.5f) * 2, v = Abs(Frac(y / s) - 0.5f) * 2, e = (1 - Max(u, v)) * s / 2; if (e < 1.4f) return c.Lo.At(0.15f); bool odd = ((i + j) & 1) == 1; float a = Min(u, v), b = Max(u, v), r = Len(u, v), t = Atan2(v, u), co = Len(1 - u, 1 - v), w = c.Px / s * 2.6f; var k = glaze; void On(Ink ink, float d) => k = Ink.Mix(k, ink, Step(w, -w, d));
            if (!odd) { On(blue, Abs(co - 0.62f) - 0.06f); On(mid, co - 0.42f); On(glaze, co - 0.32f); On(gold, co - 0.2f); float p = 0.62f * Pow(Abs(Cos(t * 2)), 0.65f); On(blue, r - p); On(glaze, r - p * 0.72f); On(mid, r - p * 0.5f); On(gold, r - 0.13f); } else { On(mid, a + b - 0.98f); On(blue, Abs(a + b - 0.98f) - 0.05f); float p = 0.52f + 0.2f * Cos(t * na * 2); On(glaze, r - p); On(blue, Abs(r - p) - 0.035f); On(gold, r - 0.27f); On(blue, r - 0.13f); On(blue, co - 0.3f); On(glaze, co - 0.2f); On(gold, co - 0.09f); }
            float craze = Abs(Noise(x / 21 + i * 9, y / 21 + j * 9, c.K)); return k.Lift(0.02f * (Hash(i, j, c.K) - 0.5f) - 0.03f * Exp(-e / 3) + 0.025f * Exp(-Len(u * Sign(Frac(x / s) - 0.5f) + 0.55f, v * Sign(Frac(y / s) - 0.5f) + 0.6f) * 5) - (craze < 0.012f ? 0.022f : 0));
        };
    }

    static Shade Patchwork(Canvas c)
    {
        float s = c.R(1, 116, 160); return (x, y) =>
        {
            int i = (int)Floor(x / s), j = (int)Floor(y / s); float u = Frac(x / s) * s, v = Frac(y / s) * s, e = Min(Min(u, s - u), Min(v, s - v)), h = Hash(i, j, c.K); Ink a = Pal(c, (int)(h * 60)).Rich(1.1f).At(0.205f + 0.08f * Hash(i, j, c.K + 1)), b = Pal(c, (int)(Hash(i, j, c.K + 2) * 60) + 1).At(a.L > 0.245f ? a.L - 0.075f : a.L + 0.08f), k = a; float z = 13 + 9 * Hash(i, j, c.K + 3); switch ((int)(Hash(i, j, c.K + 4) * 8)) { case 0: if (Frac(u / z) < 0.45f) k = b; break; case 1: if (Len(Frac(u / z) - 0.5f, Frac(v / z) - 0.5f) < 0.27f) k = b; break; case 2: { float q = (Frac(u / z) < 0.5f ? 0.5f : 0) + (Frac(v / z) < 0.5f ? 0.5f : 0); k = Ink.Mix(a, b, q); break; } case 3: if (Frac((v + Abs(Frac(u / 26) - 0.5f) * 26) / z) < 0.5f) k = b; break; case 4: if (Frac((u + v) / z) < 0.35f) k = b; break; case 5: { float fx = Frac(u / (z * 1.7f)) - 0.5f, fy = Frac(v / (z * 1.7f)) - 0.5f, t = Atan2(fy, fx); if (Len(fx, fy) < 0.3f + 0.13f * Cos(t * 5)) k = Len(fx, fy) < 0.1f ? c.Accent : b; break; } case 6: { float du = Abs(u - s / 2), dv = Abs(v - s / 2); if (Frac((du + dv) / z / 1.5f) < 0.5f) k = b; break; } }
            k = k.Lift(0.035f * Pow(Min(1, e / (s * 0.3f)), 0.5f) - 0.035f + 0.006f * Sin(x * 2) * Sin(y * 2) + 0.012f * Noise(x / 24, y / 24) - 0.07f * Exp(-e / 1.6f)); float along = Min(u, s - u) < Min(v, s - v) ? v : u; return Abs(e - 9) < 1.2f && Frac(along / 11) < 0.58f ? Ink.Mix(c.Hi, c.Accent, 0.2f).At(0.35f) : k;
        };
    }

    static Shade Chrome(Canvas c)
    {
        float p = c.R(1, 0, 70), turn = c.R(2, 0, 6.28f); float H(float x, float y) { float u = x / 480 + p, v = y / 430, q = Noise(u, v, c.K), r = Noise(u + 3, v + 1, c.K + 1); return Noise(u + 0.95f * q, v + 0.95f * r, c.K + 2); } Ink sky = Ink.Mix(c.Hi, c.T(1), 0.35f), tint = Ink.Mix(c.Accent, c.T(1), 0.4f); return (x, y) =>
        {
            float h = H(x, y), nx = (H(x + 3, y) - h) * 105, ny = (H(x, y + 3) - h) * 105, e = ny * Cos(turn) + nx * Sin(turn) + h * 0.55f, w = 0.5f + 0.5f * Sin(e * 3.4f), band = Step(0.05f, 0.95f, w), core = Pow(w, 7), dark = Exp(-Pow((e - 0.42f) * 7, 2)); var k = Ink.Mix(c.Lo.At(0.145f), Ink.Mix(tint, c.Soft(x, y), 0.5f).Rich(1.15f).At(0.255f), band); k = Ink.Mix(k, sky.At(0.365f), core * 0.9f); return k.Lift(-0.075f * dark + 0.016f * nx);
        };
    }

    // ── deep sky ──

    static Shade Julia(Canvas c)
    {
        (float a, float b)[] set = [(-0.7269f, 0.1889f), (-0.8f, 0.156f), (0.285f, 0.01f), (-0.4f, 0.6f), (-0.70176f, -0.3842f), (-0.835f, -0.2321f), (-0.7885f, 0.13f)]; var (ca, cb) = set[(int)(c.R(1) * 7) % 7]; float z = c.R(2, 0.95f, 1.35f) / (c.Y / 2), turn = c.R(3, 0, 3.14f), ox = c.R(4, -0.25f, 0.25f), oy = c.R(5, -0.15f, 0.15f); var night = c.Lo.At(0.135f); return (x, y) => { var (u, v) = Turn((x - c.X / 2) * z, (y - c.Y / 2) * z, turn); u += ox; v += oy; int n = 0; float r2 = 0; for (; n < 90; n++) { float t = u * u - v * v + ca; v = 2 * u * v + cb; u = t; r2 = u * u + v * v; if (r2 > 40) break; } if (n == 90) return Ink.Mix(c.Accent, c.Hi, 0.3f).At(0.3f + 0.05f * Math.Clamp(Sqrt(r2), 0, 1)); float s = n + 1 - Log(Log(r2) * 0.5f) / 0.6931f, q = Math.Clamp(Pow(Max(0, s) / 62, 0.55f), 0, 1); var k = Ink.Mix(night, c.T(1).Rich(1.4f).At(0.25f), Step(0.15f, 0.6f, q)); return Ink.Mix(k, Ink.Mix(c.Accent, c.T(2), 0.3f + 0.3f * Sin(s * 0.35f)).Rich(1.3f).At(0.355f), Step(0.5f, 1, q)).Lift(0.014f * Sin(s * 0.9f)); };
    }

    static Shade Mandala(Canvas c)
    {
        float cx = c.X * c.R(1, 0.4f, 0.64f), cy = c.Y * c.R(2, 0.44f, 0.56f), R = c.Y * 0.5f; int n = 8 + 2 * (int)(c.R(3) * 5); var line = Ink.Mix(c.Accent, c.Hi, 0.3f).At(0.345f); return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, r = Len(dx, dy) / R, t = Atan2(dy, dx), w = c.Px / R * 0.9f; var k = Ink.Mix(c.Base, c.Soft(x, y), 0.5f).Lift(-0.05f); float lines = 9; int layer = (int)Floor(r / 0.17f); if (layer < 12) for (int l = Math.Max(0, layer - 1); l <= layer + 1; l++)
            {
                float r0 = l * 0.17f; int m = n * (l < 2 ? 1 : l < 6 ? 2 : 4), kind = (int)(Hash(l, 1, c.K) * 5); float g = t * m / (2 * PI) + (l & 1) * 0.5f, f = (Frac(g) - 0.5f), arc = f * 2 * PI / m * Max(r, 0.02f), v = r - r0, half = PI / m * (r0 + 0.08f), d = kind switch { 0 => Abs(arc) - half * Sin(PI * Math.Clamp(v / 0.21f, 0, 1)) * 0.95f, 1 => Len(arc, v - 0.085f) - Min(half * 0.72f, 0.06f), 2 => Abs(arc) / half + Abs(v - 0.085f) / 0.085f - 1, 3 => Abs(arc) - half * Sqrt(Max(0, 1 - Pow(v / 0.19f, 2))) * 0.92f, _ => Len(arc * 1.5f, v - 0.1f) - Min(half, 0.075f) }; if (kind == 2) d *= half * 0.7f; if (v < 0 || v > 0.22f) d = Max(d, 0.02f); if (d < 0) { k = Ink.Mix(Pal(c, l), c.Soft(x, y), 0.25f).Rich(1.2f).At(0.2f + 0.055f * Hash(l, 2, c.K)).Lift(-0.05f * v); float inner = Abs(d + 0.017f); lines = Min(lines, inner + 0.0015f); } lines = Min(lines, Abs(d)); lines = Min(lines, Abs(v) + (r0 > 0 ? 0 : 9)); if (Len(arc, v - 0.085f) < 0.011f) k = line; }
            return Ink.Mix(k, line, Step(0.0033f + w, 0.0018f, lines) * (0.9f - 0.35f * Step(0.9f, 2, r)));
        };
    }

    static Shade Braids(Canvas c)
    {
        float w = c.R(1, 104, 150), h = w * c.R(2, 0.62f, 0.78f), a = c.R(3) < 0.5f ? 0 : c.R(4, -0.6f, 0.6f); return (x, y) =>
        {
            var (u, v) = Turn(x, y, a); int i = (int)Floor(u / w); float s = (Frac(u / w) - 0.5f) * 2.16f; v += Hash(i, 1, c.K) * h; var best = c.Lo.At(0.14f).Lift(0.012f * Noise(u / 3, v / 40)); float over = -9; for (int side = 0; side < 2; side++) for (int n = -1; n <= 1; n++)
            {
                float m = side == 0 ? s : -s, t0 = v / h - side * 0.5f; int j = (int)Floor(t0) + n; float vy = (t0 - j - 0.5f) * h / w * 2, ax = 0.42f, dx = m + ax * 0.92f, ca = 0.80f, sa = 0.6f, p = dx * ca + vy * sa, q = vy * ca - dx * sa, bend = q - 0.22f * p * p + 0.03f, len = 0.94f, thick = 0.62f * Sqrt(Max(0, 1 - Pow(Abs(p) / len, 2.6f))); if (Abs(p) > len || Abs(bend) > thick) continue; float z = 0.5f * p + 0.06f; if (z < over) continue; over = z; float f = bend / Max(0.05f, thick), hair = Sin(f * 17 + 1.8f * Noise(p * 3, j * 2 + side, c.K)); best = Ink.Mix(Pal(c, Mod(j * 2 + side, 3) + i), c.Soft(x, y), 0.45f).At(0.258f).Lift(0.085f * (Sqrt(Max(0, 1 - f * f)) - 0.72f) + 0.013f * hair - 0.075f * Step(0.1f, -0.85f, p) - 0.03f * f);
            }
            return best;
        };
    }

    static Shade Moire(Canvas c)
    {
        float s = c.R(1, 13, 18), x1 = c.X * c.R(2, 0.2f, 0.5f), y1 = c.Y * c.R(3, 0.3f, 0.7f), x2 = x1 + c.X * c.R(4, 0.1f, 0.2f), y2 = y1 + c.Y * c.R(5, -0.14f, 0.14f), s2 = s * c.R(6, 0.97f, 1.03f); bool straight = c.R(7) < 0.35f; var ink = Ink.Mix(c.Hi, c.Accent, 0.4f); return (x, y) => { float d1 = straight ? x * 0.94f + y * 0.34f + 22 * Sin(y / 190) : Len(x - x1, y - y1), d2 = straight ? x * 0.96f + y * 0.28f - 22 * Sin(y / 150) : Len(x - x2, y - y2), a = Abs(Frac(d1 / s) - 0.5f) * s, b = Abs(Frac(d2 / s2) - 0.5f) * s2, w = s * 0.25f, m1 = Step(w - c.Px, w + c.Px, a), m2 = Step(w - c.Px, w + c.Px, b), beat = 0.5f + 0.5f * Cos((d1 / s - d2 / s2) * 2 * PI); var k = Ink.Mix(c.Base, c.Soft(x, y), 0.6f).Lift(-0.05f); return Ink.Mix(Ink.Mix(k, Ink.Mix(ink, c.T(1), 0.6f).At(0.265f), m1 * 0.8f), ink.At(0.32f + 0.03f * beat), m2 * (0.45f + 0.45f * beat)); };
    }

    static Shade BlockCity(Canvas c)
    {
        float s = c.R(1, 40, 56), hx = s * 0.866f, hy = s * 0.5f; int cols = (int)(c.X / hx) + 4, rows = (int)(c.Y / hy) + 40; float High(int p, int q) { float x = (p - q) * hx, y = (p + q) * hy; return s * (0.3f + 2.7f * c.Light(Math.Clamp(x, 0, c.X), Math.Clamp(y, 0, c.Y)) * (0.45f + 0.75f * Hash(p, q, c.K)) + (Hash(p, q, c.K + 1) > 0.95f ? 1.3f : 0)); } return (x, y) =>
        {
            int col = (int)Floor(x / hx); for (int n = (int)(y / hy) + 10; n >= (int)(y / hy) - 3; n--)
            {
                { int m = ((n - col) & 1) == 0 ? col : col + 1, p = (n + m) / 2, q = (n - m) / 2; float h = High(p, q), cx = m * hx, cy = (n + 1) * hy, dx = x - cx, dy = y - (cy - h); float roof = Abs(dx) / hx * hy + Abs(dy) - hy; Ink K() => Ink.Mix(c.Sharp(Math.Clamp(cx, 0, c.X), Math.Clamp(cy, 0, c.Y)), Pal(c, (int)(Hash(p, q, c.K + 2) * 40)), 0.3f).Rich(1.15f).At(0.215f + 0.02f * h / s); if (roof <= 0) return K().Lift(0.065f + 0.02f * Exp(roof / 1.2f)); float foot = cy + hy - Abs(dx) / hx * hy; if (dy > 0 && y < foot) { bool win = Frac((y + Abs(dx) / hx * hy) / 11) < 0.45f && Frac(dx / 9) < 0.5f && h > s; bool lit = win && Hash((int)Floor(dx / 9) + p * 9, (int)((y + Abs(dx) / hx * hy) / 11) + q * 5, c.K + 3) > 0.72f; return lit ? c.Accent.At(0.35f) : K().Lift((dx < 0 ? -0.02f : -0.075f) - (win ? 0.02f : 0)); } }
            }
            return c.Lo.At(0.14f);
        };
    }

    static Shade Globe(Canvas c)
    {
        float r = c.Y * c.R(1, 0.4f, 0.52f), cx = c.X * c.R(2, 0.4f, 0.74f), cy = c.Y * c.R(3, 0.46f, 0.6f), spin = c.R(4, 0, 6.28f), tilt = c.R(5, -0.5f, 0.5f); var p = new Plate(c); for (int i = 0; i < 9; i++) { float a = c.R(i * 4 + 10, 0, 6.28f), b = a + c.R(i * 4 + 11, 0.9f, 2.4f), q = c.R(i * 4 + 12, 0.3f, 0.95f), q2 = c.R(i * 4 + 13, 0.3f, 0.95f), x1 = cx + r * q * Cos(a), y1 = cy + r * q * Sin(a), x2 = cx + r * q2 * Cos(b), y2 = cy + r * q2 * Sin(b), mx = (x1 + x2) / 2, my = (y1 + y2) / 2, ux = mx - cx, uy = my - cy, ul = Len(ux, uy) + 1; mx += ux / ul * r * 0.5f; my += uy / ul * r * 0.5f; p.Curve(t => (x1 * (1 - t) * (1 - t) + 2 * mx * t * (1 - t) + x2 * t * t, y1 * (1 - t) * (1 - t) + 2 * my * t * (1 - t) + y2 * t * t), 40, 1, 0.9f); p.Line(x1, y1, x1, y1, 3.2f, 1, 3); p.Line(x2, y2, x2, y2, 3.2f, 1, 3); } var night = c.Lo.At(0.14f); var ink = Ink.Mix(c.Hi, c.T(1), 0.5f); return (x, y) =>
        {
            float dx = (x - cx) / r, dy = (y - cy) / r, d = Len(dx, dy); var k = Ink.Mix(night, c.T(1).At(0.26f), d > 1 ? 0.75f * Exp(-(d - 1) * r / 46) : 0.15f + 0.5f * Pow(d, 5)); if (d > 1) k = k.Lift(StarDust(c, x, y, 0.1f)); if (d < 1) { var (u, v) = Turn(dx, dy, tilt); float z = Sqrt(1 - d * d), lat = Asin(v), row = lat / PI * 64; int j = (int)Floor(row); float jl = (j + 0.5f) / 64 * PI; int many = Math.Max(3, (int)(128 * Cos(jl))); float lon = Atan2(u, z) + spin, col = lon / (2 * PI) * many; int i = (int)Floor(col); float il = (i + 0.5f) / many * 2 * PI, land = Clouds(Cos(il) * Cos(jl) * 1.5f + 5, Sin(jl) * 1.9f + Sin(il) * Cos(jl) * 1.5f, 4, c.K), px = (Frac(col) - 0.5f) / many * 2 * PI * Cos(jl) * r * z, py = (Frac(row) - 0.5f) / 64 * PI * r * Max(0.2f, Cos(lat) * 0 + Sqrt(Max(0.05f, 1 - v * v))); bool on = land > 0.05f; float dot = Len(px / Max(z, 0.25f) * Max(z, 0.25f), py) - (on ? r * 0.0165f : r * 0.006f); k = Ink.Mix(k, on ? Ink.Mix(ink, c.Accent, Step(0.3f, 0.5f, land)).At(0.345f) : ink.At(0.27f), In(c, dot) * (0.25f + 0.75f * Step(0, 0.5f, z))); } return Ink.Mix(k, c.Accent.Rich(1.2f).At(0.37f), Min(1, p[x, y]));
        };
    }

    static Shade WindMap(Canvas c)
    {
        var p = new Plate(c); float k = c.R(1, 250, 380); (float, float) V(float x, float y) { const float e = 6; float f(float a, float b) => Noise(a / k, b / k, c.K) + 0.4f * Noise(a / k * 2.3f, b / k * 2.3f, c.K + 1); return ((f(x, y + e) - f(x, y - e)) * k / e, -(f(x + e, y) - f(x - e, y)) * k / e); } int n = (int)(c.X * c.Y / 780); for (int i = 0; i < n; i++) { float x = c.X * Hash(i, 1, c.K), y = c.Y * Hash(i, 2, c.K); int len = 14 + (int)(26 * Hash(i, 3, c.K)); for (int j = 0; j < len; j++) { var (vx, vy) = V(x, y); float sp = Min(2.2f, Len(vx, vy)) * 3.6f, m = Len(vx, vy) + 0.01f, u = x + vx / m * (1.5f + sp), v = y + vy / m * (1.5f + sp); p.Line(x, y, u, v, 0.35f + 0.8f * j / len, 0.12f + 0.88f * j / len, 0, Math.Clamp((int)(sp * 1.2f), 0, 8)); (x, y) = (u, v); } } Ink slow = Ink.Mix(c.T(1), c.Hi, 0.3f), fast = c.Accent; return (x, y) => Ink.Mix(Ink.Mix(c.Base, c.Soft(x, y), 0.7f).At(0.155f), Ink.Mix(Ink.Mix(slow, c.Sharp(x, y), 0.4f), fast, p.Who(x, y) / 8f).Rich(1.2f).At(0.355f), p[x, y] * 0.92f);
    }

    static Shade Helix(Canvas c)
    {
        float a = c.R(1, 0.25f, 0.75f) * (c.R(2) < 0.5f ? 1 : -1), gap = c.Y * c.R(3, 0.55f, 0.7f), r = c.Y * 0.125f, wave = r * c.R(4, 3.6f, 4.6f); return (x, y) =>
        {
            var (u, v) = Turn(x - c.X / 2, y - c.Y / 2, a); int s = (int)Round(v / gap); v -= s * gap; u += s * 130; var k = Ink.Mix(c.Base, c.Soft(x, y), 0.6f).At(0.165f).Lift(0.5f * StarDust(c, x, y, 0.08f)); if (Abs(v) > r * 1.5f) return k; k = k.Lift(0.025f * Exp(-v * v / (r * r))); float t = u / wave * 2 * PI, rung = u / (wave / 11); int n = (int)Round(rung); float tn = n * 2 * PI / 11, y1 = r * Sin(tn), z1 = Cos(tn), ru = Abs(rung - n) * wave / 11; Ink a1 = Pal(c, n).Rich(1.2f), b1 = Pal(c, n + 2).Rich(1.2f);
            if (Abs(v) < Abs(y1)) { bool upper = v * Sign(y1) > 0; k = Ink.Mix(k, (upper ? a1 : b1).At(0.255f + 0.04f * (upper ? z1 : -z1) * Abs(v / Max(1, y1))), In(c, ru - 2.4f)); } void Strand(float sign) { float z = sign * Cos(t), at = sign * r * Sin(t), slope = r * Cos(t) * 2 * PI / wave, d = Abs(v - at) / Sqrt(1 + slope * slope), w = 6.5f + 2.6f * z; if (d < w + 1) k = Ink.Mix(k, Ink.Mix(sign > 0 ? c.Accent : c.T(1), c.Hi, 0.25f).At(0.275f + 0.055f * z).Lift(0.05f * (1 - d * d / (w * w)) - 0.035f), In(c, d - w)); } if (Cos(t) > 0) { Strand(-1); Strand(1); } else { Strand(1); Strand(-1); } foreach (int q in new[] { 1, -1 }) { float d = Len(ru, v - q * y1), w = 9 + 3 * q * z1; if (q * z1 > -0.3f && d < w + 1) k = Ink.Mix(k, (q > 0 ? a1 : b1).At(0.31f + 0.03f * q * z1).Lift(0.05f * (1 - d / w) - 0.02f), In(c, d - w)); } return k;
        };
    }

    static Shade Radar(Canvas c)
    {
        float cx = c.X * c.R(1, 0.4f, 0.68f), cy = c.Y * c.R(2, 0.45f, 0.55f), r = c.Y * 0.47f, at = c.R(3, 0, 6.28f); var ink = Ink.Mix(c.Accent, c.T(1), 0.3f).Rich(1.2f); var glass = Ink.Mix(c.Lo, ink, 0.25f); return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, d = Len(dx, dy) / r, a = Atan2(dy, dx); var k = c.Lo.At(0.145f).Lift(d > 1.09f ? 0.012f * Noise(x / 2, y / 2) : 0); float gx = Min(Frac(x / 48), Frac(y / 48)) * 48; if (d > 1.09f) return gx < 1 ? k.Lift(0.022f) : k; if (d > 1) { float deg = a * 180 / PI, t5 = Abs(deg / 5 - Round(deg / 5)) * 5 * PI / 180 * d * r, big = Mod((int)Round(deg / 5), 6) == 0 ? 0.075f : 0.035f; return Ink.Mix(k.Lift(0.012f), ink.At(0.33f), d < 1 + big ? Step(1.5f, 0.6f, t5) : 0); }
            float s = (at - a) / (2 * PI); s -= Floor(s); float sweep = Exp(-s * 5.5f); k = Ink.Mix(glass.At(0.16f), ink.At(0.3f), 0.72f * sweep); float ring = Abs(d * 5 - Round(d * 5)) / 5 * r, cross = Min(Abs(dx), Abs(dy)), diag = Abs(Abs(dx) - Abs(dy)) * 0.7f; k = Ink.Mix(k, ink.At(0.32f), 0.6f * Max(Step(1.4f, 0.5f, ring), Max(Step(1.3f, 0.5f, cross), 0.35f * Step(1.2f, 0.5f, diag)))); for (int i = 0; i < 11; i++) { float ba = at - Pow(Hash(i, 1, c.K), 1.4f) * 5, bd = r * (0.15f + 0.78f * Hash(i, 2, c.K)), age = (at - ba) / (2 * PI), q = Len(dx - Cos(ba) * bd, dy - Sin(ba) * bd), size = 3 + 5 * Hash(i, 3, c.K); k = Ink.Mix(k, Ink.Mix(ink, c.Hi, 0.5f).At(0.38f), Exp(-age * 2.6f) * Math.Clamp(1.25f * Exp(-q * q / (size * size)) + 0.25f * Exp(-q / 13), 0, 1)); } float land = Clouds(x / 190, y / 190, 5, c.K); if (land > 0.1f) k = k.Lift(0.022f + 0.035f * sweep + (land < 0.115f ? 0.04f : 0)); return Ink.Mix(k, ink.At(0.37f), Step(0.006f, 0, s) * 0.9f).Lift(-0.04f * Pow(d, 9));
        };
    }

    static Shade Orbits(Canvas c)
    {
        float cx = c.X * c.R(1, 0.3f, 0.7f), cy = c.Y * c.R(2, 0.4f, 0.6f), tilt = c.R(3, -0.5f, 0.5f), flat = c.R(4, 0.32f, 0.52f), sun = c.Y * c.R(5, 0.055f, 0.085f); var ring = Enumerable.Range(0, 9).Select(i => (r: sun * 2 + c.X * 0.075f * (i + 0.6f) * (1 + 0.035f * i), a: c.R(i * 3 + 10, 0, 6.28f), size: c.Y * (0.012f + 0.034f * c.R(i * 3 + 11)), ink: Pal(c, i + 1).Rich(1.25f).At(0.31f), rings: c.R(i * 3 + 12) > 0.75f)).ToArray(); var night = c.Lo.At(0.135f); return (x, y) =>
        {
            float dx = x - cx, dy = y - cy, d = Len(dx, dy); var (u, v) = Turn(dx, dy, tilt); var k = Ink.Mix(night, c.T(1).At(0.22f), 0.7f * Exp(-d / 420)).Lift(StarDust(c, x, y)); float q = Len(u, v / flat); foreach (var (r, a, size, ink, rings) in ring) { float g = Abs(q - r) * (Len(u, v / flat / flat) > 0 ? q / Len(u, v / (flat * flat)) : 1), arc = Atan2(v / flat, u) - a; arc = arc / (2 * PI); arc -= Floor(arc); if (g < 2) k = Ink.Mix(k, Ink.Mix(c.Hi, ink, 0.5f).At(0.31f), Step(1.2f, 0.4f, g) * (0.28f + 0.6f * Pow(arc, 3))); } k = Ink.Mix(k, c.Accent.At(0.33f), 0.75f * Exp(-Max(0, d - sun) / (sun * 0.7f))); k = Ink.Mix(k, Ink.Mix(c.Accent, c.Hi, 0.4f).At(0.385f).Lift(0.02f * Noise(x / 11, y / 11, c.K)), In(c, d - sun));
            foreach (var (r, a, size, ink, rings) in ring) { var (px, py) = Turn(Cos(a) * r, Sin(a) * r * flat, -tilt); float ex = dx - px, ey = dy - py, e = Len(ex, ey); if (e > size * 2.4f) continue; float lx = -px, ly = -py, ll = Len(lx, ly) + 1, light = (ex * lx + ey * ly) / (ll * size); if (rings) { var (ru, rv) = Turn(ex, ey, tilt + 0.3f); float rr = Len(ru, rv / 0.28f) / size; if (rr is > 1.35f and < 2.1f && (rv > 0 || e > size)) k = Ink.Mix(k, ink.Lift(-0.03f), 0.8f); } if (e < size + 1) k = Ink.Mix(k, Ink.Mix(night, ink.Lift(0.02f * Sin((ex * 0.3f + ey) / size * 7)), Step(-0.75f, 0.55f, light)), In(c, e - size)); } return k;
        };
    }

    static Shade Meteors(Canvas c)
    {
        var p = new Plate(c); float rx = c.X * c.R(1, 0.5f, 0.95f), ry = -c.Y * c.R(2, 0.15f, 0.4f); for (int i = 0; i < 30; i++) { float a = c.R(i * 4 + 10, 0.35f, 2.8f), d = c.X * c.R(i * 4 + 11, 0.28f, 0.95f), l = d * c.R(i * 4 + 12, 0.1f, 0.34f), k = 0.35f + 0.65f * c.R(i * 4 + 13); for (int j = 0; j < 12; j++) { float t = j / 12f, t2 = (j + 1) / 12f; p.Line(rx + Cos(a) * (d + l * t), ry + Sin(a) * (d + l * t), rx + Cos(a) * (d + l * t2), ry + Sin(a) * (d + l * t2), 0.4f + 2 * t * k, k * t2, 0.6f + 2.6f * t * k); } p.Line(rx + Cos(a) * (d + l), ry + Sin(a) * (d + l), rx + Cos(a) * (d + l), ry + Sin(a) * (d + l), 2.6f * k, k, 7); } var night = c.Lo.At(0.135f); var light = Ink.Mix(c.Hi, c.Accent, 0.35f).At(0.385f); return (x, y) => { float n = Clouds(x / 260 + y / 520, y / 200, 5, c.K), h1 = Hills(c, x, 1, 0.8f, 70), h2 = Hills(c, x, 3, 0.9f, 46); var k = Ink.Mix(night, c.T(1).At(0.245f), Math.Clamp(0.3f + 0.7f * n + 0.35f * y / c.Y, 0, 1)); k = Ink.Mix(k, c.Accent.At(0.27f), 0.4f * Exp(-Abs(y - c.Y * 0.82f) / 90)).Lift(StarDust(c, x, y, 0.22f)); k = Ink.Mix(k, light, Min(1, p[x, y])); k = Ink.Mix(k, night.At(0.155f), Step(-1, 1, y - h1)); return Ink.Mix(k, night.At(0.128f), Step(-1, 1, y - h2 - 5 * Abs(Noise(x / 4, 1)))); };
    }

    static Shade BlackHole(Canvas c)
    {
        float r = c.Y * c.R(1, 0.13f, 0.18f), cx = c.X * c.R(2, 0.36f, 0.72f), cy = c.Y * c.R(3, 0.42f, 0.58f), tilt = c.R(4, -0.35f, 0.35f); var night = c.Lo.At(0.128f); var hot = Ink.Mix(c.Accent, c.Hi, 0.45f).At(0.385f); var warm = c.Accent.Rich(1.4f).At(0.3f); var cool = Ink.Mix(c.T(1), c.Accent, 0.4f).Rich(1.3f).At(0.22f); return (x, y) =>
        {
            var (u, v) = Turn(x - cx, y - cy, tilt); float d = Len(u, v) / r, bend = 1 + 0.55f / Max(1, d * d); var k = night.Lift(StarDust(c, cx + (x - cx) / bend, cy + (y - cy) / bend, 0.2f)); float Glow(float q, float ang) { if (q < 1.25f) return 0; float n = 0.62f + 0.5f * Noise(q * 7 + 0.4f * ang, ang * 0.8f, c.K) + 0.32f * Noise(q * 19, ang * 1.5f, c.K + 1); return Math.Clamp(n * Exp(-(q - 1.3f) * 0.62f) * Step(1.25f, 1.55f, q) * 1.25f, 0, 1.2f); } void Add(float g) { k = Ink.Mix(k, cool, Math.Clamp(g * 1.5f, 0, 0.9f)); k = Ink.Mix(k, warm, Math.Clamp(g * 1.6f - 0.35f, 0, 0.95f)); k = Ink.Mix(k, hot, Math.Clamp(g * 1.7f - 0.85f, 0, 0.95f)); }
            float beam = 1 + 0.35f * Math.Clamp(-u / (r * 3), -1, 1); float halo = d > 1 ? Exp(-Pow((d - 1.42f) / 0.24f, 2)) * (0.72f + 0.3f * Noise(d * 9, Atan2(v, u) * 2, c.K + 2)) * (v < 0 ? 1 : 0.62f) : 0; Add(halo * beam); if (d is > 1 and < 1.09f) k = Ink.Mix(k, hot, 0.85f * Step(1.09f, 1.03f, d)); if (d < 1) k = night.At(0.125f); float fv = v / 0.13f, q2 = Len(u, fv) / r, a2 = Atan2(fv, u); if (v > -r * 0.02f || d > 1) Add(Glow(q2, a2) * beam * (v > 0 || d > 1.0f ? 1 : 0)); return k;
        };
    }

    static Shade InkBlot(Canvas c)
    {
        float cx = c.X * c.R(1, 0.44f, 0.6f), p = c.R(2, 0, 60); var paper = Ink.Mix(c.Base, c.Soft(c.X / 2, c.Y / 2), 0.4f); bool light = paper.L < 0.245f; paper = paper.At(light ? 0.165f : 0.305f); Ink one = light ? Ink.Mix(c.Hi, c.T(1), 0.4f).At(0.325f) : c.Lo.At(0.14f), two = c.Accent.Rich(1.2f).At(light ? 0.29f : 0.215f); return (x, y) => { float u = Abs(x - cx), v = y - c.Y / 2, wx = 34 * Clouds(u / 70 + p, v / 70, 4, c.K), wy = 34 * Clouds(u / 70, v / 70 + p, 4, c.K + 4), fall = 0.55f - 0.95f * Pow(u / (c.X * 0.34f), 2) - 0.9f * Pow(Abs(v) / (c.Y * 0.48f), 2.4f), f = Noise((u + wx) / 118 + p, (v + wy) / 118, c.K + 8) + 0.42f * Noise((u + wx) / 44 + p, (v + wy) / 44, c.K + 9) + fall * 0.75f, g = Noise((u + wy) / 96 + p + 20, (v + wx) / 96, c.K + 10) + fall * 0.55f - 0.22f; var k = paper.Lift(0.009f * Noise(x / 2.5f, y / 2.5f) + 0.012f * Clouds(x / 200, y / 200, 3, c.K)); float a = Step(0.18f, 0.2f, f), bleed = Step(0.02f, 0.2f, f) * 0.32f; k = Ink.Mix(k, one, Max(a * (0.72f + 0.28f * Step(0.42f, 0.2f, f)), bleed)); return Ink.Mix(k, two, Step(0.24f, 0.262f, g) * 0.9f); };
    }
}
