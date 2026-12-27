using System.Globalization;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Tonearm.Core;

namespace Tonearm.Controls;

/// <summary>
/// A turntable-style fader for percentages. 100 sits in the middle; the scale is logarithmic either
/// side of it so every step feels alike. Drag for whole percents, hold Shift while dragging for tenths.
/// </summary>
public class Fader : RangeBase
{
    static readonly double[] Marks = [400, 300, 200, 150, 125, 100, 75, 50, 38, 25, 15, 10];
    bool drag; double grab;
    public event Action<double>? Changed;

    public static readonly DependencyProperty TrackBrushProperty = B(nameof(TrackBrush)), FillProperty = B(nameof(Fill)), KnobProperty = B(nameof(Knob)), LabelProperty = B(nameof(Label));
    static DependencyProperty B(string n) => DependencyProperty.Register(n, typeof(Brush), typeof(Fader), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
    public Brush TrackBrush { get => (Brush)GetValue(TrackBrushProperty); set => SetValue(TrackBrushProperty, value); }
    public Brush Fill { get => (Brush)GetValue(FillProperty); set => SetValue(FillProperty, value); }
    public Brush Knob { get => (Brush)GetValue(KnobProperty); set => SetValue(KnobProperty, value); }
    public Brush Label { get => (Brush)GetValue(LabelProperty); set => SetValue(LabelProperty, value); }

    public Fader() { Minimum = Player.Min; Maximum = Player.Max; Value = 100; SmallChange = 1; LargeChange = 10; Focusable = true; Cursor = Cursors.Hand; }

    // 0 = bottom (10 %), 0.5 = 100 %, 1 = top (400 %)
    static double Pos(double v) => v >= 100 ? 0.5 + 0.5 * Math.Log(v / 100) / Math.Log(4) : 0.5 + 0.5 * Math.Log(v / 100) / Math.Log(10);
    static double Val(double p) => p >= 0.5 ? 100 * Math.Pow(4, (p - 0.5) * 2) : 100 * Math.Pow(10, (p - 0.5) * 2);
    const double Pad = 13, X = 26;
    double Y(double v) => Pad + (1 - Pos(v)) * (ActualHeight - 2 * Pad);

    protected override void OnValueChanged(double o, double n) { base.OnValueChanged(o, n); InvalidateVisual(); }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        Focus(); var p = e.GetPosition(this); e.Handled = true;
        double ky = Y(Value);
        if (p.X > X + 18) { var m = Marks.MinBy(v => Math.Abs(Y(v) - p.Y)); if (Math.Abs(Y(m) - p.Y) < 10) { Changed?.Invoke(m); return; } }
        grab = Math.Abs(p.Y - ky) <= 12 ? p.Y - ky : 0;
        drag = true; CaptureMouse(); Go(p.Y);
    }
    protected override void OnMouseMove(MouseEventArgs e) { if (drag) Go(e.GetPosition(this).Y); }
    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e) { drag = false; ReleaseMouseCapture(); }
    protected override void OnLostMouseCapture(MouseEventArgs e) => drag = false;

    void Go(double y)
    {
        double p = 1 - (y - grab - Pad) / Math.Max(1, ActualHeight - 2 * Pad);
        bool fine = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);
        if (!fine && Math.Abs(p - 0.5) < 0.012) p = 0.5; // light detent at 100
        Changed?.Invoke(Math.Round(Val(Math.Clamp(p, 0, 1)), fine ? 1 : 0));
    }

    protected override void OnMouseWheel(MouseWheelEventArgs e) { Changed?.Invoke(Math.Round(Value) + Math.Sign(e.Delta)); e.Handled = true; }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        double? v = e.Key switch { Key.Up or Key.Right => Value + 1, Key.Down or Key.Left => Value - 1, Key.PageUp => Value + 10, Key.PageDown => Value - 10, Key.Home => 100, _ => null };
        if (v is { } x) { Changed?.Invoke(x); e.Handled = true; }
    }
    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e) { base.OnGotKeyboardFocus(e); InvalidateVisual(); }
    protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e) { base.OnLostKeyboardFocus(e); InvalidateVisual(); }

    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight; if (h < 60) return;
        dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
        double y = Y(Value), mid = Y(100), dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        dc.DrawRoundedRectangle(TrackBrush, null, new Rect(X - 2.5, Pad, 5, h - 2 * Pad), 2.5, 2.5);
        if (Math.Abs(y - mid) > 0.5) dc.DrawRoundedRectangle(Fill, null, new Rect(X - 2.5, Math.Min(y, mid), 5, Math.Abs(y - mid)), 2.5, 2.5);
        var face = new Typeface(FontFamily, FontStyles.Normal, FontWeights.Medium, FontStretches.Normal);
        foreach (var m in Marks)
        {
            double my = Math.Round(Y(m)); bool on = Math.Abs(Value - m) < 0.05, main = m == 100;
            dc.DrawRectangle(on ? Fill : TrackBrush, null, new Rect(X + 20, my - (main ? 1 : 0.5), main ? 12 : 7, main ? 2 : 1));
            var t = new FormattedText(m.ToString("0"), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, 12, on ? Fill : Label, dpi);
            dc.DrawText(t, new Point(X + 37, my - t.Height / 2));
        }
        dc.DrawRoundedRectangle(Knob, IsKeyboardFocused ? new Pen(Fill, 2) : null, new Rect(X - 17, y - 10, 34, 20), 5, 5);
        dc.DrawRectangle(Fill, null, new Rect(X - 11, y - 1, 22, 2));
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new Peer(this);
    class Peer(Fader o) : RangeBaseAutomationPeer(o), System.Windows.Automation.Provider.IRangeValueProvider
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Slider;
        public override object GetPattern(PatternInterface p) => p == PatternInterface.RangeValue ? this : base.GetPattern(p);
        void System.Windows.Automation.Provider.IRangeValueProvider.SetValue(double v) => o.Changed?.Invoke(v);
        bool System.Windows.Automation.Provider.IRangeValueProvider.IsReadOnly => false;
        double System.Windows.Automation.Provider.IRangeValueProvider.Value => o.Value;
        double System.Windows.Automation.Provider.IRangeValueProvider.Maximum => o.Maximum;
        double System.Windows.Automation.Provider.IRangeValueProvider.Minimum => o.Minimum;
        double System.Windows.Automation.Provider.IRangeValueProvider.LargeChange => o.LargeChange;
        double System.Windows.Automation.Provider.IRangeValueProvider.SmallChange => o.SmallChange;
    }
}
