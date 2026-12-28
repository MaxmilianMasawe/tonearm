using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Tonearm.Core;

namespace Tonearm.Controls;

/// <summary>Album art with rounded corners. Songs without art get a sleeve drawn from their name.</summary>
public class CoverView : FrameworkElement
{
    public static readonly DependencyProperty CoverKeyProperty = Reg<string?>(nameof(CoverKey), null);
    public static readonly DependencyProperty SeedProperty = Reg(nameof(Seed), "");
    public static readonly DependencyProperty RadiusProperty = Reg(nameof(Radius), 6.0);
    public static readonly DependencyProperty RoundProperty = Reg(nameof(Round), false);
    static DependencyProperty Reg<T>(string n, T d) => DependencyProperty.Register(n, typeof(T), typeof(CoverView), new FrameworkPropertyMetadata(d, FrameworkPropertyMetadataOptions.AffectsRender, (o, _) => ((CoverView)o).Load()));

    public string? CoverKey { get => (string?)GetValue(CoverKeyProperty); set => SetValue(CoverKeyProperty, value); }
    public string Seed { get => (string)GetValue(SeedProperty); set => SetValue(SeedProperty, value); }
    public double Radius { get => (double)GetValue(RadiusProperty); set => SetValue(RadiusProperty, value); }
    public bool Round { get => (bool)GetValue(RoundProperty); set => SetValue(RoundProperty, value); }

    BitmapSource? image; string? loaded; int loadedSize;

    public CoverView() { RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality); SizeChanged += (_, _) => Load(); }

    async void Load()
    {
        var key = CoverKey;
        double scale = PresentationSource.FromVisual(this)?.CompositionTarget?.TransformToDevice.M11 ?? 1;
        int want = (int)(ActualWidth * scale);
        int size = want <= 0 ? 0 : want <= 64 ? 64 : want <= 128 ? 128 : want <= 320 ? 320 : 800;
        if (size == 0 || (key == loaded && size == loadedSize)) return;
        if (key != loaded) image = null;
        loaded = key; loadedSize = size;
        if (key == null) { InvalidateVisual(); return; }
        image = Covers.Cached(key, size) ?? image; InvalidateVisual();
        var img = await Covers.Get(key, size);
        if (loaded == key && loadedSize == size) { image = img; InvalidateVisual(); }
    }

    protected override Size MeasureOverride(Size a) => new(double.IsInfinity(a.Width) ? 0 : a.Width, double.IsInfinity(a.Height) ? (double.IsInfinity(a.Width) ? 0 : a.Width) : a.Height);

    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight; if (w <= 0 || h <= 0) return;
        double r = Round ? Math.Min(w, h) / 2 : Radius;
        dc.PushClip(new RectangleGeometry(new Rect(0, 0, w, h), r, r));
        if (image != null)
        {
            double k = Math.Max(w / image.PixelWidth, h / image.PixelHeight), iw = image.PixelWidth * k, ih = image.PixelHeight * k;
            dc.DrawImage(image, new Rect((w - iw) / 2, (h - ih) / 2, iw, ih));
        }
        else Sleeve(dc, w, h, Seed ?? "");
        dc.Pop();
    }

    /// <summary>The drawn sleeve as a picture, so songs without art dress the app too.</summary>
    public static BitmapSource Sleeve(string seed)
    {
        var v = new DrawingVisual(); using (var dc = v.RenderOpen()) Sleeve(dc, 240, 240, seed);
        var b = new RenderTargetBitmap(240, 240, 96, 96, PixelFormats.Pbgra32); b.Render(v); b.Freeze(); return b;
    }

    static void Sleeve(DrawingContext dc, double w, double h, string seed)
    {
        var (hue, hash) = Theme.Seeded(seed);
        double hue2 = hue + (hash >> 9) % 3 switch { 0 => 40, 1 => 160, _ => -55 };
        Brush B(double l, double c, double hh) { var b = new SolidColorBrush(Oklch.To(l, c, hh)); b.Freeze(); return b; }
        dc.DrawRectangle(B(0.46, 0.085, hue), null, new Rect(0, 0, w, h));
        // a record half out of frame; where it sits and how it is cut depends on the name
        var (cx, cy) = ((hash >> 12) % 5) switch { 0 => (1.0, 1.0), 1 => (0.0, 1.0), 2 => (1.0, 0.35), 3 => (0.5, 1.0), _ => (0.0, 0.0) };
        var c = new Point(cx * w, cy * h);
        int rings = 3 + (int)((hash >> 17) % 3); double max = w * (0.72 + (hash >> 21) % 4 * 0.07);
        for (int i = 0; i < rings; i++)
        {
            double rr = max * (1 - (double)i / rings);
            dc.DrawEllipse(i % 2 == 0 ? B(0.34, 0.07, hue) : B(0.40, 0.08, hue), null, c, rr, rr);
        }
        double label = max / rings * 0.92;
        dc.DrawEllipse(B(0.78, 0.115, hue2), null, c, label, label);
        dc.DrawEllipse(B(0.30, 0.06, hue), null, c, label * 0.14, label * 0.14);
    }
}
