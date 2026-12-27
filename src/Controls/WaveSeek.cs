using System.Globalization;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Tonearm.Core;

namespace Tonearm.Controls;

/// <summary>Seek bar drawn as the song's own loudness. Click or drag anywhere to go there.</summary>
public class WaveSeek : RangeBase
{
    float[]? peaks; StreamGeometry? bars; Size barsFor; double hover = -1; bool drag; double dragAt;
    public event Action<double>? SeekTo;

    public static readonly DependencyProperty PlayedProperty = Brush(nameof(Played)), RestProperty = Brush(nameof(Rest)), TipBackProperty = Brush(nameof(TipBack)), TipTextProperty = Brush(nameof(TipText));
    static DependencyProperty Brush(string n) => DependencyProperty.Register(n, typeof(Brush), typeof(WaveSeek), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
    public Brush Played { get => (Brush)GetValue(PlayedProperty); set => SetValue(PlayedProperty, value); }
    public Brush Rest { get => (Brush)GetValue(RestProperty); set => SetValue(RestProperty, value); }
    public Brush TipBack { get => (Brush)GetValue(TipBackProperty); set => SetValue(TipBackProperty, value); }
    public Brush TipText { get => (Brush)GetValue(TipTextProperty); set => SetValue(TipTextProperty, value); }

    public WaveSeek() { Cursor = Cursors.Hand; Focusable = true; SmallChange = 5; LargeChange = 30; ClipToBounds = false; }

    public void SetPeaks(float[]? p) { peaks = p; bars = null; InvalidateVisual(); }

    protected override void OnValueChanged(double o, double n) { base.OnValueChanged(o, n); InvalidateVisual(); }
    protected override void OnMaximumChanged(double o, double n) { base.OnMaximumChanged(o, n); InvalidateVisual(); }
    double At(Point p) => ActualWidth > 0 ? Math.Clamp(p.X / ActualWidth, 0, 1) : 0;

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e) { if (Maximum <= 0) return; Focus(); drag = true; dragAt = At(e.GetPosition(this)); CaptureMouse(); InvalidateVisual(); e.Handled = true; }
    protected override void OnMouseMove(MouseEventArgs e) { hover = At(e.GetPosition(this)); if (drag) dragAt = hover; InvalidateVisual(); }
    protected override void OnMouseLeave(MouseEventArgs e) { if (!drag) hover = -1; InvalidateVisual(); }
    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        if (!drag) return;
        drag = false; ReleaseMouseCapture(); if (!IsMouseOver) hover = -1;
        SeekTo?.Invoke(dragAt * Maximum); InvalidateVisual();
    }
    protected override void OnLostMouseCapture(MouseEventArgs e) { drag = false; InvalidateVisual(); }

    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight; if (w < 8 || h < 4) return;
        dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
        if (bars == null || barsFor != RenderSize) Build(w, h);
        double at = drag ? dragAt : Maximum > 0 ? Math.Clamp(Value / Maximum, 0, 1) : 0;
        dc.DrawGeometry(Rest, null, bars);
        dc.PushClip(new RectangleGeometry(new Rect(0, 0, w * at, h))); dc.DrawGeometry(Played, null, bars); dc.Pop();
        if (hover >= 0 && Maximum > 0)
        {
            double x = Math.Round((drag ? dragAt : hover) * w);
            dc.DrawRectangle(TipText, null, new Rect(Math.Min(x, w - 1.5), 0, 1.5, h));
            var ft = new FormattedText(Track.Clock((drag ? dragAt : hover) * Maximum), CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface(FontFamily, FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal), 12, TipText, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            double tw = ft.Width + 14, tx = Math.Clamp(x - tw / 2, 0, Math.Max(0, w - tw));
            dc.DrawRoundedRectangle(TipBack, null, new Rect(tx, -26, tw, 22), 5, 5); dc.DrawText(ft, new Point(tx + 7, -26 + (22 - ft.Height) / 2));
        }
        if (IsKeyboardFocused) dc.DrawRoundedRectangle(null, new Pen(Played, 1.5), new Rect(-4, -2, w + 8, h + 4), 6, 6);
    }
    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e) { base.OnGotKeyboardFocus(e); InvalidateVisual(); }
    protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e) { base.OnLostKeyboardFocus(e); InvalidateVisual(); }

    void Build(double w, double h)
    {
        const double bw = 2.5, gap = 1.5;
        var g = new StreamGeometry(); int n = Math.Max(1, (int)((w + gap) / (bw + gap)));
        using (var c = g.Open())
            for (int i = 0; i < n; i++)
            {
                double v = 0.0;
                if (peaks is { Length: > 0 } p)
                {
                    int a = (int)((double)i / n * p.Length), b = Math.Max(a + 1, (int)((double)(i + 1) / n * p.Length));
                    for (int k = a; k < b && k < p.Length; k++) v = Math.Max(v, p[k]);
                    v = Math.Pow(v, 1.35); // more shape in loud modern masters
                }
                double bh = Math.Max(2.5, v * h), x = i * (bw + gap), y = (h - bh) / 2;
                c.BeginFigure(new Point(x, y), true, true); c.LineTo(new Point(x + bw, y), false, false); c.LineTo(new Point(x + bw, y + bh), false, false); c.LineTo(new Point(x, y + bh), false, false);
            }
        g.Freeze(); bars = g; barsFor = RenderSize;
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new Peer(this);
    class Peer(WaveSeek o) : RangeBaseAutomationPeer(o), System.Windows.Automation.Provider.IRangeValueProvider
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Slider;
        public override object GetPattern(PatternInterface p) => p == PatternInterface.RangeValue ? this : base.GetPattern(p);
        void System.Windows.Automation.Provider.IRangeValueProvider.SetValue(double v) => o.SeekTo?.Invoke(v);
        bool System.Windows.Automation.Provider.IRangeValueProvider.IsReadOnly => false;
        double System.Windows.Automation.Provider.IRangeValueProvider.Value => o.Value;
        double System.Windows.Automation.Provider.IRangeValueProvider.Maximum => o.Maximum;
        double System.Windows.Automation.Provider.IRangeValueProvider.Minimum => o.Minimum;
        double System.Windows.Automation.Provider.IRangeValueProvider.LargeChange => o.LargeChange;
        double System.Windows.Automation.Provider.IRangeValueProvider.SmallChange => o.SmallChange;
    }
}
