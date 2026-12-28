using static System.MathF;
using static Tonearm.Core.Canvas;

namespace Tonearm.Core;

/// <summary>Holds thin lines for designs made of drawn curves: how strong the line is at each pixel, and which line it was.</summary>
public sealed class Plate(Canvas c)
{
    readonly int w = (int)(c.X / c.Px + 0.5f), h = (int)(c.Y / c.Px + 0.5f); readonly float[] a = new float[(int)(c.X / c.Px + 0.5f) * (int)(c.Y / c.Px + 0.5f)]; readonly byte[] who = new byte[(int)(c.X / c.Px + 0.5f) * (int)(c.Y / c.Px + 0.5f)];

    int At(float x, float y) => Math.Clamp((int)(y / c.Px), 0, h - 1) * w + Math.Clamp((int)(x / c.Px), 0, w - 1);
    public float this[float x, float y] => a[At(x, y)];
    public int Who(float x, float y) => who[At(x, y)];

    /// <summary>A line of half width r. With a glow it fades out softly instead of ending; with add, crossing lines get stronger.</summary>
    public void Line(float ax, float ay, float bx, float by, float r, float strength = 1, float glow = 0, int id = 0, bool add = false)
    {
        float reach = r + (glow > 0 ? glow * 4 : c.Px), dx = bx - ax, dy = by - ay, l2 = dx * dx + dy * dy + 1e-6f, len = Sqrt(l2); int y0 = Math.Max(0, (int)((Min(ay, by) - reach) / c.Px)), y1 = Math.Min(h - 1, (int)((Max(ay, by) + reach) / c.Px));
        for (int j = y0; j <= y1; j++)
        {
            float y = (j + 0.5f) * c.Px, lo = Min(ax, bx) - reach, hi = Max(ax, bx) + reach;
            if (Abs(dy) > 0.02f * len) { float mid = ax + (y - ay) * dx / dy, half = reach * len / Abs(dy) + 1; lo = Max(lo, mid - half); hi = Min(hi, mid + half); }
            int x0 = Math.Max(0, (int)(lo / c.Px)), x1 = Math.Min(w - 1, (int)(hi / c.Px));
            for (int i = x0; i <= x1; i++)
            {
                float x = (i + 0.5f) * c.Px, t = Math.Clamp(((x - ax) * dx + (y - ay) * dy) / l2, 0, 1), ex = x - ax - t * dx, ey = y - ay - t * dy, d = Sqrt(ex * ex + ey * ey) - r;
                float v = strength * (glow > 0 ? d <= 0 ? 1 : Exp(-d / glow) : Step(c.Px * 0.7f, -c.Px * 0.7f, d)); if (v <= 0) continue; int o = j * w + i; if (add) a[o] += v; else if (v > a[o]) { a[o] = v; who[o] = (byte)id; }
            }
        }
    }

    public void Curve(Func<float, (float x, float y)> f, int steps, float r, float strength = 1, float glow = 0, int id = 0, bool add = false) { var (x, y) = f(0); for (int i = 1; i <= steps; i++) { var (u, v) = f(i / (float)steps); Line(x, y, u, v, r, strength, glow, id, add); (x, y) = (u, v); } }
    public void Ring(float x, float y, float radius, float r, float strength = 1, int id = 0) => Curve(t => (x + radius * Cos(t * 2 * PI), y + radius * Sin(t * 2 * PI)), Math.Clamp((int)(radius / 3), 12, 240), r, strength, 0, id);
}

/// <summary>For designs made of things laid over each other: each stamp changes what is under it.</summary>
public sealed class Sheet(Canvas c, Func<float, float, Ink> ground)
{
    readonly List<(float x, float y, float r, Func<float, float, Ink, Ink> f)> stamps = [];
    public void Stamp(float x, float y, float r, Func<float, float, Ink, Ink> f) { if (x > -r && y > -r && x < c.X + r && y < c.Y + r) stamps.Add((x, y, r, f)); }

    public Func<float, float, Ink> Done()
    {
        int w = (int)(c.X / c.Px + 0.5f), h = (int)(c.Y / c.Px + 0.5f); const int B = 24; var p = new Ink[w * h];
        Parallel.For(0, (h + B - 1) / B, b =>
        {
            int y0 = b * B, y1 = Math.Min(h, y0 + B); for (int j = y0; j < y1; j++) for (int i = 0; i < w; i++) p[j * w + i] = ground((i + 0.5f) * c.Px, (j + 0.5f) * c.Px);
            foreach (var (x, y, r, f) in stamps)
            {
                int a = Math.Max(y0, (int)((y - r) / c.Px)), z = Math.Min(y1 - 1, (int)((y + r) / c.Px)), l = Math.Max(0, (int)((x - r) / c.Px)), q = Math.Min(w - 1, (int)((x + r) / c.Px));
                for (int j = a; j <= z; j++) for (int i = l; i <= q; i++) { ref var k = ref p[j * w + i]; k = f((i + 0.5f) * c.Px - x, (j + 0.5f) * c.Px - y, k); }
            }
        });
        return (x, y) => p[Math.Clamp((int)(y / c.Px), 0, h - 1) * w + Math.Clamp((int)(x / c.Px), 0, w - 1)];
    }

    /// <summary>Places spread evenly but not in rows, in mixed order; n is a different number for each.</summary>
    public static IEnumerable<(float x, float y, int n)> Scatter(Canvas c, float size, int k)
    {
        var all = new List<(float x, float y, int n)>(); int n = 0;
        for (float y = -size / 2; y < c.Y + size; y += size) for (float x = -size / 2; x < c.X + size; x += size) { n++; all.Add((x + (Hash(n, 1, c.K + k) - 0.5f) * size * 0.8f, y + (Hash(n, 2, c.K + k) - 0.5f) * size * 0.8f, n)); }
        return all.OrderBy(p => Hash(p.n, 3, c.K + k));
    }
}
