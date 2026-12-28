using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Tonearm.Controls;

/// <summary>
/// Wheel and touchpad scrolling for every scroll area in the app. WPF moves a fixed distance per wheel message, however
/// small the movement was, so touchpads (many tiny messages) race and wheels jump. Here distance follows the actual
/// movement, the view glides there, and scrolling quickly on purpose covers more ground.
/// </summary>
public static class SmoothScroll
{
    const double Click = 56;                       // px per wheel click at the usual Windows setting of 3 lines: one song row
    const double SpeedWindow = 0.25;               // seconds over which scrolling speed is judged
    const double SlowSpeed = 8, FastSpeed = 30;    // clicks per second where the boost starts and where it is full
    const double WheelBoost = 3.5, PadBoost = 2.5; // touchpads already report faster fingers as larger movements

    sealed class Glide(ScrollViewer view)
    {
        double position, target, ease, sent, seen, speed; int lastInput; bool running, following; TimeSpan frame; long clock;

        public void Wheel(int delta, int time)
        {
            double clicks = delta / 120.0; bool pad = Math.Abs(delta) < 120;
            if (!running || following || Math.Sign(target - position) == Math.Sign(delta)) { Rest(); if (running) speed = 0; } // new, or turned round: answer at once
            speed = speed * Math.Exp(-Math.Max(0, unchecked(time - lastInput)) / 1000.0 / SpeedWindow) + Math.Abs(clicks) / SpeedWindow; lastInput = time;
            double boost = 1 + Math.Clamp((speed - SlowSpeed) / (FastSpeed - SlowSpeed), 0, 1) * ((pad ? PadBoost : WheelBoost) - 1);
            int lines = SystemParameters.WheelScrollLines;
            double step = lines < 0 ? view.ViewportHeight * 0.9 : Click * lines / 3 * boost;
            following = false; Go(target - clicks * step, pad ? 0.035 : 0.075);
        }

        public void To(double y, double seconds) { if (!running) Rest(); following = true; Go(y, seconds); }
        public void By(double px) { if (!running || following) Rest(); following = false; Go(target + px, 0.075); }
        public void Stop() { if (!running) return; running = false; CompositionTarget.Rendering -= Step; }

        void Rest() => position = target = view.VerticalOffset;

        void Go(double y, double seconds)
        {
            target = Math.Clamp(y, 0, view.ScrollableHeight); ease = seconds;
            if (!SystemParameters.ClientAreaAnimation) { Stop(); view.ScrollToVerticalOffset(target); return; }
            if (running) return;
            running = true; sent = seen = view.VerticalOffset; clock = Stopwatch.GetTimestamp(); CompositionTarget.Rendering += Step;
        }

        void Step(object? s, EventArgs e)
        {
            var t = ((RenderingEventArgs)e).RenderingTime; if (t == frame) return; // WPF can raise this twice for one frame
            frame = t;
            double now = view.VerticalOffset;
            // Moved by something else (scroll bar, keyboard, a jump to a song): that wins.
            if (!view.IsVisible || (Math.Abs(now - sent) > 3 && Math.Abs(now - seen) > 0.5)) { Stop(); return; }
            double dt = Math.Min(Stopwatch.GetElapsedTime(clock).TotalSeconds, 0.05); clock = Stopwatch.GetTimestamp();
            target = Math.Clamp(target, 0, view.ScrollableHeight);
            position += (target - position) * (1 - Math.Exp(-dt / ease));
            bool done = Math.Abs(target - position) < 0.5; if (done) position = target;
            double dpi = VisualTreeHelper.GetDpi(view).DpiScaleY;
            seen = now; sent = done ? target : Math.Round(position * dpi) / dpi; // whole screen pixels keep moving text sharp
            view.ScrollToVerticalOffset(sent);
            if (done) Stop();
        }
    }

    static readonly DependencyProperty GlideProperty = DependencyProperty.RegisterAttached("Glide", typeof(Glide), typeof(SmoothScroll));
    static Glide For(ScrollViewer v) { if (v.GetValue(GlideProperty) is Glide g) return g; g = new Glide(v); v.SetValue(GlideProperty, g); return g; }

    /// <summary>Takes over the wheel in every scroll area. Call once at startup.</summary>
    public static void Enable() => EventManager.RegisterClassHandler(typeof(ScrollViewer), UIElement.MouseWheelEvent, new MouseWheelEventHandler((s, e) =>
    {
        var v = (ScrollViewer)s;
        if (e.Handled || e.Delta == 0 || v.ScrollableHeight <= 0) return;
        For(v).Wheel(e.Delta, e.Timestamp); e.Handled = true;
    }));

    /// <summary>Glides to a position; <paramref name="ease"/> is roughly a quarter of the time it takes.</summary>
    public static void To(ScrollViewer v, double y, double ease = 0.13) => For(v).To(y, ease);
    public static void By(ScrollViewer v, double px) => For(v).By(px);
    public static void Stop(ScrollViewer v) => For(v).Stop();
}
