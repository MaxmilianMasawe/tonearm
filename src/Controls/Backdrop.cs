using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Tonearm.Core;

namespace Tonearm.Controls;

/// <summary>The surface behind the whole window, painted in the design of the current cover at the window's own resolution. Fades from song to song.</summary>
public class Backdrop : Grid
{
    readonly DispatcherTimer settle = new() { Interval = TimeSpan.FromMilliseconds(200) }; int turn;

    public Backdrop()
    {
        IsHitTestVisible = false; ClipToBounds = true;
        Theme.Worn += Wear; Unloaded += (_, _) => { Theme.Worn -= Wear; settle.Stop(); };
        settle.Tick += (_, _) => { settle.Stop(); Paint(false); };
        SizeChanged += (_, _) => { if (Children.Count == 0) Paint(false); else { settle.Stop(); settle.Start(); } }; // while the window is being resized the old picture stretches
    }

    void Wear(Look look) => Paint(true);

    async void Paint(bool fade)
    {
        if (Theme.Look is not { } look || ActualWidth < 8 || ActualHeight < 8) return;
        int mine = ++turn; double s = VisualTreeHelper.GetDpi(this).DpiScaleX; int w = (int)Math.Round(ActualWidth * s), h = (int)Math.Round(ActualHeight * s);
        var picture = await Task.Run(() => Core.Canvas.Render(look, w, h, s)); if (mine == turn) Show(picture, fade);
    }

    void Show(BitmapSource picture, bool fade)
    {
        var layer = new Image { Source = picture, Stretch = Stretch.Fill }; RenderOptions.SetBitmapScalingMode(layer, BitmapScalingMode.Linear);
        while (Children.Count > 2) Children.RemoveAt(0); // skipping quickly through songs
        Children.Add(layer);
        if (!fade || Children.Count == 1 || !SystemParameters.ClientAreaAnimation) { Children.RemoveRange(0, Children.Count - 1); return; }
        var a = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(700)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut } };
        a.Completed += (_, _) => { int i = Children.IndexOf(layer); if (i > 0) Children.RemoveRange(0, i); };
        layer.BeginAnimation(OpacityProperty, a);
    }
}
