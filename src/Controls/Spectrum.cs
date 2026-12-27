using System.Windows;
using System.Windows.Media;
using Tonearm.Core;

namespace Tonearm.Controls;

/// <summary>Quiet row of bars that follows the music.</summary>
public class Spectrum : FrameworkElement
{
    const int N = 44;
    readonly float[] now = new float[N]; readonly double[] shown = new double[N];
    public static readonly DependencyProperty FillProperty = DependencyProperty.Register(nameof(Fill), typeof(Brush), typeof(Spectrum), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
    public Brush Fill { get => (Brush)GetValue(FillProperty); set => SetValue(FillProperty, value); }

    public void Update()
    {
        if (!IsVisible) return;
        Engine.Spectrum(now); bool moving = false;
        for (int i = 0; i < N; i++)
        {
            double o = shown[i]; shown[i] = now[i] > o ? o + (now[i] - o) * 0.55 : Math.Max(now[i], o - 0.035);
            moving |= Math.Abs(shown[i] - o) > 0.001;
        }
        if (moving) InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight, step = w / N, bw = Math.Max(2, step * 0.55);
        for (int i = 0; i < N; i++) { double b = Math.Max(2, shown[i] * h); dc.DrawRoundedRectangle(Fill, null, new Rect(i * step + (step - bw) / 2, h - b, bw, b), bw / 2, bw / 2); }
    }
}
