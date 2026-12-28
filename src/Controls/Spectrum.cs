using System.Windows;
using System.Windows.Media;
using Tonearm.Core;

namespace Tonearm.Controls;

/// <summary>A small graph that follows the music, drawn the way the current design does it.</summary>
public class Spectrum : FrameworkElement
{
    const int N = 44;
    readonly float[] now = new float[N]; readonly double[] shown = new double[N]; double time;
    public static readonly DependencyProperty FillProperty = DependencyProperty.Register(nameof(Fill), typeof(Brush), typeof(Spectrum), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
    public Brush Fill { get => (Brush)GetValue(FillProperty); set => SetValue(FillProperty, value); }

    public Spectrum() => Theme.Worn += _ => InvalidateVisual();

    public void Update()
    {
        if (!IsVisible) return;
        Engine.Spectrum(now); bool moving = false;
        for (int i = 0; i < N; i++)
        {
            double o = shown[i]; shown[i] = now[i] > o ? o + (now[i] - o) * 0.55 : Math.Max(now[i], o - 0.035);
            moving |= Math.Abs(shown[i] - o) > 0.001;
        }
        if (moving) { time += 0.033; InvalidateVisual(); }
    }

    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight; if (w < 8 || h < 4) return;
        Graphs.Dance(dc, Theme.Look?.Design.Meter ?? Meter.Bars, w, h, shown, Fill, time);
    }
}
