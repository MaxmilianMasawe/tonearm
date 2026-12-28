using System.Windows;
using System.Windows.Media;
using Tonearm.Core;
using static System.Math;

namespace Tonearm.Controls;

/// <summary>Collects filled shapes into one drawing. Shapes may overlap freely.</summary>
public sealed class Shapes
{
    readonly StreamGeometry g = new() { FillRule = FillRule.Nonzero }; readonly StreamGeometryContext c; public int Count { get; private set; }
    public Shapes() => c = g.Open();
    public Geometry Done() { c.Close(); g.Freeze(); return g; }

    void Figure(ReadOnlySpan<Point> p, bool hole)
    {
        if (p.Length < 3) return; double area = 0; for (int i = 0; i < p.Length; i++) { var a = p[i]; var b = p[(i + 1) % p.Length]; area += a.X * b.Y - b.X * a.Y; }
        Count++; if (area > 0 != hole) { c.BeginFigure(p[0], true, true); for (int i = 1; i < p.Length; i++) c.LineTo(p[i], false, false); } else { c.BeginFigure(p[^1], true, true); for (int i = p.Length - 2; i >= 0; i--) c.LineTo(p[i], false, false); }
    }
    public void Poly(params ReadOnlySpan<Point> p) => Figure(p, false);
    public void Hole(params ReadOnlySpan<Point> p) => Figure(p, true);
    public void Tri(double x1, double y1, double x2, double y2, double x3, double y3) => Figure([new(x1, y1), new(x2, y2), new(x3, y3)], false);
    public void Rect(double x, double y, double w, double h) { if (w > 0 && h > 0) Figure([new(x, y), new(x + w, y), new(x + w, y + h), new(x, y + h)], false); }
    public void Gap(double x, double y, double w, double h) { if (w > 0 && h > 0) Figure([new(x, y), new(x + w, y), new(x + w, y + h), new(x, y + h)], true); }
    public void Oval(double x, double y, double rx, double ry, bool hole = false)
    {
        if (rx <= 0 || ry <= 0) return; Count++; var d = hole ? SweepDirection.Counterclockwise : SweepDirection.Clockwise; var s = new Size(rx, ry);
        c.BeginFigure(new(x - rx, y), true, true); c.ArcTo(new(x + rx, y), s, 0, false, d, false, false); c.ArcTo(new(x - rx, y), s, 0, false, d, false, false);
    }
    public void Dot(double x, double y, double r) => Oval(x, y, r, r);
    public void Ring(double x, double y, double r, double t) { Oval(x, y, r, r); if (r > t) Oval(x, y, r - t, r - t, true); }
    /// <summary>A bar with round ends.</summary>
    public void Pill(double x, double y, double w, double h)
    {
        double r = Min(w, h) / 2; if (r <= 0) return; if (h >= w) { Rect(x, y + r, w, h - 2 * r); Dot(x + r, y + r, r); Dot(x + r, y + h - r, r); } else { Rect(x + r, y, w - 2 * r, h); Dot(x + r, y + r, r); Dot(x + w - r, y + r, r); }
    }
    public void Line(double x1, double y1, double x2, double y2, double t) { double dx = x2 - x1, dy = y2 - y1, l = Sqrt(dx * dx + dy * dy); if (l < 1e-6) return; double nx = -dy / l * t / 2, ny = dx / l * t / 2; Figure([new(x1 + nx, y1 + ny), new(x2 + nx, y2 + ny), new(x2 - nx, y2 - ny), new(x1 - nx, y1 - ny)], false); }
    /// <summary>A line through many points, with joined corners.</summary>
    public void Path(IReadOnlyList<Point> p, double t)
    {
        int n = p.Count; if (n < 2) return; Span<Point> q = stackalloc Point[4]; Point a0 = default, b0 = default; bool have = false;
        for (int i = 0; i < n; i++)
        {
            var a = p[Max(i - 1, 0)]; var b = p[Min(i + 1, n - 1)]; double x1 = p[i].X - a.X, y1 = p[i].Y - a.Y, x2 = b.X - p[i].X, y2 = b.Y - p[i].Y, l1 = Sqrt(x1 * x1 + y1 * y1), l2 = Sqrt(x2 * x2 + y2 * y2); if (l1 < 1e-6) (x1, y1, l1) = (x2, y2, l2); if (l2 < 1e-6) (x2, y2, l2) = (x1, y1, l1); if (l1 < 1e-6) continue;
            double nx = -(y1 / l1 + y2 / l2), ny = x1 / l1 + x2 / l2, m = Sqrt(nx * nx + ny * ny); if (m < 1e-3) { nx = -y1 / l1; ny = x1 / l1; m = 1; } double k = t / 2 * Min(2 / m, 2.2) / m; var u = new Point(p[i].X + nx * k, p[i].Y + ny * k); var v = new Point(p[i].X - nx * k, p[i].Y - ny * k);
            if (have) { q[0] = a0; q[1] = u; q[2] = v; q[3] = b0; Figure(q, false); } (a0, b0, have) = (u, v, true);
        }
    }
    public void Arc(double x, double y, double rx, double ry, double from, double to, double t) { int n = Max(6, (int)(Abs(to - from) * Max(rx, ry) / 3)); var p = new Point[n + 1]; for (int i = 0; i <= n; i++) { double a = from + (to - from) * i / n; p[i] = new(x + rx * Cos(a), y + ry * Sin(a)); } Path(p, t); }
    public void Star(double x, double y, double r, int points, double inner = 0.42, double turn = 0) { var p = new Point[points * 2]; for (int i = 0; i < p.Length; i++) { double a = turn - PI / 2 + i * PI / points, q = (i & 1) == 0 ? r : r * inner; p[i] = new(x + q * Cos(a), y + q * Sin(a)); } Figure(p, false); }
    public void Leaf(double x1, double y1, double x2, double y2, double wide) { var p = new Point[12]; double dx = x2 - x1, dy = y2 - y1, l = Sqrt(dx * dx + dy * dy); if (l < 0.5) return; double nx = -dy / l, ny = dx / l; for (int i = 0; i < 6; i++) { double t = i / 6.0, h = wide * Sin(PI * Pow(t, 0.8)); p[i] = new(x1 + dx * t + nx * h, y1 + dy * t + ny * h); t = 1 - t; h = wide * Sin(PI * Pow(t, 0.8)); p[i + 6] = new(x1 + dx * t - nx * h, y1 + dy * t - ny * h); } Figure(p, false); }
    /// <summary>The lit part of a moon, from new (0) to full (1).</summary>
    public void Moon(double x, double y, double r, double lit) { var p = new Point[24]; double e = 1 - 2 * Clamp(lit, 0, 1); for (int i = 0; i < 12; i++) { double a = -PI / 2 + PI * i / 12; p[i] = new(x + r * Cos(a), y + r * Sin(a)); a = PI / 2 - PI * i / 12; p[i + 12] = new(x + r * e * Cos(a), y + r * Sin(a)); } if (lit > 0.02) Figure(p, false); }
    public void Pine(double x, double foot, double tall, double wide) { Rect(x - wide * 0.09, foot - tall * 0.16, wide * 0.18, tall * 0.16); for (int i = 0; i < 3; i++) { double top = foot - tall + tall * 0.24 * i, w = wide * (0.52 + 0.24 * i) / 2; Tri(x, top, x + w, top + tall * 0.38, x - w, top + tall * 0.38); } }
    public void Flame(double x, double foot, double tall, double wide, double lean) { var p = new Point[16]; for (int i = 0; i < 8; i++) { double t = i / 8.0, h = wide / 2 * Sin(PI * Pow(1 - t, 1.7)) * 1.02; double sway = lean * t * t; p[i] = new(x + sway + h, foot - tall * t); t = (7 - i) / 8.0 + 0.125; h = i == 0 ? 0 : wide / 2 * Sin(PI * Pow(1 - t, 1.7)); p[i + 8] = new(x + lean * t * t - h, foot - tall * t); } Figure(p, false); }
    public void Cube(Shapes shade, double x, double foot, double tall, double r) { double q = r * 0.5, top = foot - q - tall; Poly(new(x, top - q), new(x + r, top), new(x, top + q), new(x - r, top)); Poly(new(x - r, top + 0.9), new(x - 0.4, top + q + 0.9), new(x - 0.4, foot), new(x - r, foot - q)); shade.Poly(new(x + r, top + 0.9), new(x + 0.4, top + q + 0.9), new(x + 0.4, foot), new(x + r, foot - q)); }
    public void Suit(int kind, double x, double y, double r)
    {
        switch (kind & 3)
        {
            case 0: Dot(x - r * 0.42, y - r * 0.3, r * 0.5); Dot(x + r * 0.42, y - r * 0.3, r * 0.5); Tri(x - r * 0.86, y - r * 0.06, x + r * 0.86, y - r * 0.06, x, y + r); break;
            case 1: Tri(x - r * 0.72, y, x, y - r, x + r * 0.72, y); Tri(x - r * 0.72, y, x, y + r, x + r * 0.72, y); break;
            case 2: Dot(x, y - r * 0.45, r * 0.46); Dot(x - r * 0.46, y + r * 0.2, r * 0.46); Dot(x + r * 0.46, y + r * 0.2, r * 0.46); Tri(x, y - r * 0.1, x + r * 0.35, y + r, x - r * 0.35, y + r); break;
            default: Dot(x - r * 0.42, y + r * 0.2, r * 0.48); Dot(x + r * 0.42, y + r * 0.2, r * 0.48); Tri(x - r * 0.84, y, x + r * 0.84, y, x, y - r); Tri(x, y, x + r * 0.35, y + r, x - r * 0.35, y + r); break;
        }
    }
}

/// <summary>Every way the two music graphs can look: the one that dances under the cover, and the one of the whole song.</summary>
public static class Graphs
{
    static double Hash(int i, int k = 0) => Core.Canvas.Hash(i, k, 31);

    // ── dancing with the music ──

    public static void Dance(DrawingContext dc, Meter m, double w, double h, double[] v, Brush fill, double time)
    {
        var a = new Shapes(); var b = new Shapes(); // strong and faint
        double L(int i, int n) { int from = i * v.Length / n, to = Max(from + 1, (i + 1) * v.Length / n); double s = 0; for (int k = from; k < to; k++) s = Max(s, v[Min(k, v.Length - 1)]); return Min(1, s); }
        double At(double t) { t = Clamp(t, 0, 1) * (v.Length - 1); int i = Min((int)t, v.Length - 2); double f = t - i; f = f * f * (3 - 2 * f); return v[i] + (v[i + 1] - v[i]) * f; }
        List<Point> Curve(Func<double, double> y, double step = 4) { var p = new List<Point>(); for (double x = 0; x < w; x += step) p.Add(new(x, y(x))); p.Add(new(w, y(w))); return p; }
        void Fill(Shapes s, List<Point> p) { p.Add(new(w, h)); p.Add(new(0, h)); s.Poly(p.ToArray()); }
        void Each(int n, Action<int, double, double, double> f) { double s = w / n; for (int i = 0; i < n; i++) f(i, (i + 0.5) * s, s, L(i, n)); }
        double mid = h / 2;
        switch (m)
        {
            case Meter.Bars: Each(44, (i, x, s, l) => { double t = Max(2, l * h), q = Max(2, s * 0.55); a.Pill(x - q / 2, h - t, q, Max(t, q)); }); break;
            case Meter.Thin: Each(87, (i, x, s, l) => { double t = Max(1.5, At(i / 86.0) * h); a.Rect(x - 0.6, h - t, 1.2, t); }); break;
            case Meter.Mirror: Each(44, (i, x, s, l) => { double t = Max(2, v[Abs(i - 22) * 2 % 44] * h), q = Max(2, s * 0.42); a.Pill(x - q / 2, mid - t / 2, q, Max(t, q)); }); break;
            case Meter.Dots: Each(44, (i, x, s, l) => { double r = Min(s * 0.3, 3), gap = r * 2 + 2.5; for (int k = (int)(l * (h - 2 * r) / gap); k >= 0; k--) a.Dot(x, h - r - k * gap, r); }); break;
            case Meter.Blocks: Each(22, (i, x, s, l) => { for (int k = (int)(l * (h - 4) / 6); k >= 0; k--) a.Rect(x - s / 2 + 1.5, h - 4 - k * 6, s - 3, 4); }); break;
            case Meter.Hang: Each(44, (i, x, s, l) => { double q = Max(2, s * 0.36); a.Pill(x - q / 2, 0, q, Max(3, l * h)); }); break;
            case Meter.Diamonds: Each(29, (i, x, s, l) => { double r = 2 + l * (mid - 2), q = Min(r, s * 0.46); a.Poly(new(x, mid - r), new(x + q, mid), new(x, mid + r), new(x - q, mid)); }); break;
            case Meter.Wave: a.Path(Curve(x => h - 1.5 - At(x / w) * (h - 3), 3), 2.2); break;
            case Meter.Area: Fill(a, Curve(x => h - 1.5 - At(x / w) * (h - 2), 3)); break;

            case Meter.Pines: Each(17, (i, x, s, l) => { a.Pine(x, h, 9 + l * (h - 9), s * (0.75 + 0.25 * l)); }); Each(16, (i, x, s, l) => b.Pine(Min(x + s / 2, w - s * 0.36), h, 7 + L(15 - i, 16) * (h - 14), s * 0.7)); break;
            case Meter.Peaks: void Ridge(Shapes g, int n, int seed, double k) { var p = new List<Point> { new(0, h - 2) }; double s = w / n; for (int i = 0; i < n; i++) { double l = L(seed == 0 ? i : n - 1 - i, n); p.Add(new((i + 0.3 + 0.4 * Hash(i, seed)) * s, h - 4 - l * (h - 5) * k)); if (i < n - 1) p.Add(new((i + 1) * s, h - 2 - l * h * 0.22 * k)); } p.Add(new(w, h - 2)); Fill(g, p); } Ridge(b, 9, 3, 0.95); Ridge(a, 13, 0, 0.8); break;
            case Meter.Skyline: Each(20, (i, x, s, l) => { double t = 7 + l * (h - 8), q = s * (0.72 + 0.26 * Hash(i)), left = x - q / 2, top = h - t; b.Rect(left, top, q, t); a.Rect(left, top, q, 1.6); if (Hash(i, 2) > 0.7) a.Rect(x - 0.6, top - 5, 1.2, 5); int cols = Max(2, (int)(q / 5)); double cw = q / cols; for (double y = top + 5; y < h - 3; y += 6) for (int k = 0; k < cols; k++) if (Hash(i * 9 + k, (int)((h - y) / 6)) > 0.28) a.Rect(left + (k + 0.5) * cw - 1.2, y, 2.4, 3); }); break;
            case Meter.Keys: Each(24, (i, x, s, l) => { int k = i % 7; double left = x - s / 2 + 0.8, q = s - 1.6, cut = s * 0.27, up = h * 0.58; bool bl = k is 1 or 2 or 4 or 5 or 6, br = k is 0 or 1 or 3 or 4 or 5; void Key(Shapes g, double top) { if (top < up) g.Rect(left + (bl ? cut : 0), top, q - (bl ? cut : 0) - (br ? cut : 0), up - top); double y = Max(top, up); g.Rect(left, y, q, h - y); } Key(b, 0); if (l > 0.03) Key(a, h - l * h); }); break;
            case Meter.Strings: for (int i = 0; i < 6; i++) { double y = h * (i + 0.5) / 6, l = L(i, 6), k = (3 + i) * PI / w; b.Rect(0, y - 0.4, w, 0.8); a.Path(Curve(x => y + l * h * 0.13 * Sin(x * k * 2) * Sin(time * (9 + i * 2)) * Sin(PI * x / w) + l * 2.2 * Sin(x * 0.11 + time * 14), 5), 1.9 - 0.18 * i); } break;
            case Meter.Notes: for (int i = 0; i < 5; i++) b.Rect(0, h * 0.28 + i * h * 0.15, w, 0.9); Point last = default; Each(18, (i, x, s, l) => { double y = h - 5 - l * (h * 0.6); a.Oval(x, y, 4.2, 3.1); double sx = x + 3.5, top = y - 15; a.Rect(sx - 0.7, top, 1.4, 15); if (i % 3 == 1) a.Poly(new(last.X, last.Y), new(sx + 0.7, top), new(sx + 0.7, top + 3), new(last.X, last.Y + 3)); else if (i % 3 == 2) a.Tri(sx, top, sx + 5, top + 8, sx, top + 4.5); last = new(sx - 0.7, top); }); break;
            case Meter.Flowers: Each(15, (i, x, s, l) => { double r = 2.2 + 2.6 * l, y = h - 5 - l * (h - 14), lean = 3 * Sin(time * 2 + i); b.Path([new(x, h), new(x + lean * 0.3, (h + y) / 2), new(x + lean, y)], 1.5); b.Leaf(x, h - 3, x + ((i & 1) == 0 ? 7 : -7), h - 9, 1.8); for (int k = 0; k < 5; k++) { double t = k * 2 * PI / 5 - PI / 2; a.Dot(x + lean + Cos(t) * r * 1.15, y + Sin(t) * r * 1.15, r * 0.82); } }); break;
            case Meter.Stars: { var p = new List<Point>(); Each(19, (i, x, s, l) => { double y = h - 5 - l * (h - 11) - 4 * Hash(i); p.Add(new(x, y)); a.Star(x, y, 2.6 + 3.6 * l, 4, 0.3); }); b.Path(p, 1); break; }
            case Meter.Stations: { var p = new List<Point>(); double py = h - 5; Each(15, (i, x, s, l) => { double y = h - 5 - Round(l * 5) * (h - 10) / 5, k = Min(Abs(y - py), s * 0.7) / 2; if (i > 0) { p.Add(new(x - s / 2 - k, py)); p.Add(new(x - s / 2 + k, y)); } else p.Add(new(0, y)); a.Ring(x, y, 4.6, 1.9); py = y; }); p.Add(new(w, py)); b.Path(p, 3); break; }
            case Meter.Pads: Each(26, (i, x, s, l) => { double y = h - 4 - l * (h - 9), j = (i % 3 - 1) * s * 0.32, k = Min(h - 3, y + 6 + Abs(j)); b.Path([new(x - j, h), new(x - j, Min(h, k + Abs(j))), new(x, k), new(x, y + 2.5)], 1.6); a.Ring(x, y, 3.3, 1.6); }); break;
            case Meter.Bricks: { int rows = (int)(h / 7); Each(19, (i, x, s, l) => { int n = 1 + (int)(l * (rows - 0.01)); for (int k = 0; k < n; k++) { double sh = (k & 1) * s / 2 - s / 4; double left = Max(0, x - s / 2 + sh), right = i == 18 ? w : Min(w, x + s / 2 + sh - 1.6); (Hash(i, k) > 0.75 ? b : a).Rect(left, h - 7 * (k + 1) + 1.4, right - left, 5.6); } }); break; }
            case Meter.Stitches: Each(24, (i, x, s, l) => { int n = 1 + (int)(l * (h - 8) / 6.4); for (int k = 0; k < n; k++) { double y = h - 1 - k * 6.4, q = s * 0.44; a.Leaf(x - 0.3, y, x - q, y - 8, 2); a.Leaf(x + 0.3, y, x + q, y - 8, 2); } }); break;
            case Meter.Bolt: { var p = new List<Point>(); Each(38, (i, x, s, l) => p.Add(new(x + (Hash(i, 5) - 0.5) * s, mid + ((i & 1) == 0 ? -1 : 1) * (1 + l * (mid - 3)) * (0.55 + 0.45 * Hash(i, (int)(time * 9)))))); b.Path(p, 5); a.Path(p, 1.7); break; }
            case Meter.Heartbeat: { var p = new List<Point> { new(0, h * 0.62) }; double y0 = h * 0.62; Each(9, (i, x, s, l) => { p.Add(new(x - s * 0.36, y0)); p.Add(new(x - s * 0.28, y0 - 3 - 3 * l)); p.Add(new(x - s * 0.2, y0)); p.Add(new(x - s * 0.1, y0 + 2)); p.Add(new(x, y0 - 3 - l * (y0 - 4))); p.Add(new(x + s * 0.09, y0 + 2 + l * (h - y0 - 3))); p.Add(new(x + s * 0.16, y0)); p.Add(new(x + s * 0.28, y0 - 2 - 5 * l)); p.Add(new(x + s * 0.4, y0)); }); p.Add(new(w, y0)); a.Path(p, 1.8); for (double x = 0; x < w; x += 12) b.Rect(x, 0, 0.6, h); for (double y = 2; y < h; y += 12) b.Rect(0, y, w, 0.6); break; }
            case Meter.Bubbles: Each(26, (i, x, s, l) => { double r = 1.8 + l * 8.5, y = h - r - (h - 2 * r) * (0.15 + 0.7 * Hash(i)) * Min(1, 0.25 + l * 1.4); a.Ring(x, y, r, 1.3); if (r > 4) a.Dot(x - r * 0.4, y - r * 0.4, r * 0.16); if (l > 0.2) b.Dot(x + s * 0.4, y * 0.6, 1.6); }); break;
            case Meter.Flames: Each(17, (i, x, s, l) => { double lean = 4 * Sin(time * 7 + i * 1.7), t = 7 + l * (h - 7); b.Flame(x, h, t, s * 1.05, lean); a.Flame(x, h, t * 0.62, s * 0.62, lean * 0.6); }); break;
            case Meter.Drips: a.Rect(0, 0, w, 3); Each(29, (i, x, s, l) => { double q = 1.2 + 1.3 * Hash(i), t = 5 + l * (h - 9); a.Rect(x - q / 2, 2, q, t - 2); a.Dot(x, t, q * 0.5 + 1.3); a.Tri(x - q * 1.6, 3, x + q * 1.6, 3, x, 10); }); break;
            case Meter.Halftone: { int rows = 6; double gy = h / rows; Each(50, (i, x, s, l) => { for (int k = 0; k < rows; k++) { double r = Clamp(At((i + 0.5) / 50) * (rows + 1) - k, 0.16, 1) * Min(s, gy) * 0.47; (r > 1 ? a : b).Dot(x + (k & 1) * s / 4 - s / 8, h - (k + 0.5) * gy, r); } }); break; }
            case Meter.Chevrons: Each(16, (i, x, s, l) => { int n = 1 + (int)(l * (h - 9) / 7); for (int k = 0; k < 6; k++) { double y = h - 1 - k * 7, q = s * 0.42; (k < n ? a : b).Poly(new(x - q, y), new(x, y - 6), new(x + q, y), new(x + q, y - 3.4), new(x, y - 9.4), new(x - q, y - 3.4)); if (k >= n) break; } }); break;
            case Meter.Twist: { double k = 2 * PI / 74; double A(double x) => 3 + At(x / w) * (mid - 5); for (double x = 5; x < w; x += 7.4) { double y = A(x) * Sin(x * k + time * 2.4); b.Rect(x - 0.7, mid - Abs(y), 1.4, 2 * Abs(y)); } a.Path(Curve(x => mid + A(x) * Sin(x * k + time * 2.4), 3), 2.4); a.Path(Curve(x => mid - A(x) * Sin(x * k + time * 2.4), 3), 1.5); break; }
            case Meter.Arcs: Each(15, (i, x, s, l) => { double r = 5 + l * (h - 7), q = Min(r, s * 0.95); x = s * 0.95 + (x - s / 2) / (w - s) * (w - s * 1.9); for (int k = 0; k < 3; k++) (k == 1 ? b : a).Arc(x, h, q * (1 - k * 0.3), r * (1 - k * 0.3), PI, 2 * PI, 1.8); a.Oval(x, h, q * 0.16, r * 0.16); }); break;
            case Meter.Fans: Each(9, (i, x, s, l) => { double r = 9 + l * (h - 11), q = Min(r, s * 0.49); for (int k = 0; k <= 8; k++) { double t = PI + PI * k / 8; (k % 2 == 0 ? a : b).Line(x + q * 0.2 * Cos(t), h + r * 0.2 * Sin(t), x + q * Cos(t), h + r * Sin(t), 1.5); } a.Arc(x, h, q, r, PI, 2 * PI, 1.7); a.Arc(x, h, q * 0.26, r * 0.26, PI, 2 * PI, 2); }); break;
            case Meter.Cubes: Each(17, (i, x, s, l) => a.Cube(b, x, h, 2 + l * (h - s * 0.47 - 4), s * 0.44)); break;
            case Meter.Needles: int dials = Clamp((int)(w / 124), 1, 4); for (int d = 0; d < dials; d++) { double x = w * (d + 0.5) / dials, R = h * 1.5, y = h + R * 0.42, l = 0; int per = v.Length / dials; for (int i = 0; i < per; i++) l += v[i + d * per]; l = Min(1, l / per * 1.8); double A(double t) => -PI / 2 + (t - 0.5) * 1.5; b.Arc(x, y, R * 0.86, R * 0.86, A(0), A(0.72), 1.4); a.Arc(x, y, R * 0.86, R * 0.86, A(0.74), A(1), 3); for (int i = 0; i <= 14; i++) { double t = A(i / 14.0), q = i % 2 == 0 ? 0.98 : 0.93; (i > 10 ? a : b).Line(x + R * 0.88 * Cos(t), y + R * 0.88 * Sin(t), x + R * q * Cos(t), y + R * q * Sin(t), 1.4); } double n = A(l); a.Line(x + R * 0.44 * Cos(n), y + R * 0.44 * Sin(n), x + R * 0.95 * Cos(n), y + R * 0.95 * Sin(n), 2.2); } break;
            case Meter.Reels: { double r = mid - 0.5, x1 = r + 1, x2 = w - r - 1; foreach (double x in new[] { x1, x2 }) { b.Ring(x, mid, r, r * 0.42); a.Ring(x, mid, r * 0.52, 2); for (int k = 0; k < 6; k++) { double t = k * PI / 3 + time * 1.6; a.Line(x + r * 0.16 * Cos(t), mid + r * 0.16 * Sin(t), x + r * 0.5 * Cos(t), mid + r * 0.5 * Sin(t), 2.4); } } b.Rect(x1, h - 1.6, x2 - x1, 1.6); double from = 2 * r + 12, span = w - 2 * from; for (int i = 0; i < 34; i++) { double l = At(i / 33.0), t = 2 + l * (h - 10); a.Pill(from + (i + 0.5) * span / 34 - 1.3, mid - 2 - t / 2, 2.6, Max(2.6, t)); } break; }
            case Meter.Moons: Each(17, (i, x, s, l) => { double r = Min(s * 0.42, h * 0.3), y = mid - 5 * Sin(PI * (i + 0.5) / 17) + 3; b.Dot(x, y, r); a.Moon(x, y, r, 0.06 + l * 0.94); }); break;
            case Meter.Leaves: { double Y(double x) => mid + 4 * Sin(x * 0.035 + time); b.Path(Curve(Y, 6), 1.5); Each(30, (i, x, s, l) => { double t = 4 + l * (mid - 9), up = (i & 1) == 0 ? -1 : 1; a.Leaf(x, Y(x), x + 5 + 4 * l, Y(x) + up * t, 1.4 + 2.2 * l); }); break; }
            case Meter.Threads: { double[] k = [1, 0.62, 0.28, -0.35, -0.8]; for (int i = 0; i < k.Length; i++) { double q = k[i]; (i % 2 == 0 ? a : b).Path(Curve(x => mid + q * Min(1, At(x / w) * 1.6) * (mid - 2) * Sin(x * 0.075 + time * 3 + i * 0.35) * (0.35 + 0.65 * Sin(PI * x / w)), 3), i == 0 ? 2 : 1.3); } break; }
            case Meter.Sunrise: { double x0 = w / 2; a.Arc(x0, h, 20, 10, PI, 2 * PI, 2); a.Oval(x0, h, 15, 7); for (int i = 0; i < 44; i++) { double t = PI + PI * (i + 0.5) / 44, l = v[Abs(i - 22) * 2 % 44], r = 0.36 + 0.62 * l; (i % 2 == 0 ? a : b).Line(x0 + w * 0.5 * 0.2 * Cos(t), h + h * 0.36 * Sin(t), x0 + w * 0.5 * r * Cos(t), h + h * r * Sin(t), 2); } break; }
            case Meter.Pixels: { double s = w / 56; int rows = (int)(h / s); for (int i = 0; i < 56; i++) { int n = 1 + (int)(At(i / 55.0) * (rows - 0.01)); for (int k = 0; k < rows; k++) if (k < n) a.Rect(i * s + 0.6, h - (k + 1) * s + 0.6, s - 1.2, s - 1.2); else if ((i + k) % 2 == 0) b.Rect(i * s + s * 0.38, h - (k + 0.62) * s, s * 0.24, s * 0.24); } break; }
            case Meter.Bunting: { double Y(double x) => 2 + 7 * Pow(Sin(PI * x / w * 2), 2); a.Path(Curve(Y, 8), 1.3); Each(21, (i, x, s, l) => (i % 3 == 1 ? b : a).Tri(x - s * 0.42, Y(x - s * 0.42), x + s * 0.42, Y(x + s * 0.42), x + 2 * Sin(time * 3 + i), Y(x) + 8 + l * (h - 18))); break; }
            case Meter.Arches: Each(16, (i, x, s, l) => { double q = s * 0.42, t = q + 3 + l * (h - q - 4), top = h - t; double r = q - 2.2; a.Arc(x, top + q, q - 1.1, q - 1.1, PI, 2 * PI, 2.2); a.Rect(x - q, top + q, 2.2, h - top - q); a.Rect(x + q - 2.2, top + q, 2.2, h - top - q); if (l > 0.1) b.Rect(x - r + 1, h - (t - q) * 0.7 * l, 2 * r - 2, (t - q) * 0.7 * l); }); break;
            case Meter.Hive: { double r = h / 7.4, dx = r * 1.75; int cols = (int)(w / dx); for (int i = 0; i < cols; i++) { double l = L(i, cols); for (int k = 0; k < 4; k++) { double x = (i + 0.5) * dx + (k & 1) * dx / 2 - dx / 4 + (w - cols * dx) / 2, y = h - r - k * r * 1.52, q = r * 0.9; var p = new Point[6]; for (int j = 0; j < 6; j++) { double t = PI / 6 + j * PI / 3; p[j] = new(x + q * Cos(t), y + q * Sin(t)); } (k == 0 || l * 4.4 > k ? a : b).Poly(p); } } break; }
            case Meter.Swell: for (int k = 2; k >= 0; k--) { double q = k; Fill(k == 0 ? a : b, Curve(x => h - 3 - q * 4 - At((x / w + q * 0.17) % 1) * (h - 10) * (0.72 + 0.14 * q) - 2.4 * Sin(x * 0.07 + time * (2 - q * 0.6) + q * 2), 4)); } break;
            case Meter.Lanterns: { double Y(double x) => 2 + 5 * Sin(PI * x / w); b.Path(Curve(Y, 8), 1.2); Each(13, (i, x, s, l) => { double y = Y(x) + 4 + (h - 32) * Hash(i), r = Min(s * 0.42, 4 + 5 * l); b.Rect(x - 0.5, Y(x), 1, y - Y(x)); a.Oval(x, y + r, r * 0.95, r); a.Rect(x - r * 0.4, y - 1.6, r * 0.8, 2.4); a.Rect(x - 0.6, y + 2 * r, 1.2, 4); a.Gap(x - r * 0.42, y + 2.5, 1, 2 * r - 5); a.Gap(x + r * 0.42 - 1, y + 2.5, 1, 2 * r - 5); if (l > 0.35) b.Dot(x, y + r, r * 1.45); }); break; }
            case Meter.Candles: Each(17, (i, x, s, l) => { double t = 8 + 13 * Hash(i), top = h - t; b.Rect(x - s * 0.24, top, s * 0.48, t); a.Rect(x - 0.5, top - 3, 1, 3); a.Flame(x, top - 1.5, 5 + l * (h - 30), 4 + 4 * l, 2.4 * Sin(time * 8 + i * 2)); }); break;
            case Meter.Gears: { double R = mid - 1, s = R * 1.86; int n = (int)((w - 2 * R) / s) + 1; double off = (w - (n - 1) * s) / 2; for (int i = 0; i < n; i++) { double x = off + i * s, l = L(i, n), turn = ((i & 1) == 0 ? 1 : -1) * time * 0.9 + (i & 1) * PI / 11; const int T = 11; var p = new Point[T * 4]; for (int k = 0; k < p.Length; k++) { double t = turn + k * 2 * PI / p.Length, r = (k & 3) < 2 ? R : R * 0.8; p[k] = new(x + r * Cos(t), mid + r * Sin(t)); } b.Poly(p); a.Ring(x, mid, R * 0.7, 1.6); a.Dot(x, mid, R * (0.1 + 0.44 * l)); } break; }
            case Meter.Faders: Each(22, (i, x, s, l) => { b.Pill(x - 1, 1, 2, h - 2); double y = h - 5 - l * (h - 10); a.Rect(x - s * 0.33, y - 3.4, s * 0.66, 6.8); a.Gap(x - s * 0.33 + 1.5, y - 0.6, s * 0.66 - 3, 1.2); }); break;
            case Meter.Balloons: Each(15, (i, x, s, l) => { double y = h - 14 - l * (h - 26), q = x + 3 * Sin(time * 1.5 + i * 2), r = s * 0.33; b.Path([new(x, h), new(x + 2, (h + y) / 2 + 4), new(q, y + r * 1.2)], 1); a.Oval(q, y, r, r * 1.2); a.Tri(q, y + r, q + 2.4, y + r * 1.55, q - 2.4, y + r * 1.55); }); break;
            case Meter.Sprites: { ReadOnlySpan<int> art = [0b0010, 0b0011, 0b0111, 0b1101, 0b1111, 0b0101, 0b1010]; double z = h / 19; double sw = w / 13; for (int i = 0; i < 13; i++) { double l = L(i, 13), x0 = (i + 0.5) * sw, y0 = h - 7 * z - l * (h - 8 * z); for (int r = 0; r < 7; r++) for (int k = 0; k < 4; k++) if ((art[r] >> (3 - ((i % 3 == 1 && r > 4 ? k + 1 : k) & 3)) & 1) == 1) { double q = (3 - k) * z; a.Rect(x0 + q, y0 + r * z, z + 0.2, z + 0.2); a.Rect(x0 - q - z, y0 + r * z, z + 0.2, z + 0.2); } b.Rect(x0 - 3 * z, h - 1.2, 6 * z, 1.2); } break; }
            case Meter.Suits: Each(17, (i, x, s, l) => { double r = 4 + 5.5 * l; ((i & 1) == 0 ? a : b).Suit(i, x, h - r - 1 - l * (h - 2 * r - 2), r); if ((i & 1) == 1) a.Suit(i, x, h - r - 1 - l * (h - 2 * r - 2), r * 0.72); }); break;
            case Meter.Slats: { int n = (int)(h / 5.4); for (int i = 0; i < n; i++) { double l = L(i, n), y = i * 5.4 + 1, t = w * (0.12 + 0.86 * l); b.Rect(0, y + 1, w, 0.8); a.Pill((w - t) / 2, y, t, 3); } break; }
            case Meter.Brush: Each(27, (i, x, s, l) => { double t = 4 + l * (h - 6), q = 2.2 + 3.4 * Hash(i, 3), top = h - t, lean = Min(t * 0.3, s * 1.2); (Hash(i) > 0.8 ? b : a).Poly(new(x - q / 2, h), new(x + q / 2, h - 1.5), new(x + q / 2 + lean, top + 2.5), new(x + lean + q * 0.1, top), new(x - q / 2 + lean, top + 1.5)); }); break;
            case Meter.Crystals: Each(23, (i, x, s, l) => { double t = 6 + l * (h - 7), q = s * (0.34 + 0.16 * Hash(i)), lean = (Hash(i, 2) - 0.5) * t * 0.35, top = h - t, sh = t * 0.24; a.Poly(new(x - q, h), new(x, h), new(x + lean, top), new(x - q + lean * 0.75, top + sh)); b.Poly(new(x + 0.6, h), new(x + q, h), new(x + q + lean * 0.75, top + sh), new(x + lean + 0.4, top)); }); break;
            case Meter.Ladder: Each(30, (i, x, s, l) => { double y = h - 2 - l * (h - 4); a.Rect(x - s * 0.44, y - 1.3, s * 0.88, 2.6); for (double k = y + 6; k < h; k += 6) b.Rect(x - s * 0.3, k, s * 0.6, 1.2); }); break;
        }
        if (b.Count > 0) { dc.PushOpacity(0.34); dc.DrawGeometry(fill, null, b.Done()); dc.Pop(); } dc.DrawGeometry(fill, null, a.Done());
    }

    // ── the whole song ──

    /// <summary>Styles made of separate signs, where a line helps to see exactly how far the song is.</summary>
    public static bool Sparse(SeekStyle s) => s is SeekStyle.Notes or SeekStyle.Stations or SeekStyle.Moons or SeekStyle.Flowers or SeekStyle.Suits or SeekStyle.Stars or SeekStyle.Bubbles or SeekStyle.Beads or SeekStyle.Cubes or SeekStyle.Pines or SeekStyle.Film or SeekStyle.Skyline or SeekStyle.Hive or SeekStyle.Leaves or SeekStyle.Keys;

    /// <summary>The song's loudness from left to right. V gives the loudest moment between two places, 0 to 1.</summary>
    public static Geometry Song(SeekStyle style, double w, double h, Func<double, double, double> V)
    {
        var a = new Shapes(); double mid = h / 2;
        void Each(double step, Action<int, double, double, double> f) { int n = Max(1, (int)Round(w / step)); double s = w / n; for (int i = 0; i < n; i++) f(i, (i + 0.5) * s, s, V(i * s, (i + 1) * s)); }
        double Soft(double x, double r = 5) => (V(x - r * 1.5, x - r * 0.5) + 2 * V(x - r / 2, x + r / 2) + V(x + r * 0.5, x + r * 1.5)) / 4;
        List<Point> Curve(Func<double, double> y, double step = 3) { var p = new List<Point>(); for (double x = 0; x < w; x += step) p.Add(new(x, y(x))); p.Add(new(w, y(w))); return p; }
        switch (style)
        {
            case SeekStyle.Bars: Each(4, (i, x, s, v) => { double t = Max(2.5, v * h); a.Rect(x - 1.25, mid - t / 2, 2.5, t); }); break;
            case SeekStyle.Thin: Each(3, (i, x, s, v) => { double t = Max(2.5, v * h); a.Rect(x - 0.5, mid - t / 2, 1, t); }); break;
            case SeekStyle.Blocks: Each(8, (i, x, s, v) => { double t = Max(4, Round(v * h / 5) * 5); a.Rect(x - 3, mid - t / 2, 6, t); }); break;
            case SeekStyle.Line: a.Pill(0, mid - 2, w, 4); break;
            case SeekStyle.Dots: Each(7, (i, x, s, v) => { int n = (int)(v * (mid - 1.7) / 6.5); for (int k = -n; k <= n; k++) a.Dot(x, mid + k * 6.5, 1.7); }); break;
            case SeekStyle.Shape: { var p = Curve(x => mid - Max(1.2, Soft(x, 3) * mid)); var q = p.Select(t => new Point(t.X, h - t.Y)).Reverse(); a.Poly([.. p, .. q]); break; }

            case SeekStyle.Hills: { var p = Curve(x => h - 1 - Max(1.2, Soft(x, 6) * (h - 1))); a.Poly([.. p, new(w, h), new(0, h)]); break; }
            case SeekStyle.Pines: Each(12, (i, x, s, v) => a.Pine(x, h, 6 + v * (h - 6), s * 1.05)); break;
            case SeekStyle.Skyline: { double x = 0; for (int i = 0; x < w - 3; i++) { double q = Min(w - x, 7 + 7 * Hash(i)), v = V(x, x + q), t = 5 + v * (h - 8), top = h - t; a.Rect(x, top, q - 1.4, t); if (Hash(i, 1) > 0.72) a.Rect(x + q / 2 - 1.2, top - 3, 1.2, 3.5); for (double y = top + 3; y < h - 3; y += 4.5) for (double k = x + 1.6; k < x + q - 3; k += 3.4) if (Hash((int)(k * 7), (int)y) > 0.35) a.Gap(k, y, 1.5, 2); x += q; } break; }
            case SeekStyle.Peaks: { var p = new List<Point> { new(0, h), new(0, h - 2) }; Each(9, (i, x, s, v) => { p.Add(new(x + (Hash(i) - 0.5) * s * 0.5, h - 2 - v * (h - 2))); p.Add(new(x + s / 2, h - 2 - v * h * 0.45)); }); p.Add(new(w, h)); a.Poly(p.ToArray()); break; }
            case SeekStyle.Keys: Each(9, (i, x, s, v) => { double t = 8 + v * (h - 8); int k = i % 7; a.Rect(x - s / 2 + 0.5, h - t, s - 1, t); if (k is 1 or 2 or 4 or 5 or 6) a.Gap(x - s / 2 + 0.5, h - t, s * 0.24, t * 0.56); if (k is 0 or 1 or 3 or 4 or 5) a.Gap(x + s / 2 - 0.5 - s * 0.24, h - t, s * 0.24, t * 0.56); }); break;
            case SeekStyle.Notes: for (int i = 0; i < 5; i++) a.Rect(0, 5 + i * (h - 10) / 4 - 0.4, w, 0.8); Each(15, (i, x, s, v) => { double y = h - 4 - v * (h - 9); a.Oval(x, y, 3.4, 2.6); bool up = y > mid; a.Rect(up ? x + 2.4 : x - 3.4, up ? y - 13 : y, 1.1, 13); if (i % 4 == 2) a.Tri(up ? x + 2.4 : x - 3.4, up ? y - 13 : y + 13, up ? x + 7 : x + 1, up ? y - 7 : y + 7, up ? x + 2.4 : x - 3.4, up ? y - 9 : y + 9); }); break;
            case SeekStyle.Stations: a.Rect(0, mid - 1.6, w, 3.2); Each(24, (i, x, s, v) => { double r = 3.4 + v * 7.4; a.Oval(x, mid, r, r); a.Oval(x, mid, r - 2, r - 2, true); }); break;
            case SeekStyle.Bricks: { int rows = (int)(h / 6.2); Each(12, (i, x, s, v) => { int n = 1 + (int)(v * (rows - 0.01)); for (int k = 0; k < n; k++) a.Rect(Max(0, x - s / 2 + ((k & 1) == 0 ? 0 : s / 2 - 0.5)), h - 6.2 * (k + 1) + 1.2, Min(s - 1.3, w - (x - s / 2 + (k & 1) * s / 2)), 5); }); break; }
            case SeekStyle.Stitches: Each(9, (i, x, s, v) => { int n = 1 + (int)(v * (h - 7) / 5.4); double top = mid + n * 5.4 / 2; for (int k = 0; k < n; k++) { double y = top - k * 5.4; a.Leaf(x - 0.2, y + 1, x - s * 0.44, y - 5.6, 1.6); a.Leaf(x + 0.2, y + 1, x + s * 0.44, y - 5.6, 1.6); } }); break;
            case SeekStyle.Heartbeat: { var p = new List<Point> { new(0, mid) }; Each(11, (i, x, s, v) => { p.Add(new(x - s * 0.3, mid)); p.Add(new(x - s * 0.1, mid - 1 - v * (mid - 2))); p.Add(new(x + s * 0.12, mid + 1 + v * (mid - 2) * 0.8)); p.Add(new(x + s * 0.3, mid)); }); p.Add(new(w, mid)); a.Path(p, 1.5); break; }
            case SeekStyle.Bubbles: { double x = 0; for (int i = 0; x < w - 4; i++) { double v = V(x, x + 12), r = Min(1.6 + v * (mid - 2.5), (w - x) / 2), y = mid + (Hash(i) - 0.5) * 2 * (mid - r); a.Ring(x + r, y, r, 1.4); if (r > 6) a.Dot(x + r * 0.6, y - r * 0.4, 1.3); x += r * 1.75; } break; }
            case SeekStyle.Beads: { a.Rect(0, mid - 0.6, w, 1.2); double x = 1; for (int i = 0; x < w - 4; i++) { double v = V(x, x + 10), r = Min(1.7 + v * (mid - 3.5) * (i % 3 == 0 ? 1 : 0.62), (w - x) / 2); if (i % 3 == 1) a.Poly(new(x, mid), new(x + r, mid - r), new(x + 2 * r, mid), new(x + r, mid + r)); else a.Dot(x + r, mid, r); x += 2 * r + 2; } break; }
            case SeekStyle.Drips: a.Rect(0, 0, w, 2.4); Each(6.4, (i, x, s, v) => { double q = 2 + 1.4 * Hash(i); a.Pill(x - q / 2, 0, q, 4 + v * (h - 4)); }); break;
            case SeekStyle.Halftone: Each(5.6, (i, x, s, v) => { for (int k = -3; k <= 3; k++) { double r = Clamp(v * 4.4 - Abs(k) + 0.32, 0, 1) * 2.6; if (r > 0.45) a.Dot(x, mid + k * 5 + ((i & 1) == 0 ? 0 : 0.01), r); } }); break;
            case SeekStyle.Chevrons: Each(7.5, (i, x, s, v) => { double t = 2.5 + v * (mid - 2.5), q = Min(t * 0.55, 5); a.Poly(new(x - q / 2 - 1.2, mid - t), new(x - q / 2 + 1.2, mid - t), new(x + q / 2 + 1.2, mid), new(x - q / 2 + 1.2, mid + t), new(x - q / 2 - 1.2, mid + t), new(x + q / 2 - 1.2, mid)); }); break;
            case SeekStyle.Twist: { double k = 2 * PI / 36; double A(double x) => 1.6 + Soft(x, 6) * (mid - 3); a.Path(Curve(x => mid + A(x) * Sin(x * k), 2), 1.9); a.Path(Curve(x => mid - A(x) * Sin(x * k), 2), 1.9); for (double x = 4.5; x < w; x += 4.5) { double y = Abs(A(x) * Sin(x * k)); a.Rect(x - 0.4, mid - y, 0.8, 2 * y); } break; }
            case SeekStyle.Arcs: Each(13, (i, x, s, v) => { double r = 2 + v * (h - 4); a.Arc(x, h - 1, s * 0.5, r, PI, 2 * PI, 1.6); a.Arc(x, h - 1, s * 0.27, r * 0.55, PI, 2 * PI, 1.5); }); break;
            case SeekStyle.Cubes: Each(13, (i, x, s, v) => { double r = s * 0.46, q = r * 0.5, t = 1 + v * (h - 2 * q - 3), top = h - q - t; a.Poly(new(x, top - q), new(x + r, top), new(x, top + q), new(x - r, top)); a.Poly(new(x - r, top + 1.1), new(x - 0.6, top + q + 1.1), new(x - 0.6, h), new(x - r, h - q)); a.Poly(new(x + 0.4, top + q + 1.1), new(x + r, top + 1.1), new(x + r, h - q), new(x + 0.4, h)); double lx = x + 1.3, rx = x + r - 0.9, k = q / r; if (t > 3.5) a.Hole(new(lx, top + q + 2.1 - (lx - x) * k), new(rx, top + 2.1 + (x + r - rx) * k), new(rx, h - q - 1 + (x + r - rx) * k), new(lx, h - 1 - (lx - x) * k)); }); break;
            case SeekStyle.Film: a.Rect(0, 0, w, 6); a.Rect(0, h - 6, w, 6); for (double x = 2.5; x < w - 3; x += 6.5) { a.Gap(x, 1.6, 3, 2.8); a.Gap(x, h - 4.4, 3, 2.8); } Each(14, (i, x, s, v) => { double t = Max(2, v * (h - 15)); a.Rect(x - s / 2 + 1, mid - t / 2, s - 2, t); }); break;
            case SeekStyle.Ruler: a.Rect(0, h - 1.6, w, 1.6); Each(4.4, (i, x, s, v) => { double t = (i % 5 == 0 ? 7 : 3) + v * (h - 11) * (i % 5 == 0 ? 1 : 0.72); a.Rect(x - (i % 5 == 0 ? 1 : 0.6), h - 1 - t, i % 5 == 0 ? 2 : 1.2, t); }); break;
            case SeekStyle.Rope: Each(6, (i, x, s, v) => { double t = 2.2 + v * (mid - 2.2), q = Min(4, t * 0.6); a.Poly(new(x - q - 1.7, mid + t), new(x - q + 1.1, mid + t), new(x + q + 1.7, mid - t), new(x + q - 1.1, mid - t)); }); break;
            case SeekStyle.Moons: Each(19, (i, x, s, v) => { a.Ring(x, mid, 7.4, 0.9); a.Moon(x, mid, 7.4, 0.08 + v * 0.92); }); break;
            case SeekStyle.Leaves: { double Y(double x) => mid + 2 * Sin(x * 0.05); a.Path(Curve(Y, 6), 1.2); Each(8, (i, x, s, v) => a.Leaf(x - 3, Y(x), x + 3 + 3 * v, Y(x) + ((i & 1) == 0 ? -1 : 1) * (3.5 + v * (mid - 4)), 1.2 + 1.7 * v)); break; }
            case SeekStyle.Flames: Each(9, (i, x, s, v) => a.Flame(x, h, 4 + v * (h - 4), s * 1.05, (Hash(i) - 0.5) * 7)); break;
            case SeekStyle.Threads: foreach (double k in new[] { 1.0, 0.6, 0.22 }) { a.Path(Curve(x => mid - 0.6 - Soft(x, 5) * (mid - 1.6) * k, 3), 1.1); a.Path(Curve(x => mid + 0.6 + Soft(x, 5) * (mid - 1.6) * k, 3), 1.1); } break;
            case SeekStyle.Pixels: Each(4.8, (i, x, s, v) => { int n = 1 + (int)(v * (h / 4.8 - 1)); for (int k = 0; k < n; k++) a.Rect(x - s / 2 + 0.5, h - (k + 1) * 4.8 + 0.5, s - 1, 3.8); }); break;
            case SeekStyle.Triangles: Each(9, (i, x, s, v) => { double t = 2 + v * (h - 3), q = s * 0.62; if ((i & 1) == 0) a.Tri(x - q, mid + t / 2, x + q, mid + t / 2, x, mid - t / 2); else a.Tri(x - q + 1.3, mid - t / 2, x + q - 1.3, mid - t / 2, x, mid + t / 2 - 1.3); }); break;
            case SeekStyle.Hive: Each(9.4, (i, x, s, v) => { for (int k = 0; k < 4; k++) { if (k > 0 && v * 4.3 < k) break; double r = s * 0.53, cx = x + ((k & 1) == 0 ? -s / 4 : s / 4), cy = h - r - k * r * 1.62; var p = new Point[6]; for (int j = 0; j < 6; j++) { double t = PI / 6 + j * PI / 3; p[j] = new(cx + r * 0.88 * Cos(t), cy + r * 0.88 * Sin(t)); } a.Poly(p); } }); break;
            case SeekStyle.Slats: Each(5, (i, x, s, v) => { int n = 1 + (int)(v * 4.4); for (int k = -(n - 1); k <= n - 1; k++) if (Abs(k) * 4.4 < mid - 1) a.Rect(x - s / 2, mid + k * 4.4 - 0.8, s + 0.1, 1.6); }); break;
            case SeekStyle.Stars: { var p = new List<Point>(); Each(16, (i, x, s, v) => { double y = mid + ((i & 1) == 0 ? -1 : 1) * v * (mid - 7); p.Add(new(x, y)); a.Star(x, y, 2.6 + 5 * v, 5, 0.45); }); a.Path(p, 0.8); break; }
            case SeekStyle.Flowers: a.Rect(0, mid - 0.5, w, 1); Each(18, (i, x, s, v) => { double r = 1.5 + 2 * v; for (int k = 0; k < 6; k++) { double t = k * PI / 3; a.Dot(x + Cos(t) * r * 1.5, mid + Sin(t) * r * 1.5, r * 0.86); } }); break;
            case SeekStyle.Crystals: Each(7.4, (i, x, s, v) => { double t = 2.5 + v * (mid - 2.5), q = s * 0.4, l = (Hash(i) - 0.5) * 5; a.Poly(new(x + l * 0.6, mid - t), new(x + q, mid - t * 0.2), new(x - l * 0.6, mid + t), new(x - q, mid + t * 0.2)); }); break;
            case SeekStyle.Suits: Each(16, (i, x, s, v) => a.Suit(i, x, mid, 3 + v * 5)); break;
            case SeekStyle.Steps: { var p = new List<Point> { new(0, h) }; Each(12, (i, x, s, v) => { double y = h - 2 - v * (h - 3); p.Add(new(x - s / 2, y)); p.Add(new(x + s / 2, y)); }); p.Add(new(w, h)); a.Poly(p.ToArray()); break; }
        }
        return a.Done();
    }
}
