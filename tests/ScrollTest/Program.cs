// Drives the real app's song list and lyrics page with wheel and touchpad input and measures how they move.
// Run with TONEARM_DATA pointing at a throwaway profile whose library has a few hundred songs.
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Tonearm.Controls;

static class Program
{
    static int failed;
    static void Check(string name, bool ok, string info) { if (!ok) failed++; Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name,-52} {info}"); }

    static T? Find<T>(DependencyObject o, Func<T, bool>? want = null) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++)
        {
            var c = VisualTreeHelper.GetChild(o, i);
            if (c is UIElement { IsVisible: false }) continue;
            if (c is T t && (want == null || want(t))) return t;
            if (Find(c, want) is { } r) return r;
        }
        return null;
    }

    /// <summary>Sends wheel messages, then waits for things to settle. Returns distance moved, the largest single-frame step and frames that moved.</summary>
    static async Task<(double moved, double biggest, int frames, double ms)> Wheel(ScrollViewer v, int delta, int count, int gapMs, int settle = 700)
    {
        UIElement over = (UIElement)v.Content;
        double start = v.VerticalOffset, last = start, biggest = 0, lastMove = 0; int frames = 0; var clock = Stopwatch.StartNew();
        void Frame(object? s, EventArgs e) { double y = v.VerticalOffset, d = Math.Abs(y - last); if (d > 0.01) { frames++; biggest = Math.Max(biggest, d); lastMove = clock.Elapsed.TotalMilliseconds; } last = y; }
        CompositionTarget.Rendering += Frame;
        for (int i = 0; i < count; i++)
        {
            while (clock.Elapsed.TotalMilliseconds < i * gapMs) await Task.Delay(1);
            over.RaiseEvent(new MouseWheelEventArgs(Mouse.PrimaryDevice, Environment.TickCount, delta) { RoutedEvent = UIElement.PreviewMouseWheelEvent, Source = over });
            over.RaiseEvent(new MouseWheelEventArgs(Mouse.PrimaryDevice, Environment.TickCount, delta) { RoutedEvent = UIElement.MouseWheelEvent, Source = over });
        }
        await Task.Delay(settle);
        CompositionTarget.Rendering -= Frame;
        return (v.VerticalOffset - start, biggest, frames, lastMove);
    }

    static async Task Home(ScrollViewer v, double y = 0) { v.ScrollToVerticalOffset(y); await Task.Delay(350); }
    static string Say((double moved, double biggest, int frames, double ms) r) => $"{r.moved,7:0} px, biggest jump {r.biggest,4:0} px, {r.frames,3} frames, {r.ms,5:0} ms";

    static async Task Run(Window main)
    {
        await Task.Delay(1500);
        var list = Find<ScrollViewer>(main, s => s.ScrollableHeight > 5000)!;
        Console.WriteLine($"song list: {list.ExtentHeight:0} px tall, {list.ViewportHeight:0} px shown");

        var one = await Wheel(list, -120, 1, 0); Check("one wheel click: a short glide", one.moved is > 30 and < 90 && one.frames >= 5 && one.biggest < 30, Say(one));
        await Home(list);
        var slow = await Wheel(list, -120, 6, 300); Check("slow wheel: steady, about a row per click", slow.moved is > 200 and < 480, Say(slow));
        await Home(list);
        var pad = await Wheel(list, -8, 60, 10); Check("gentle touchpad swipe: small distance", pad.moved is > 100 and < 500, Say(pad));
        await Home(list);
        var fast = await Wheel(list, -120, 25, 30); Check("fast wheel: goes much further per click", fast.moved / 25 > 1.9 * slow.moved / 6, Say(fast));
        await Home(list);
        var flick = await Wheel(list, -60, 60, 10); Check("fast touchpad swipe: goes far", flick.moved / 60 / 60 > 1.9 * pad.moved / 60 / 8, Say(flick));

        await Home(list, 6000);
        double before = list.VerticalOffset; _ = Wheel(list, -120, 10, 20, 0); await Task.Delay(260); double turn = list.VerticalOffset;
        var back = await Wheel(list, 120, 2, 60); Check("turning round answers at once", list.VerticalOffset < turn + 60 && back.moved < 60, $"{before:0} -> {turn:0} -> {list.VerticalOffset:0}");

        await Home(list, 6000); _ = Wheel(list, -120, 10, 20, 0); await Task.Delay(230); list.ScrollToVerticalOffset(1000); await Task.Delay(500);
        Check("scroll bar or a jump wins over a glide", Math.Abs(list.VerticalOffset - 1000) < 5, $"at {list.VerticalOffset:0}");
        await Home(list, 50); await Wheel(list, 120, 5, 20); Check("stops exactly at the top", list.VerticalOffset == 0, $"at {list.VerticalOffset:0.##}");
        await Home(list, list.ScrollableHeight - 50); await Wheel(list, -120, 5, 20); Check("stops exactly at the bottom", Math.Abs(list.VerticalOffset - list.ScrollableHeight) < 0.6, $"{list.ScrollableHeight - list.VerticalOffset:0.##} px short");

        var words = new LyricsView(); var w = new Window { Content = words, Width = 700, Height = 700, Left = -4000, Top = 100, ShowActivated = false, ShowInTaskbar = false }; w.Show();
        words.Show(string.Join('\n', Enumerable.Range(0, 80).Select(i => $"[{i / 12:00}:{i % 12 * 5:00}.00] line {i}")), null); await Task.Delay(300);
        words.Tick(100); await Task.Delay(1500); double at = words.VerticalOffset; words.Tick(105); await Task.Delay(1500); double next = words.VerticalOffset;
        Check("lyrics glide to the next line", next - at is > 20 and < 90, $"{at:0} -> {next:0}");
        var nudge = await Wheel(words, -120, 1, 0); Check("one click on following lyrics: no jump", nudge.moved is > 30 and < 90 && nudge.biggest < 30, Say(nudge));
        words.Tick(106); await Task.Delay(3200); words.Tick(106.2); await Task.Delay(1500); Check("lyrics catch up again after a pause", Math.Abs(words.VerticalOffset - next) < 3, $"{words.VerticalOffset:0}");
        words.Show(null, string.Join('\n', Enumerable.Range(0, 120).Select(i => $"line {i}"))); await Task.Delay(400);
        var read = await Wheel(words, -120, 1, 0); Check("one click in Just read: a short glide", read.moved is > 30 and < 90 && read.biggest < 30, Say(read));
        w.Close();
    }

    [STAThread]
    static int Main()
    {
        var app = new Tonearm.App(); app.InitializeComponent();
        app.Startup += (_, _) => app.Dispatcher.BeginInvoke(async () =>
        {
            var m = app.MainWindow; m.WindowState = WindowState.Normal; m.Left = -4000; m.Top = 100; m.Width = 1300; m.Height = 850;
            try { await Run(m); } catch (Exception e) { failed++; Console.WriteLine("FAIL " + e); }
            app.Shutdown();
        });
        app.Run();
        Console.WriteLine(failed == 0 ? "all passed" : $"{failed} failed"); return failed;
    }
}
