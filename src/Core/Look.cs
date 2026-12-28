using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Tonearm.Core;

/// <summary>What a cover seems to be made of.</summary>
public enum Kind { Soft, Solid, Rough, Glass, Blocks }

/// <summary>
/// What there is to know about a cover before dressing the app in it: its colours and where they sit, its grain, and how
/// it is put together. Colours are already brought into a narrow range of dark tones, so text stays readable on any cover.
/// </summary>
public sealed class Look
{
    public Kind Kind { get; private set; }
    /// <summary>The design worn for this cover; chosen by <see cref="Designs"/>.</summary>
    public Design Design { get; set; } = Designs.Solid;
    /// <summary>The room's overall colour, already dark (OKLCH).</summary>
    public (double L, double C, double H) Room { get; private set; }
    public (double H, double C) Accent { get; private set; }
    public Measures Measured { get; private set; }
    public Traits Traits { get; private set; }
    /// <summary>The cover's main colours as the room wears them, most common first.</summary>
    public Ink[] Tones { get; private set; } = [];
    /// <summary>A number that is always the same for the same cover: decides angles, positions and sizes.</summary>
    public uint Seed { get; private set; }

    internal float[][] Soft = [], Sharp = [], Cut = []; internal Ink[] CutInks = []; internal float[] Light = [];
    /// <summary>The cover's own grain as a seamless tile of brightness offsets, or null when it has none worth showing.</summary>
    internal float[]? Grain;

    /// <summary>
    /// Grain: brightness noise of the calmer parts. Uneven: how much that noise differs across the picture (paper is even, photos are not).
    /// Flat/Busy: share of the picture without/with fine detail. One: share of the main colour; Same: share that has its very hue, light or shaded.
    /// Spread: how much broad colour and light vary. Hard: share of colour borders that are edges rather than blends.
    /// </summary>
    public readonly record struct Measures(double Grain, double Uneven, double Flat, double Busy, double One, double Same, double Spread, double Fit, double Hard, int Colours, (int x, int y, int w, int h) Art);

    internal const int GW = 96, GH = 60, LW = 240, LH = 150;

    /// <summary>One plain colour, for when nothing plays or textures are switched off.</summary>
    public static Look Plain(double hue, double chroma)
    {
        double c = chroma <= 0 ? 0.008 : 0.034 * Math.Clamp(chroma / 0.09, 0.6, 1.25);
        return new() { Kind = Kind.Solid, Room = (0.235, c, hue), Accent = (hue, chroma), Tones = [Ink.Of(0.235, c, hue)] };
    }
    public Look ColourOnly() => Plain(Accent.H, Accent.C);

    public static Look From(BitmapSource img)
    {
        var p = new Pixels(img); var art = p.Art(); var g = new Grid(p, art);
        var pal = g.Palette(6).OrderByDescending(c => c.share).ToList();
        var (grain, uneven, flat, busy, calm) = p.Texture(art);
        // colours close to the main one count as the main one
        var main = pal[0]; double one = pal.Where(c => Dist(c.L, c.a, c.b, main.L, main.a, main.b) < 0.10).Sum(c => c.share);
        double spread = g.Spread(), fit = g.Misfit(pal), hard = g.Hardness(pal), same = g.Same(main.L, main.a, main.b); int colours = pal.Count(c => c.share > 0.07);

        bool textured = grain > 0.009 && uneven < 2.6, plain = textured ? one > 0.62 && spread < 0.13 : flat > 0.45 && ((one > 0.7 && spread < 0.085) || same > 0.74);
        var kind = plain ? (textured ? Kind.Rough : Kind.Solid)
            : textured && grain > 0.013 ? Kind.Rough
            : (flat > 0.45 && hard > 0.6 && fit < 0.05 && grain < 0.0012 && colours >= 2) || (hard > 0.74 && one < 0.4 && colours >= 4 && uneven > 3) ? Kind.Blocks
            : grain < 0.0065 && spread > 0.045 && hard < 0.66 && busy < 0.42 ? Kind.Glass
            : Kind.Soft;

        var look = new Look { Kind = kind, Measured = new(grain, uneven, flat, busy, one, same, spread, fit, hard, colours, art), Accent = p.Vivid(art) };
        // blending evens colours out, so give back some of the cover's range: its lightest areas reach the room's lightest tone
        var soft = g.Blur(5.5); double high = soft[0].Order().ElementAt((int)(GW * GH * 0.97)), lift = plain ? 1 : Math.Min(1.7, 0.92 / Math.Max(0.1, high));
        look.Soft = Tone(soft, lift, 1.3); look.Sharp = Tone(g.Blur(1.6), lift, 1.2); look.Light = p.LightMap(art);
        var (ml, ma, mb) = plain ? Dark(main.L, main.a, main.b) : (look.Soft[0].Average(), look.Soft[1].Average(), look.Soft[2].Average());
        double hue = Math.Atan2(mb, ma) * 180 / Math.PI; look.Room = (ml, Math.Sqrt(ma * ma + mb * mb), hue < 0 ? hue + 360 : hue);
        look.Tones = [.. pal.Select(c => { var (l, a, b) = Dark(c.L, c.a, c.b); return new Ink(l, a, b); })];
        if (plain) { var f = new Ink(ml, ma, mb); look.Tones = [f, .. look.Tones.Skip(1).Where(t => Math.Abs(t.L - f.L) + 3 * MathF.Sqrt((t.A - f.A) * (t.A - f.A) + (t.B - f.B) * (t.B - f.B)) < 0.2f)]; } // stays one colour, in shades
        look.Cut = g.Membership(pal, 2.6); look.CutInks = [.. pal.Select(c => { var (l, a, b) = Dark(c.L * (plain ? 1 : Math.Min(lift, 1.25)), c.a, c.b); return new Ink(l, a, b); })];
        if (grain > 0.006 && uneven < 5) look.Grain = p.Weave(calm);
        look.Seed = g.Hash(); look.Traits = g.Traits(look, plain);
        return look;
    }

    static double Dist(double l, double a, double b, double l2, double a2, double b2) => Math.Sqrt((l - l2) * (l - l2) + 3 * ((a - a2) * (a - a2) + (b - b2) * (b - b2)));

    /// <summary>A cover colour as the room wears it: same hue, most of its strength, always dark enough to read on.</summary>
    static (float L, float A, float B) Dark(double L, double a, double b)
    {
        L = Math.Clamp(L, 0, 1); double c = Math.Sqrt(a * a + b * b), t = L * L * (3 - 2 * L), l = 0.150 + 0.190 * (0.35 * L + 0.65 * t), c2 = Math.Min(c * 0.85 * Math.Clamp(L / 0.25, 0, 1), 0.125), k = c > 1e-6 ? c2 / c : 0;
        return ((float)l, (float)(a * k), (float)(b * k));
    }
    static float[][] Tone(float[][] f, double lift, double rich)
    {
        float[][] o = [new float[GW * GH], new float[GW * GH], new float[GW * GH]];
        for (int i = 0; i < GW * GH; i++) (o[0][i], o[1][i], o[2][i]) = Dark(f[0][i] * lift, f[1][i] * rich, f[2][i] * rich);
        return o;
    }

    /// <summary>The cover averaged down to a small map of colours, without its bars.</summary>
    sealed class Grid
    {
        readonly float[][] v = [new float[GW * GH], new float[GW * GH], new float[GW * GH]];
        public Grid(Pixels p, (int x, int y, int w, int h) r)
        {
            for (int y = 0; y < GH; y++) for (int x = 0; x < GW; x++)
            {
                int x0 = r.x + x * r.w / GW, x1 = Math.Max(x0 + 1, r.x + (x + 1) * r.w / GW), y0 = r.y + y * r.h / GH, y1 = Math.Max(y0 + 1, r.y + (y + 1) * r.h / GH); double l = 0, a = 0, b = 0;
                for (int j = y0; j < y1; j++) for (int i = x0; i < x1; i++) { int k = j * p.W + i; l += p.L[k]; a += p.A[k]; b += p.B[k]; }
                int n = (x1 - x0) * (y1 - y0), o = y * GW + x; (v[0][o], v[1][o], v[2][o]) = ((float)(l / n), (float)(a / n), (float)(b / n));
            }
            WithoutCaptions();
        }

        /// <summary>Titles printed over the picture are not part of it: small near-white areas are filled in from their surroundings.</summary>
        void WithoutCaptions()
        {
            var white = new bool[GW * GH]; int n = 0;
            for (int i = 0; i < white.Length; i++) if (v[0][i] > 0.74 && v[1][i] * v[1][i] + v[2][i] * v[2][i] < 0.0036) { white[i] = true; n++; }
            if (n == 0 || n > white.Length * 0.24) return;
            var keep = new float[white.Length];
            for (int y = 0; y < GH; y++) for (int x = 0; x < GW; x++)
            {
                bool near = false; for (int j = Math.Max(0, y - 1); j <= Math.Min(GH - 1, y + 1); j++) for (int i = Math.Max(0, x - 1); i <= Math.Min(GW - 1, x + 1); i++) near |= white[j * GW + i];
                keep[y * GW + x] = near ? 0 : 1;
            }
            if (keep.Average() < 0.4) return;
            foreach (double sigma in new[] { 2.5, 6, 14 })
            {
                var w = Soften(keep, sigma); var fill = new float[3][]; for (int c = 0; c < 3; c++) { var m = new float[keep.Length]; for (int i = 0; i < m.Length; i++) m[i] = v[c][i] * keep[i]; fill[c] = Soften(m, sigma); }
                for (int i = 0; i < keep.Length; i++) if (keep[i] == 0 && w[i] > 0.12) { for (int c = 0; c < 3; c++) v[c][i] = fill[c][i] / w[i]; keep[i] = 1; }
            }
        }

        /// <summary>Of the places where one palette colour meets another, the share where they meet at an edge instead of blending.</summary>
        public double Hardness(List<(double L, double a, double b, double share)> pal)
        {
            var of = new int[GW * GH]; for (int i = 0; i < of.Length; i++) { double bd = double.MaxValue; for (int j = 0; j < pal.Count; j++) { double d = Dist(v[0][i], v[1][i], v[2][i], pal[j].L, pal[j].a, pal[j].b); if (d < bd) (bd, of[i]) = (d, j); } }
            int all = 0, hard = 0;
            void Pair(int i, int k, int far) { if (of[i] == of[k]) return; all++; if (Dist(v[0][i], v[1][i], v[2][i], v[0][far], v[1][far], v[2][far]) > 0.11) hard++; }
            for (int y = 0; y < GH - 2; y++) for (int x = 0; x < GW - 2; x++) { int i = y * GW + x; Pair(i, i + 1, i + 2); Pair(i, i + GW, i + 2 * GW); }
            return all < 20 ? 0 : (double)hard / all;
        }

        public List<(double L, double a, double b, double share)> Palette(int k)
        {
            int n = GW * GH; var c = new List<(double L, double a, double b)> { (v[0].Average(), v[1].Average(), v[2].Average()) }; var near = new double[n]; Array.Fill(near, double.MaxValue); var of = new int[n];
            while (c.Count < k)
            {
                var (l, a, b) = c[^1]; for (int i = 0; i < n; i++) near[i] = Math.Min(near[i], Dist(v[0][i], v[1][i], v[2][i], l, a, b));
                int far = 0; for (int i = 1; i < n; i++) if (near[i] > near[far]) far = i;
                if (near[far] < 0.05) break; c.Add((v[0][far], v[1][far], v[2][far]));
            }
            var count = new int[c.Count];
            for (int turn = 0; turn < 10; turn++)
            {
                var sum = new double[c.Count, 3]; Array.Clear(count);
                for (int i = 0; i < n; i++)
                {
                    int best = 0; double bd = double.MaxValue; for (int j = 0; j < c.Count; j++) { double d = Dist(v[0][i], v[1][i], v[2][i], c[j].L, c[j].a, c[j].b); if (d < bd) (bd, best) = (d, j); }
                    of[i] = best; count[best]++; for (int q = 0; q < 3; q++) sum[best, q] += v[q][i];
                }
                for (int j = 0; j < c.Count; j++) if (count[j] > 0) c[j] = (sum[j, 0] / count[j], sum[j, 1] / count[j], sum[j, 2] / count[j]);
            }
            var pal = c.Select((x, j) => (x.L, x.a, x.b, (double)count[j] / n)).Where(x => x.Item4 > 0.025).ToList();
            return pal;
        }

        /// <summary>How far cells are from their nearest palette colour: small for posters and cut paper, larger for photos.</summary>
        public double Misfit(List<(double L, double a, double b, double share)> pal) { double s = 0; for (int i = 0; i < GW * GH; i++) s += pal.Min(c => Dist(v[0][i], v[1][i], v[2][i], c.L, c.a, c.b)); return s / (GW * GH); }

        /// <summary>Share of the picture in one hue: a flat sleeve stays one colour even with a shadow over it.</summary>
        public double Same(double L, double a, double b)
        {
            int n = 0; for (int i = 0; i < GW * GH; i++) { double k = Math.Clamp(v[0][i] / Math.Max(L, 0.05), 0.75, 1.25), da = v[1][i] - a * k, db = v[2][i] - b * k; if (Math.Sqrt(da * da + db * db) < 0.035 && Math.Abs(v[0][i] - L) < 0.13) n++; }
            return (double)n / (GW * GH);
        }

        public uint Hash() { uint h = 2166136261; for (int i = 0; i < GW * GH; i += 7) for (int c = 0; c < 3; c++) h = (h ^ (uint)(int)MathF.Round(v[c][i] * 40)) * 16777619; h ^= h >> 15; h *= 2246822519; return h ^ h >> 13; }

        /// <summary>Broad character of the picture, each from 0 to 1, plus the direction its outlines mostly run in.</summary>
        public Traits Traits(Look k, bool plain)
        {
            int n = GW * GH; double light = v[0].Average(), chroma = 0, warm = 0, spark = 0, xx = 0, yy = 0, xy = 0; var near = Soften(v[0], 3);
            for (int y = 1; y < GH - 1; y++) for (int x = 1; x < GW - 1; x++)
            {
                int i = y * GW + x; double c = Math.Sqrt(v[1][i] * v[1][i] + v[2][i] * v[2][i]) * Math.Clamp(v[0][i] / 0.25, 0, 1); chroma += c; warm += v[1][i] * 0.5 + v[2][i];
                if (v[0][i] > near[i] + 0.16 && near[i] < 0.5) spark++;
                double dx = v[0][i + 1] - v[0][i - 1], dy = v[0][i + GW] - v[0][i - GW]; xx += dx * dx; yy += dy * dy; xy += dx * dy;
            }
            double lean = 0.5 * Math.Atan2(2 * xy, xx - yy) + Math.PI / 2, agree = Math.Sqrt((xx - yy) * (xx - yy) + 4 * xy * xy) / (xx + yy + 1e-6);
            static double U(double t) => Math.Clamp(t, 0, 1);
            return new(U(1.25 - light * 2.4), U((light - 0.55) * 2.8), U(chroma / n / 0.13), U(1 - chroma / n / 0.03), U(0.5 + warm / n * 6), U(spark / n * 14), U(pal(k)), (float)(agree > 0.12 ? lean : 0), (float)agree);
            static double pal(Look k) => (k.Measured.Colours - 1) / 4.0;
        }

        public double Spread()
        {
            var b = Blur(5); double s = 0; for (int c = 0; c < 3; c++) { double m = b[c].Average(); s += (c == 0 ? 1 : 3) * b[c].Average(x => (x - m) * (x - m)); }
            return Math.Sqrt(s);
        }

        public float[][] Blur(double sigma) => [.. v.Select(m => Soften(m, sigma))];
        public float[][] Membership(List<(double L, double a, double b, double share)> pal, double sigma)
        {
            var maps = pal.Select(_ => new float[GW * GH]).ToArray();
            for (int i = 0; i < GW * GH; i++) { int best = 0; double bd = double.MaxValue; for (int j = 0; j < pal.Count; j++) { double d = Dist(v[0][i], v[1][i], v[2][i], pal[j].L, pal[j].a, pal[j].b); if (d < bd) (bd, best) = (d, j); } maps[best][i] = 1; }
            return [.. maps.Select(m => Soften(m, sigma))];
        }

        static float[] Soften(float[] m, double sigma)
        {
            int r = (int)Math.Ceiling(sigma * 2.6); var k = new double[2 * r + 1]; for (int i = -r; i <= r; i++) k[i + r] = Math.Exp(-i * i / (2 * sigma * sigma)); double sum = k.Sum();
            var t = new float[m.Length]; var o = new float[m.Length];
            for (int y = 0; y < GH; y++) for (int x = 0; x < GW; x++) { double s = 0; for (int i = -r; i <= r; i++) s += k[i + r] * m[y * GW + Mirror(x + i, GW)]; t[y * GW + x] = (float)(s / sum); }
            for (int y = 0; y < GH; y++) for (int x = 0; x < GW; x++) { double s = 0; for (int i = -r; i <= r; i++) s += k[i + r] * t[Mirror(y + i, GH) * GW + x]; o[y * GW + x] = (float)(s / sum); }
            return o;
            static int Mirror(int i, int n) { while (i < 0 || i >= n) i = i < 0 ? -i - 1 : 2 * n - 1 - i; return i; }
        }
    }

    sealed class Pixels
    {
        public readonly int W, H; public readonly float[] L, A, B; readonly float[] luma;
        static readonly float[] lin = [.. Enumerable.Range(0, 256).Select(v => { double c = v / 255.0; return (float)(c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4)); })];

        public Pixels(BitmapSource img)
        {
            var c = new FormatConvertedBitmap(img, PixelFormats.Bgra32, null, 0); W = c.PixelWidth; H = c.PixelHeight; var px = new byte[W * H * 4]; c.CopyPixels(px, W * 4, 0);
            L = new float[W * H]; A = new float[W * H]; B = new float[W * H]; luma = new float[W * H];
            Parallel.For(0, H, y =>
            {
                for (int i = y * W; i < (y + 1) * W; i++)
                {
                    float al = px[i * 4 + 3] / 255f, r = lin[px[i * 4 + 2]] * al, g = lin[px[i * 4 + 1]] * al, b = lin[px[i * 4]] * al;
                    float l = MathF.Cbrt(0.4122214708f * r + 0.5363325363f * g + 0.0514459929f * b), m = MathF.Cbrt(0.2119034982f * r + 0.6806995451f * g + 0.1073969566f * b), s = MathF.Cbrt(0.0883024619f * r + 0.2817188376f * g + 0.6299787005f * b);
                    L[i] = 0.2104542553f * l + 0.7936177850f * m - 0.0040720468f * s; A[i] = 1.9779984951f * l - 2.4285922050f * m + 0.4505937099f * s; B[i] = 0.0259040371f * l + 0.7827717662f * m - 0.8086757660f * s;
                    luma[i] = (0.299f * px[i * 4 + 2] + 0.587f * px[i * 4 + 1] + 0.114f * px[i * 4]) / 255f * al;
                }
            });
        }

        /// <summary>The picture itself, without the bars video thumbnails put around it. Only matching bars on opposite sides count.</summary>
        public (int x, int y, int w, int h) Art()
        {
            int x0 = 0, x1 = W, y0 = 0, y1 = H;
            for (int turn = 0; turn < 2; turn++)
            {
                var (t, b) = Bars(H, i => Line(true, i, x0, x1), true, y0, y1); y0 += t; y1 -= b;
                var (l, r) = Bars(W, i => Line(false, i, y0, y1), false, x0, x1);
                double aspect = (double)(x1 - x0 - l - r) / (y1 - y0);
                if (l > 0 && (Line(false, x0, y0, y1).m0 < 0.16 || aspect is > 0.8 and < 1.25)) { x0 += l; x1 -= r; }
            }
            int ix = (x1 - x0) / 60, iy = (y1 - y0) / 60; return (x0 + ix, y0 + iy, x1 - x0 - 2 * ix, y1 - y0 - 2 * iy);
        }

        static (int, int) Bars(int n, Func<int, (double m0, double m1, double m2, double pure)> line, bool blackOnly, int from, int to)
        {
            int size = to - from, max = (int)(size * 0.4); var a = line(from); var z = line(to - 1);
            if (a.pure < 0.8 || z.pure < 0.8 || Dist(a.m0, a.m1, a.m2, z.m0, z.m1, z.m2) > 0.08 || (blackOnly && a.m0 > 0.16)) return (0, 0);
            int Run(int start, int step) { int k = 0; while (k < max) { var c = line(start + k * step); if (c.pure < 0.78 || Dist(a.m0, a.m1, a.m2, c.m0, c.m1, c.m2) > 0.07) break; k++; } return k; }
            int p = Run(from, 1), q = Run(to - 1, -1); return p < size * 0.02 || p >= max || q >= max || Math.Abs(p - q) > size * 0.04 ? (0, 0) : (p, q);
        }

        /// <summary>Median colour of a row or column, and the share of it that has that colour.</summary>
        (double m0, double m1, double m2, double pure) Line(bool row, int at, int from, int to)
        {
            int n = to - from, step = Math.Max(1, n / 90); var l = new List<float>(); var a = new List<float>(); var b = new List<float>();
            for (int i = from; i < to; i += step) { int k = row ? at * W + i : i * W + at; l.Add(L[k]); a.Add(A[k]); b.Add(B[k]); }
            double Mid(List<float> v) { var s = v.Order().ToList(); return s[s.Count / 2]; }
            double ml = Mid(l), ma = Mid(a), mb = Mid(b); int ok = 0; for (int i = 0; i < l.Count; i++) if (Dist(l[i], a[i], b[i], ml, ma, mb) < (ml < 0.16 ? 0.14 : 0.07)) ok++;
            return (ml, ma, mb, (double)ok / l.Count);
        }

        float[] Residual((int x, int y, int w, int h) r, int radius)
        {
            var sum = new double[(r.w + 1) * (r.h + 1)]; int s = r.w + 1; var o = new float[r.w * r.h];
            for (int y = 0; y < r.h; y++) { double run = 0; for (int x = 0; x < r.w; x++) { run += luma[(r.y + y) * W + r.x + x]; sum[(y + 1) * s + x + 1] = sum[y * s + x + 1] + run; } }
            for (int y = 0; y < r.h; y++) for (int x = 0; x < r.w; x++)
            {
                int x0 = Math.Max(0, x - radius), x1 = Math.Min(r.w, x + radius + 1), y0 = Math.Max(0, y - radius), y1 = Math.Min(r.h, y + radius + 1);
                o[y * r.w + x] = luma[(r.y + y) * W + r.x + x] - (float)((sum[y1 * s + x1] - sum[y0 * s + x1] - sum[y1 * s + x0] + sum[y0 * s + x0]) / ((x1 - x0) * (y1 - y0)));
            }
            return o;
        }

        /// <summary>Fine-detail statistics, and the 64 px patch that shows the surface best: even texture, no outlines.</summary>
        public (double grain, double uneven, double flat, double busy, (int x, int y) calm) Texture((int x, int y, int w, int h) r)
        {
            const int S = 16; var d = Residual(r, 3); int bw = r.w / S, bh = r.h / S; if (bw < 4 || bh < 4) return (0, 9, 0, 0, (r.x, r.y));
            var sd = new double[bw * bh];
            for (int y = 0; y < bh; y++) for (int x = 0; x < bw; x++) { double s = 0; for (int j = 0; j < S; j++) for (int i = 0; i < S; i++) { double v = d[(y * S + j) * r.w + x * S + i]; s += v * v; } sd[y * bw + x] = Math.Sqrt(s / (S * S)); }
            var sorted = sd.Order().ToArray(); double grain = sorted[(int)(sorted.Length * 0.3)];
            double best = double.MaxValue; (int, int) calm = (r.x, r.y);
            for (int y = 0; y + 4 <= bh; y++) for (int x = 0; x + 4 <= bw; x++)
            {
                double m = 0, q = 0; for (int j = 0; j < 4; j++) for (int i = 0; i < 4; i++) { double v = sd[(y + j) * bw + x + i]; m += v; q += v * v; }
                m /= 16; double uneven = Math.Sqrt(Math.Max(0, q / 16 - m * m)) / (m + 0.002); if (m < grain * 0.8) uneven += 1; if (m > grain * 3) uneven += 0.5;
                if (uneven < best) { best = uneven; calm = (r.x + x * S, r.y + y * S); }
            }
            return (grain, sorted[(int)(sorted.Length * 0.75)] / (grain + 0.001), sd.Count(v => v < 0.008) / (double)sd.Length, sd.Count(v => v > 0.032) / (double)sd.Length, calm);
        }

        /// <summary>Light and dark of the picture in some detail, filling a wide frame without stretching; the full range runs from 0 to 1.</summary>
        public float[] LightMap((int x, int y, int w, int h) r)
        {
            double k = Math.Min((double)r.w / LW, (double)r.h / LH), ox = r.x + (r.w - k * LW) / 2, oy = r.y + (r.h - k * LH) / 2; var o = new float[LW * LH]; int q = Math.Max(1, (int)Math.Ceiling(k * 1.2));
            for (int y = 0; y < LH; y++) for (int x = 0; x < LW; x++)
            {
                double s = 0; int n = 0; int cx = (int)(ox + (x + 0.5) * k), cy = (int)(oy + (y + 0.5) * k);
                for (int j = -q; j <= q; j++) for (int i = -q; i <= q; i++) { s += L[Math.Clamp(cy + j, 0, H - 1) * W + Math.Clamp(cx + i, 0, W - 1)]; n++; }
                o[y * LW + x] = (float)(s / n);
            }
            var t = o.Order().ToArray(); float lo = t[t.Length / 25], hi = t[t.Length * 24 / 25], span = Math.Max(0.18f, hi - lo); for (int i = 0; i < o.Length; i++) o[i] = Math.Clamp((o[i] - lo) / span, 0, 1);
            return o;
        }

        /// <summary>
        /// Grows a seamless tile that has the patch's own texture: same grain size, direction and weave, but no picture.
        /// The patch's frequencies are kept and their positions shuffled.
        /// </summary>
        public float[] Weave((int x, int y) at)
        {
            const int N = 256, P = 64; var re = new double[N * N]; var im = new double[N * N]; int pw = Math.Min(P, W - at.x), ph = Math.Min(P, H - at.y); var d = Residual((at.x, at.y, pw, ph), 4);
            for (int y = 0; y < ph; y++) for (int x = 0; x < pw; x++) re[y * N + x] = d[y * pw + x] * Math.Pow(Math.Sin(Math.PI * (x + 0.5) / pw) * Math.Sin(Math.PI * (y + 0.5) / ph), 2);
            Fft2(re, im, N, false);
            var nr = new double[N * N]; var ni = new double[N * N]; var rnd = new Random(7); for (int i = 0; i < nr.Length; i++) nr[i] = rnd.NextDouble() + rnd.NextDouble() + rnd.NextDouble() - 1.5;
            Fft2(nr, ni, N, false);
            for (int i = 0; i < nr.Length; i++) { double m = Math.Sqrt(re[i] * re[i] + im[i] * im[i]) / Math.Max(1e-9, Math.Sqrt(nr[i] * nr[i] + ni[i] * ni[i])); re[i] = nr[i] * m; im[i] = ni[i] * m; }
            re[0] = im[0] = 0; Fft2(re, im, N, true);
            double sd = Math.Sqrt(re.Average(v => v * v)) + 1e-12; return [.. re.Select(v => (float)Math.Clamp(v / sd, -3, 3))];
        }

        static void Fft2(double[] re, double[] im, int n, bool back)
        {
            Parallel.For(0, n, y => Fft(re, im, y * n, 1, n, back)); Parallel.For(0, n, x => Fft(re, im, x, n, n, back));
        }
        static void Fft(double[] re, double[] im, int o, int step, int n, bool back)
        {
            for (int i = 1, j = 0; i < n; i++) { int bit = n >> 1; for (; (j & bit) != 0; bit >>= 1) j ^= bit; j ^= bit; if (i < j) { int a = o + i * step, b = o + j * step; (re[a], re[b]) = (re[b], re[a]); (im[a], im[b]) = (im[b], im[a]); } }
            for (int len = 2; len <= n; len <<= 1)
            {
                double ang = 2 * Math.PI / len * (back ? 1 : -1);
                for (int k = 0; k < len / 2; k++)
                {
                    double c = Math.Cos(ang * k), s = Math.Sin(ang * k);
                    for (int i = k; i < n; i += len) { int a = o + i * step, b = o + (i + len / 2) * step; double r = re[b] * c - im[b] * s, q = re[b] * s + im[b] * c; re[b] = re[a] - r; im[b] = im[a] - q; re[a] += r; im[a] += q; }
                }
            }
        }

        /// <summary>The colour a cover is remembered by, for buttons and highlights: hue and strength, or none for black-and-white.</summary>
        public (double, double) Vivid((int x, int y, int w, int h) r)
        {
            var bins = new double[36]; var chroma = new double[36]; double all = 0; int n = 0;
            for (int y = r.y; y < r.y + r.h; y += 3) for (int x = r.x; x < r.x + r.w; x += 3)
            {
                int i = y * W + x; double c = Math.Sqrt(A[i] * A[i] + B[i] * B[i]), h = (Math.Atan2(B[i], A[i]) * 180 / Math.PI + 360) % 360, w = c * c * (L[i] is > 0.25f and < 0.95f ? 1 : 0.25);
                n++; all += c * Math.Clamp(L[i] / 0.25, 0, 1); int b = (int)(h / 10) % 36; bins[b] += w; chroma[b] += c * w;
            }
            int best = Enumerable.Range(0, 36).MaxBy(i => bins[i] + 0.6 * (bins[(i + 1) % 36] + bins[(i + 35) % 36])); double sw = 0, off = 0, ch = 0;
            for (int d = -1; d <= 1; d++) { int k = (best + d + 36) % 36; sw += bins[k]; off += bins[k] * d * 10; ch += chroma[k]; }
            return sw <= 0 || all / n < 0.012 ? (0, 0) : ((best * 10 + 5 + off / sw + 360) % 360, ch / sw);
        }
    }
}

/// <summary>Broad character of a cover, from 0 to 1. Angle is the direction its outlines run in (radians), Lean how strongly they do.</summary>
public readonly record struct Traits(double Dark, double Bright, double Vivid, double Grey, double Warm, double Sparks, double Many, float Angle, float Lean);

/// <summary>A colour in OKLab.</summary>
public readonly record struct Ink(float L, float A, float B)
{
    public static Ink Of(double l, double c, double h) => new((float)l, (float)(c * Math.Cos(h * Math.PI / 180)), (float)(c * Math.Sin(h * Math.PI / 180)));
    public static Ink Mix(Ink x, Ink y, float t) => new(x.L + (y.L - x.L) * t, x.A + (y.A - x.A) * t, x.B + (y.B - x.B) * t);
    /// <summary>Lighter or darker; the colour keeps its strength relative to its lightness.</summary>
    public Ink Lift(float d) { float k = Math.Clamp((L + d) / Math.Max(L, 0.05f), 0.5f, 1.35f); return new(L + d, A * k, B * k); }
    public Ink Rich(float k) => new(L, A * k, B * k);
    public Ink At(float l) => new(l, A, B);
}
