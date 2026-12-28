using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Tonearm.Core;

/// <summary>
/// What a design paints with. Coordinates are in screen units (not pixels), so sizes look the same on every display, and the
/// picture is made at the window's real resolution. A design returns a function that gives the colour at any point.
/// </summary>
public sealed class Canvas
{
    public readonly Look Look; public readonly float X, Y; readonly int w, h; readonly float scale;
    /// <summary>One pixel, for clean edges.</summary>
    public readonly float Px;
    public readonly Ink Base, Accent, Hi, Lo; readonly Ink[] tones;
    const int UW = 384, UH = 240; readonly float[] soft, sharp; float[]? cut;

    public Canvas(Look look, int w, int h, double scale)
    {
        Look = look; this.w = w; this.h = h; this.scale = (float)scale; X = w / this.scale; Y = h / this.scale; Px = 1 / this.scale;
        Base = Ink.Of(look.Room.L, look.Room.C, look.Room.H);
        Accent = look.Accent.C <= 0 ? new(0.34f, 0.002f, 0.006f) : Ink.Of(0.335, Math.Clamp(look.Accent.C * 0.8, 0.05, 0.125), look.Accent.H);
        float up = Base.L > 0.29f ? 0.035f : 0.06f; Hi = Base.Lift(up).Rich(1.1f); Lo = Base.Lift(-0.05f);
        // always five colours to work with: the cover's own, then shades in between
        var t = new List<Ink>(look.Tones); if (t.Count > 0) t[0] = look.Tones[0]; else t.Add(Base);
        Ink[] spare = [Hi, Lo, Ink.Mix(Base, Accent, 0.45f), Base.Lift(-0.025f), Base.Lift(up * 0.5f)]; for (int i = 0; t.Count < 5; i++) t.Add(spare[i]);
        tones = [.. t];
        soft = Up(look.Soft); sharp = Up(look.Sharp);
    }

    public Ink T(int i) => tones[((i % tones.Length) + tones.Length) % tones.Length];
    /// <summary>A number from 0 to 1 that belongs to this cover.</summary>
    public float R(int n) => Hash((int)(Look.Seed & 0xFFFFFF), n, 77);
    /// <summary>Makes random patterns fall differently for every cover.</summary>
    public int K => (int)(Look.Seed & 0xFFFF) * 128;
    public float R(int n, float from, float to) => from + (to - from) * R(n);
    /// <summary>The direction outlines run in on the cover, or one of its own when there is none.</summary>
    public float Angle(int n) => Look.Traits.Lean > 0.12f ? Look.Traits.Angle : R(n, 0, MathF.PI);

    /// <summary>The cover's colours where they sit, blurred to a haze or with their outlines still there.</summary>
    public Ink Soft(float x, float y) => Pick(soft, x, y);
    public Ink Sharp(float x, float y) => Pick(sharp, x, y);
    Ink Pick(float[] m, float x, float y)
    {
        if (m.Length == 0) return Base;
        float u = Math.Clamp(x / X, 0, 0.9999f) * UW - 0.5f, v = Math.Clamp(y / Y, 0, 0.9999f) * UH - 0.5f; int i = (int)MathF.Floor(u), j = (int)MathF.Floor(v); float fx = u - i, fy = v - j;
        int i0 = Math.Max(i, 0), i1 = Math.Min(i + 1, UW - 1), j0 = Math.Max(j, 0) * UW, j1 = Math.Min(j + 1, UH - 1) * UW, a = (j0 + i0) * 3, b = (j0 + i1) * 3, c = (j1 + i0) * 3, d = (j1 + i1) * 3;
        float wa = (1 - fx) * (1 - fy), wb = fx * (1 - fy), wc = (1 - fx) * fy, wd = fx * fy;
        return new(m[a] * wa + m[b] * wb + m[c] * wc + m[d] * wd, m[a + 1] * wa + m[b + 1] * wb + m[c + 1] * wc + m[d + 1] * wd, m[a + 2] * wa + m[b + 2] * wb + m[c + 2] * wc + m[d + 2] * wd);
    }

    /// <summary>Light and dark of the cover in detail, 0 to 1.</summary>
    public float Light(float x, float y)
    {
        var m = Look.Light; if (m.Length == 0) return 0.5f; const int LW = Look.LW, LH = Look.LH;
        float k = Math.Min(LW / X, LH / Y), u = Math.Clamp((x - X / 2) * k + LW / 2f - 0.5f, 0, LW - 1.001f), v = Math.Clamp((y - Y / 2) * k + LH / 2f - 0.5f, 0, LH - 1.001f); int i = (int)u, j = (int)v; float fx = u - i, fy = v - j;
        return (m[j * LW + i] * (1 - fx) + m[j * LW + i + 1] * fx) * (1 - fy) + (m[(j + 1) * LW + i] * (1 - fx) + m[(j + 1) * LW + i + 1] * fx) * fy;
    }

    /// <summary>The cover's own grain; about -1 to 1.</summary>
    public float Grain(float x, float y) { var g = Look.Grain; if (g == null) return Noise(x * 0.9f, y * 0.9f) * 1.6f; return g[((int)(y * scale) & 255) * 256 + ((int)(x * scale) & 255)]; }

    /// <summary>The cover's shapes, each in one flat colour with a clean outline.</summary>
    public Ink Shape(float x, float y)
    {
        var inks = Look.CutInks; int n = inks.Length; if (n == 0) return Base; if (cut == null) lock (this) cut ??= Up(Look.Cut);
        float u = Math.Clamp(x / X, 0, 0.9999f) * UW - 0.5f, v = Math.Clamp(y / Y, 0, 0.9999f) * UH - 0.5f; int i = Math.Clamp((int)MathF.Floor(u), 0, UW - 2), j = Math.Clamp((int)MathF.Floor(v), 0, UH - 2); float fx = Math.Clamp(u - i, 0, 1), fy = Math.Clamp(v - j, 0, 1);
        Span<float> m = stackalloc float[n]; float top = 0; int o = (j * UW + i) * n;
        for (int k = 0; k < n; k++) { m[k] = (cut[o + k] * (1 - fx) + cut[o + n + k] * fx) * (1 - fy) + (cut[o + UW * n + k] * (1 - fx) + cut[o + UW * n + n + k] * fx) * fy; top = Math.Max(top, m[k]); }
        float s = 0, l = 0, a = 0, b = 0; for (int k = 0; k < n; k++) { if (m[k] < top - 0.05f) continue; float q = MathF.Exp((m[k] - top) * 150); s += q; l += q * inks[k].L; a += q * inks[k].A; b += q * inks[k].B; }
        return new(l / s, a / s, b / s);
    }

    /// <summary>Enlarges small maps smoothly (cubic spline) into one interleaved table.</summary>
    static float[] Up(float[][] f)
    {
        int n = f.Length; if (n == 0) return []; const int GW = Look.GW, GH = Look.GH; var o = new float[UW * UH * n]; var (xa, xw) = Spline(UW, GW); var (ya, yw) = Spline(UH, GH);
        Parallel.For(0, UH, y =>
        {
            Span<float> row = stackalloc float[GW];
            for (int k = 0; k < n; k++)
            {
                for (int x = 0; x < GW; x++) { float s = 0; for (int j = 0; j < 4; j++) s += f[k][ya[y * 4 + j] * GW + x] * yw[y * 4 + j]; row[x] = s; }
                for (int x = 0; x < UW; x++) { float s = 0; for (int j = 0; j < 4; j++) s += row[xa[x * 4 + j]] * xw[x * 4 + j]; o[(y * UW + x) * n + k] = s; }
            }
        });
        return o;
        static (int[] at, float[] w) Spline(int size, int cells)
        {
            var at = new int[size * 4]; var w = new float[size * 4];
            for (int i = 0; i < size; i++)
            {
                double p = (i + 0.5) * cells / size - 0.5; int k = (int)Math.Floor(p); double t = p - k;
                double[] v = [(1 - t) * (1 - t) * (1 - t) / 6, (3 * t * t * t - 6 * t * t + 4) / 6, (-3 * t * t * t + 3 * t * t + 3 * t + 1) / 6, t * t * t / 6];
                for (int j = 0; j < 4; j++) { at[i * 4 + j] = Math.Clamp(k - 1 + j, 0, cells - 1); w[i * 4 + j] = (float)v[j]; }
            }
            return (at, w);
        }
    }

    // ── tools ──

    public static float Hash(int x, int y, int k = 0) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + k * 1274126177); h = (h ^ h >> 13) * 1274126177; h = (h ^ h >> 15) * 2246822519; return (h ^ h >> 16) * (1f / 4294967296f); } }
    static readonly (float, float)[] dirs = [.. Enumerable.Range(0, 64).Select(i => (MathF.Cos(i * MathF.PI / 32), MathF.Sin(i * MathF.PI / 32)))];

    /// <summary>Smooth noise, about -0.8 to 0.8.</summary>
    public static float Noise(float x, float y, int k = 0)
    {
        int i = (int)MathF.Floor(x), j = (int)MathF.Floor(y); float fx = x - i, fy = y - j, u = fx * fx * fx * (fx * (fx * 6 - 15) + 10), v = fy * fy * fy * (fy * (fy * 6 - 15) + 10);
        float G(int a, int b) { var (gx, gy) = dirs[(int)(Hash(i + a, j + b, k) * 64) & 63]; return gx * (fx - a) + gy * (fy - b); }
        float t = G(0, 0) + (G(1, 0) - G(0, 0)) * u, q = G(0, 1) + (G(1, 1) - G(0, 1)) * u; return (t + (q - t) * v) * 1.5f;
    }
    /// <summary>Cloud-like noise: several sizes on top of each other.</summary>
    public static float Clouds(float x, float y, int octaves = 4, int k = 0) { float s = 0, a = 0.55f; for (int o = 0; o < octaves; o++) { s += a * Noise(x, y, k + o); (x, y) = (x * 1.6f + y * 1.2f, y * 1.6f - x * 1.2f); a *= 0.5f; } return s; }
    public static float Step(float a, float b, float t) { t = Math.Clamp((t - a) / (b - a), 0, 1); return t * t * (3 - 2 * t); }
    public static float Frac(float v) => v - MathF.Floor(v);
    public static (float u, float v) Turn(float x, float y, float a) { var (s, c) = MathF.SinCos(a); return (x * c + y * s, y * c - x * s); }

    /// <summary>Irregular cells: distance to the nearest border, the cell's centre and its number (0 to 1).</summary>
    public static (float edge, float cx, float cy, float id) Cells(float x, float y, float size, float jitter = 0.85f, int k = 0)
    {
        float u = x / size, v = y / size; int i = (int)MathF.Floor(u), j = (int)MathF.Floor(v); float best = 99, bx = 0, by = 0; int bi = 0, bj = 0;
        for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) { float px = i + a + 0.5f + (Hash(i + a, j + b, k) - 0.5f) * jitter, py = j + b + 0.5f + (Hash(i + a, j + b, k + 1) - 0.5f) * jitter, d = (px - u) * (px - u) + (py - v) * (py - v); if (d < best) (best, bx, by, bi, bj) = (d, px, py, i + a, j + b); }
        float edge = 99;
        for (int b = -2; b <= 2; b++) for (int a = -2; a <= 2; a++)
        {
            if (a == 0 && b == 0) continue; float px = bi + a + 0.5f + (Hash(bi + a, bj + b, k) - 0.5f) * jitter, py = bj + b + 0.5f + (Hash(bi + a, bj + b, k + 1) - 0.5f) * jitter, dx = px - bx, dy = py - by, l = MathF.Sqrt(dx * dx + dy * dy);
            edge = Math.Min(edge, (((bx + px) / 2 - u) * dx + ((by + py) / 2 - v) * dy) / l);
        }
        return (edge * size, bx * size, by * size, Hash(bi, bj, k + 2));
    }

    // ── printing ──

    static readonly float[] gamma = [.. Enumerable.Range(0, 4097).Select(i => { double c = i / 4096.0 * 0.4; return (float)(255 * (c <= 0.0031308 ? 12.92 * c : 1.055 * Math.Pow(c, 1 / 2.4) - 0.055)); })];

    public const float Brightest = 0.355f, Darkest = 0.125f;

    /// <summary>Paints a design at the window's resolution, with a trace of noise so dark blends show no steps.</summary>
    public static BitmapSource Render(Look look, int w, int h, double scale)
    {
        w = Math.Clamp(w, 8, 5000); h = Math.Clamp(h, 8, 3200); var c = new Canvas(look, w, h, scale); var at = look.Design.Paint(c); var px = new byte[w * h * 4]; float inv = c.Px;
        Parallel.For(0, h, y =>
        {
            uint seed = (uint)(y * 7919 + 17) * 2654435761 | 1; int o = y * w * 4; float fy = (y + 0.5f) * inv;
            for (int x = 0; x < w; x++, o += 4)
            {
                var (L, A, B) = at((x + 0.5f) * inv, fy);
                // never lighter than text can be read on; bright spots are rolled off softly
                if (L > 0.33f) L = 0.33f + (Brightest - 0.33f) * (1 - MathF.Exp(-(L - 0.33f) / (Brightest - 0.33f))); else if (L < Darkest) L = Darkest;
                float l = L + 0.3963377774f * A + 0.2158037573f * B, m = L - 0.1055613458f * A - 0.0638541728f * B, s = L - 0.0894841775f * A - 1.2914855480f * B; l = l * l * l; m = m * m * m; s = s * s * s;
                seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; float d = ((seed & 0xFFFF) - (float)(seed >> 16)) / 65536f * 0.9f + 0.5f;
                px[o + 2] = Enc(4.0767416621f * l - 3.3077115913f * m + 0.2309699292f * s, d); px[o + 1] = Enc(-1.2684380046f * l + 2.6097574011f * m - 0.3413193965f * s, d); px[o] = Enc(-0.0041960863f * l - 0.7034186147f * m + 1.7076147010f * s, d); px[o + 3] = 255;
            }
        });
        var img = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgr32, null, px, w * 4); img.Freeze(); return img;
        static byte Enc(float v, float d) { v = Math.Clamp(v * (4096 / 0.4f), 0, 4095.9f); int i = (int)v; return (byte)Math.Clamp(gamma[i] + (gamma[i + 1] - gamma[i]) * (v - i) + d, 0, 255); }
    }
}
