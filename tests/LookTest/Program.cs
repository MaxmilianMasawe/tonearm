// Checks that covers are read as the material they look like. No arguments: made-up covers with known answers.
// LookTest sheet <folder of covers> <output folder>: every design on real covers, to judge by eye.
// LookTest stats <folder of covers>: how evenly designs are used, how fast they paint and how readable text stays on each.
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Tonearm.Core;

static class Program
{
    static int failed;
    static void Check(string name, bool ok, string info) { if (!ok) failed++; Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name,-44} {info}"); }

    static BitmapSource Make(int w, int h, Func<int, int, (double r, double g, double b)> f)
    {
        var px = new byte[w * h * 4]; byte B(double v) => (byte)Math.Clamp(Math.Round(v), 0, 255);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { var (r, g, b) = f(x, y); int o = (y * w + x) * 4; (px[o], px[o + 1], px[o + 2], px[o + 3]) = (B(b), B(g), B(r), 255); }
        var i = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgra32, null, px, w * 4); i.Freeze(); return i;
    }

    static void Known()
    {
        var rnd = new Random(3); double N(double s) => (rnd.NextDouble() + rnd.NextDouble() + rnd.NextDouble() - 1.5) * 2 * s;
        void Is(string name, Kind want, BitmapSource img, Func<Look, bool>? also = null) { var l = Look.From(img); Check(name, l.Kind == want && (also?.Invoke(l) ?? true), $"{l.Kind}, room L {l.Room.L:0.00} C {l.Room.C:0.00} H {l.Room.H:0}, grain {l.Measured.Grain:0.0000}, art {l.Measured.Art}"); }
        static bool Red(Look l) => l.Room.H is < 45 or > 345 && l.Room.C > 0.06;
        Is("flat red", Kind.Solid, Make(480, 360, (_, _) => (200, 20, 25)), Red);
        Is("flat red with black video bars", Kind.Solid, Make(480, 360, (_, y) => y is < 45 or >= 315 ? (0, 0, 0) : (200, 20, 25)), Red);
        Is("grainy red", Kind.Rough, Make(480, 360, (_, _) => { double n = N(14); return (180 + n, 25 + n, 30 + n); }), Red);
        Is("smooth sunset", Kind.Glass, Make(480, 360, (x, y) => (40 + y * 0.55, 60 + x * 0.12, 150 - y * 0.3)));
        (double, double, double)[] ink = [(230, 40, 120), (30, 30, 60), (60, 200, 90), (250, 200, 30)];
        Is("cut-paper shapes", Kind.Blocks, Make(480, 360, (x, y) => ink[(x + y / 2) / 90 % 4]));
        Is("black", Kind.Solid, Make(480, 360, (_, _) => (4, 4, 4)), l => l.Room.C < 0.02 && l.Room.L < 0.19);
        Is("white", Kind.Solid, Make(480, 360, (_, _) => (250, 250, 250)), l => l.Room.C < 0.02 && l.Room.L is > 0.28 and < 0.36);
        Is("square cover padded for video", Kind.Solid, Make(1280, 720, (x, _) => x is < 280 or >= 1000 ? (60, 5, 8) : (20, 60, 200)), l => l.Room.H is > 235 and < 290);
        // grain keeps its direction: brushed sideways means neighbours along a row are alike
        var lines = Enumerable.Range(0, 360).Select(_ => N(16)).ToArray(); var brushed = Look.From(Make(480, 360, (_, y) => { double n = lines[y] + N(3); return (110 + n, 112 + n, 118 + n); })); var canvas = new Canvas(brushed, 256, 256, 1);
        double V(int x, int y) => canvas.Grain((x & 255) + 0.5f, (y & 255) + 0.5f);
        double along = 0, across = 0, all = 0; for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++) { double v = V(x, y); all += v * v; along += v * V(x + 6, y); across += v * V(x, y + 6); }
        Check("brushed metal keeps its direction", along / all > 0.5 && Math.Abs(across / all) < 0.35, $"alike along {along / all:0.00}, across {across / all:0.00}");
        // every design paints at every size, the same way each time, and never lighter than text can be read on
        var some = new[] { Make(300, 200, (x, y) => (x * 0.8, y, 200 - x * 0.5)), Make(300, 200, (_, _) => (250, 250, 250)), Make(300, 200, (x, y) => ink[(x / 50 + y / 50) % 4]) }.Select(Look.From).Append(Look.Plain(232, 0.09)).ToArray(); var bad = new List<string>();
        foreach (var d in Designs.All) foreach (var k in some) foreach (var (w, h, z) in new[] { (640, 400, 1.0), (333, 777, 1.5), (9, 9, 1.0) })
            try { k.Design = d; var one = Bytes(Canvas.Render(k, w, h, z)); if (!one.AsSpan().SequenceEqual(Bytes(Canvas.Render(k, w, h, z)))) bad.Add(d + " varies"); if (Max(one) > 0.075) bad.Add($"{d} too light {Max(one):0.000}"); } catch (Exception e) { bad.Add($"{d} {w}x{h}: {e.GetType().Name} {e.StackTrace?.Split('\n')[0]}"); }
        Check($"all {Designs.All.Length} designs paint safely at any size", bad.Count == 0, string.Join("; ", bad.Distinct().Take(6))); Check("design names are unique", Designs.All.Select(d => d.Name).Distinct().Count() == Designs.All.Length, "");
        foreach (var (w, h) in new[] { (1, 1), (3, 40), (30, 30), (2000, 40) }) { bool ok = true; string e = ""; try { Look.From(Make(w, h, (x, y) => (x * 7 % 255, y * 5 % 255, 90))); } catch (Exception x) { ok = false; e = x.ToString(); } Check($"odd size {w} x {h}", ok, e); }
    }

    static byte[] Bytes(BitmapSource b) { var p = new byte[b.PixelWidth * b.PixelHeight * 4]; b.CopyPixels(p, b.PixelWidth * 4, 0); return p; }
    static double Li(byte v) { double c = v / 255.0; return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4); }
    static double Lum(byte r, byte g, byte b) => 0.2126 * Li(r) + 0.7152 * Li(g) + 0.0722 * Li(b);
    static double Max(byte[] p) { double m = 0; for (int i = 0; i < p.Length; i += 4) m = Math.Max(m, Lum(p[i + 2], p[i + 1], p[i])); return m; }

    static List<(string f, BitmapSource img, Look l)> Read(string dir) => [.. Directory.GetFiles(dir).Order().AsParallel().AsOrdered().WithDegreeOfParallelism(6).Select(f =>
    {
        BitmapImage i = new(); i.BeginInit(); i.CacheOption = BitmapCacheOption.OnLoad; i.DecodePixelWidth = 480; i.UriSource = new Uri(f); i.CreateOptions = BitmapCreateOptions.IgnoreColorProfile; i.EndInit(); i.Freeze(); return (f, (BitmapSource)i, Look.From(i));
    })];

    static void Stats(string dir)
    {
        var all = Read(dir); var rnd = new Random(5); var order = all.OrderBy(_ => rnd.Next()).ToList(); var recent = new List<Design>(); var use = Designs.All.ToDictionary(d => d, _ => 0); int gap = 999;
        foreach (var (_, _, l) in order) { var d = Wardrobe.Choose(l, recent); l.Design = d; use[d]++; int i = recent.LastIndexOf(d); if (i >= 0) gap = Math.Min(gap, recent.Count - i); Wardrobe.Remember(recent, d); }
        Console.WriteLine($"{all.Count} covers: " + string.Join(", ", all.GroupBy(x => x.l.Kind).Select(g => $"{g.Key} {g.Count()}"))); Console.WriteLine($"different designs in 30 songs in a row: {Enumerable.Range(0, order.Count / 30).Average(i => order.Skip(i * 30).Take(30).Select(o => o.l.Design).Distinct().Count()):0.0}; soonest repeat after {(gap == 999 ? "none" : gap)} songs");
        double F(Design d, Kind k) => k switch { Kind.Solid => d.Fits.Solid, Kind.Rough => d.Fits.Rough, Kind.Glass => d.Fits.Glass, Kind.Blocks => d.Fits.Blocks, _ => d.Fits.Soft };
        Console.WriteLine($"poor matches {all.Count(x => F(x.l.Design, x.l.Kind) < 0.25) * 100.0 / all.Count:0.0}%, never used {use.Count(u => u.Value == 0)}, most used {use.Values.Max() * 100.0 / all.Count:0.0}%, least {use.Values.Min() * 100.0 / all.Count:0.0}%");
        foreach (var g in Designs.All)
        {
            var mine = order.Where(o => o.l.Design == g).Take(6).ToList(); var ms = new List<double>(); double worst = 99; string on = "";
            foreach (var (_, _, l) in mine)
            {
                var c = Stopwatch.StartNew(); var p = Bytes(Canvas.Render(l, 1920, 1080, 1.25)); ms.Add(c.Elapsed.TotalMilliseconds); var t = Theme.Colors(l); var spots = new List<Color>(); for (int k = 0; k < p.Length; k += 4 * 211) spots.Add(Color.FromRgb(p[k + 2], p[k + 1], p[k])); var hot = spots.OrderBy(q => Lum(q.R, q.G, q.B)).ElementAt((int)(spots.Count * 0.98));
                Color On(Color top, Color under) { double q = top.A / 255.0; byte M(byte u, byte v) => (byte)(u * (1 - q) + v * q); return Color.FromRgb(M(under.R, top.R), M(under.G, top.G), M(under.B, top.B)); }
                foreach (var (panel, text) in new[] { ("Veil", "TextDim"), ("Veil", "TextFaint"), ("Side", "TextDim"), ("Dock", "TextDim"), ("Dock", "Accent"), ("Hush", "TextDim"), ("Hush", "TextFaint"), ("bare", "TextDim") }) { var q = panel == "bare" ? hot : On(t[panel], hot); double r = (Lum(t[text].R, t[text].G, t[text].B) + 0.05) / (Lum(q.R, q.G, q.B) + 0.05); if (r < worst) (worst, on) = (r, text + " on " + panel); }
            }
            Console.WriteLine($"{g.Name,-20} {use[g] * 100.0 / all.Count,4:0.0}%  {(ms.Count > 0 ? ms.Order().ElementAt(ms.Count / 2) : 0),4:0} ms  {(worst < 4.5 ? "LOW " : "")}{worst:0.0} {on}");
        }
    }

    static void Sheets(string dir, string to, string only)
    {
        var all = Read(dir); var taken = new HashSet<string>(); const int CW = 430, CH = 269;
        foreach (var fam in Designs.All.GroupBy(d => d.Family))
        {
            if (only != "" && !fam.Key.Contains(only)) continue; var list = fam.ToList(); var v = new DrawingVisual(); RenderOptions.SetBitmapScalingMode(v, BitmapScalingMode.HighQuality);
            using (var dc = v.RenderOpen()) for (int r = 0; r < list.Count; r++)
            {
                var d = list[r]; double y = r * (CH + 26); dc.DrawText(new FormattedText(d.Name, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 17, Brushes.White, 1), new Point(4, y)); int n = 0;
                foreach (var (f, img, l) in all.Where(x => !taken.Contains(x.f)).OrderBy(x => Designs.Rank(x.l).IndexOf(d)).Take(3).ToList()) { taken.Add(f); l.Design = d; double x = n++ * (CW + 6); dc.DrawImage(Canvas.Render(l, 1280, 800, 1), new Rect(x, y + 24, CW, CH)); dc.DrawImage(img, new Rect(x + CW - 82, y + 24 + CH - 60, 78, 56)); }
            }
            var b = new RenderTargetBitmap(3 * (CW + 6), list.Count * (CH + 26), 96, 96, PixelFormats.Pbgra32); var bg = new DrawingVisual(); using (var dc = bg.RenderOpen()) dc.DrawRectangle(Brushes.Black, null, new Rect(0, 0, 2000, 6000)); b.Render(bg); b.Render(v); var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(b)); using var s = File.Create(Path.Combine(to, fam.Key.Split(' ')[0].Trim(',') + ".png")); e.Save(s);
        }
    }

    /// <summary>The real app wearing real covers: LookTest shots &lt;output&gt; title title ... (TONEARM_DATA must point at a throwaway profile).</summary>
    static void Shots(string to, string[] titles)
    {
        var app = new Tonearm.App(); app.InitializeComponent();
        app.Startup += (_, _) => app.Dispatcher.BeginInvoke(async () =>
        {
            var m = (Tonearm.MainWindow)app.MainWindow; m.WindowState = WindowState.Normal; m.Left = -4000; m.Top = 60; m.Width = 1280; m.Height = 800; await Task.Delay(700);
            void Snap(string n) { var r = (FrameworkElement)m.Content; var b = new RenderTargetBitmap((int)r.ActualWidth, (int)r.ActualHeight, 96, 96, PixelFormats.Pbgra32); b.Render(r); var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(b)); using var s = File.Create(Path.Combine(to, n + ".png")); e.Save(s); }
            try
            {
                if (titles[0] == "controls") { await Controls(m, Snap); app.Shutdown(); return; }
                if (titles[0] == "cpu") // how hard the graphs work while music plays
                {
                    var songs = Tonearm.App.Library.Tracks.Where(t => t.CoverKey != null).DistinctBy(t => t.CoverKey).Skip(200).Take(12).ToList(); m.ToggleNow(); int k = 0; foreach (var g in new[] { Meter.Bars, Meter.Arcs, Meter.Halftone, Meter.Hive, Meter.Gears, Meter.Strings, Meter.Skyline, Meter.Threads })
                    {
                        var t = songs[k++]; Wardrobe.Worn[t.CoverKey!] = Designs.All.First(d => d.Meter == g); Tonearm.App.Player.PlayList(songs, t); await Task.Delay(500); Tonearm.App.Player.Seek(40); await Task.Delay(2000); var me = Process.GetCurrentProcess(); var a = me.TotalProcessorTime; var c = Stopwatch.StartNew(); double p0 = Tonearm.App.Player.Position; int moved = 0, looks = 0; var bars = Find<Tonearm.Controls.Spectrum>(m)!; var last = new Rect(); while (c.ElapsedMilliseconds < 5000) { await Task.Delay(50); looks++; var now = VisualTreeHelper.GetDrawing(bars)?.Bounds ?? new Rect(); if (now != last) moved++; last = now; } me.Refresh(); Console.WriteLine($"song moved {Tonearm.App.Player.Position - p0:0.0} s, picture changed {moved} of {looks} looks, {Theme.Look?.Design} {g,-10} {(me.TotalProcessorTime - a).TotalMilliseconds / c.ElapsedMilliseconds * 100:0.0}% of one core");
                    }
                    app.Shutdown(); return;
                }
                if (titles[0] == "memory") // changing songs must not keep old pictures
                {
                    var songs = Tonearm.App.Library.Tracks.Where(t => t.CoverKey != null).DistinctBy(t => t.CoverKey).Take(80).ToList(); m.ToggleNow(); for (int i = 0; i < 80; i++)
                    {
                        Tonearm.App.Player.PlayList(songs, songs[i]); await Task.Delay(700); if (i % 10 != 9) continue; var me = Process.GetCurrentProcess(); long before = me.PrivateMemorySize64 >> 20, set = me.WorkingSet64 >> 20; GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); await Task.Delay(300); me.Refresh();
                        Console.WriteLine($"{i + 1} songs: {set} MB in use, {before} MB held; after tidying {me.PrivateMemorySize64 >> 20} MB, managed {GC.GetTotalMemory(false) >> 20} MB");
                    }
                    app.Shutdown(); return;
                }
                if (titles[0].StartsWith("part")) // every design on a song it suits: part1 to part4 of four
                {
                    int half = titles[0][^1] - '1'; var pool = Tonearm.App.Library.Tracks.Where(x => x.CoverKey != null).DistinctBy(x => x.CoverKey).OrderBy(x => x.CoverKey!.GetHashCode(StringComparison.Ordinal) ).Skip(half * 105).Take(105).ToList(); var looks = new List<(Tonearm.Core.Track t, Look l)>(); foreach (var x in pool) if (await Covers.Get(x.CoverKey, 480) is { } img) looks.Add((x, await Task.Run(() => Look.From(img)))); var list = Tonearm.App.Library.Tracks.ToList();
                    for (int i = 117 + half + 4 * (titles.Length > 1 ? int.Parse(titles[1]) : 0); i < Designs.All.Length; i += 4)
                    {
                        var d = Designs.All[i]; var pick = looks.OrderBy(x => Designs.Rank(x.l).IndexOf(d)).First(); looks.Remove(pick); Wardrobe.Worn[pick.t.CoverKey!] = d;
                        Tonearm.App.Player.PlayList(list, pick.t); await Task.Delay(500); Tonearm.App.Player.Seek(75); await Task.Delay(1000); Snap($"{i:000}-list"); m.ToggleNow(); await Task.Delay(700); Snap($"{i:000}-now"); m.ToggleNow(); if (Theme.Look?.Design != d) Console.WriteLine($"{d} not worn: {Theme.Look?.Design}");
                    }
                    app.Shutdown(); return;
                }
                for (int i = 0; i < titles.Length; i++)
                {
                    var all = Tonearm.App.Library.Tracks.ToList(); var t = all.FirstOrDefault(x => x.Title.Contains(titles[i], StringComparison.OrdinalIgnoreCase)); if (t == null) { Console.WriteLine("no " + titles[i]); continue; }
                    Tonearm.App.Player.PlayList(all, t); await Task.Delay(1700); Snap($"{i}-list"); m.ToggleNow(); await Task.Delay(600); Snap($"{i}-now"); m.ToggleNow(); Console.WriteLine($"{i} {t.Title}: {Theme.Look?.Kind}, {Theme.Look?.Design}");
                }
            }
            catch (Exception e) { Console.WriteLine(e); }
            app.Shutdown();
        });
        app.Run();
    }

    /// <summary>The user's side of it: choosing, keeping and leaving designs, in the real window.</summary>
    static async Task Controls(Tonearm.MainWindow m, Action<string> snap)
    {
        var set = Tonearm.App.Settings; var p = Tonearm.App.Player; set.CoverTexture = true; var songs = Tonearm.App.Library.Tracks.Where(t => t.CoverKey != null).DistinctBy(t => t.CoverKey).Take(40).ToList(); async Task<string> Play(int i) { p.PlayList(songs, songs[i]); for (int k = 0; k < 20; k++) await Task.Delay(40); return Theme.Look!.Design.Name; }
        void Press(System.Windows.Input.Key k) => m.RaiseEvent(new System.Windows.Input.KeyEventArgs(System.Windows.Input.Keyboard.PrimaryDevice, PresentationSource.FromVisual(m)!, 0, k) { RoutedEvent = System.Windows.Input.Keyboard.PreviewKeyDownEvent });
        var names = new List<string>(); for (int i = 0; i < 30; i++) names.Add(await Play(i)); Check("30 songs in a row, 30 designs", names.Distinct().Count() == 30, string.Join(", ", names));
        Check("a song keeps its look when it comes back", await Play(3) == names[3], names[3]);
        Check("no button or key changes the design", Find<Tonearm.Views.NowPlaying>(m)!.FindName("DesignButton") == null, ""); var before = Theme.Look!.Design; Press(System.Windows.Input.Key.D); await Task.Delay(500); Check("D does nothing", Theme.Look!.Design == before, "");
        set.CoverTexture = false; m.Paint(); await Task.Delay(900); Check("switched off: one calm colour", Theme.Look!.Design == Designs.Solid, ""); set.CoverTexture = true; m.Paint(); await Task.Delay(900);
        foreach (var (w, h) in new[] { (900, 600), (1500, 760), (1280, 800) }) { m.Width = w; m.Height = h; await Task.Delay(700); var pic = Find<Tonearm.Controls.Backdrop>(m)!.Children.OfType<System.Windows.Controls.Image>().ToList(); var b = (BitmapSource)pic[^1].Source; var bd = Find<Tonearm.Controls.Backdrop>(m)!; double z = VisualTreeHelper.GetDpi(m).DpiScaleX; Check($"repainted sharply at {w} x {h}", pic.Count == 1 && Math.Abs(b.PixelWidth - bd.ActualWidth * z) < 2 && Math.Abs(b.PixelHeight - bd.ActualHeight * z) < 2, $"{b.PixelWidth} x {b.PixelHeight}"); }
        await Play(4); m.ToggleQueue(); await Task.Delay(500); snap("x-queue"); m.ToggleQueue(); await Play(9); ((System.Windows.Controls.Primitives.ToggleButton)m.FindName("NavSettings")).IsChecked = true; await Task.Delay(600); snap("x-settings"); m.ToggleNow(); await Task.Delay(500);
        Console.WriteLine(failed == 0 ? "all passed" : failed + " failed");
    }
    static T? Find<T>(DependencyObject o) where T : DependencyObject { for (int i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++) { var c = VisualTreeHelper.GetChild(o, i); if (c is T t) return t; if (Find<T>(c) is { } f) return f; } return null; }

    static double[] Levels(int seed, double loud = 1) { var r = new Random(seed); var v = new double[44]; for (int i = 0; i < 44; i++) v[i] = Math.Clamp(loud * (0.95 - i * 0.012) * (0.25 + 0.75 * r.NextDouble()), 0, 1); return v; }
    static Func<double, double, double> Song(double w, int seed) => (a, b) => { double m = 0; for (double x = Math.Floor(a / 3) * 3; x <= b; x += 3) { double t = x / w, n = new Random(seed * 7919 + (int)(x / 3)).NextDouble(); m = Math.Max(m, Math.Clamp((0.35 + 0.35 * Math.Sin(t * 19 + seed) + 0.35 * n) * Math.Min(1, Math.Min(t, 1 - t) * 14 + 0.05), 0, 1)); } return m; };

    /// <summary>Both music graphs in every style: they never fail, stay inside their space and cost next to nothing.</summary>
    static void GraphChecks()
    {
        var bad = new List<string>(); double slow = 0; string which = ""; var red = Brushes.Red;
        foreach (var m in Enum.GetValues<Meter>()) { foreach (var (w, h) in new[] { (420.0, 50.0), (140.0, 50.0), (470.0, 50.0), (9.0, 5.0) }) foreach (var v in new[] { new double[44], Levels(1), Levels(2, 9) }) try { var d = new DrawingVisual(); using (var dc = d.RenderOpen()) Tonearm.Controls.Graphs.Dance(dc, m, w, h, v, red, 1.7); var b = d.ContentBounds; if (b.IsEmpty) { if (w > 100) bad.Add(m + " draws nothing"); } else if (w > 100 && (b.Left < -9 || b.Right > w + 9 || b.Top < -5 || b.Bottom > h + 12)) bad.Add($"{m} leaves its space {b}"); } catch (Exception e) { bad.Add($"{m}: {e.GetType().Name} {e.StackTrace?.Split('\n')[0]}"); }
            var one = Levels(4); var c = Stopwatch.StartNew(); for (int i = 0; i < 40; i++) { var d = new DrawingVisual(); using var dc = d.RenderOpen(); Tonearm.Controls.Graphs.Dance(dc, m, 420, 50, one, red, i * 0.03); } double ms = c.Elapsed.TotalMilliseconds / 40; if (ms > slow) (slow, which) = (ms, m.ToString()); }
        Check($"{Enum.GetValues<Meter>().Length} dancing graphs draw safely", bad.Count == 0, string.Join("; ", bad.Take(8))); Check("dancing graphs are quick", slow < 4, $"slowest {which} {slow:0.00} ms"); bad.Clear();
        foreach (var k in Enum.GetValues<SeekStyle>()) foreach (var (w, h) in new[] { (640.0, 34.0), (180.0, 34.0), (1500.0, 34.0), (5.0, 34.0) }) foreach (var f in new Func<double, double, double>[] { (_, _) => 0, (_, _) => 1, Song(w, 3) }) try { var g = Tonearm.Controls.Graphs.Song(k, w, h, f); var b = g.Bounds; if (b.IsEmpty) bad.Add(k + " draws nothing"); else if (w > 100 && (b.Left < -7 || b.Right > w + 7 || b.Top < -3.5 || b.Bottom > h + 3.5)) bad.Add($"{k} leaves its space {b}"); } catch (Exception e) { bad.Add($"{k}: {e.GetType().Name} {e.StackTrace?.Split('\n')[0]}"); }
        Check($"{Enum.GetValues<SeekStyle>().Length} song graphs draw safely", bad.Count == 0, string.Join("; ", bad.Take(8)));
        var um = Designs.All.GroupBy(d => d.Meter).ToDictionary(g => g.Key, g => g.Count()); var us = Designs.All.GroupBy(d => d.Seek).ToDictionary(g => g.Key, g => g.Count()); Check("every graph style is worn by a design", um.Count == Enum.GetValues<Meter>().Length && us.Count == Enum.GetValues<SeekStyle>().Length, $"most shared {um.Values.Max()} and {us.Values.Max()}; pairs {Designs.All.Select(d => (d.Meter, d.Seek)).Distinct().Count()} different of {Designs.All.Length}; twice: {string.Join(", ", Designs.All.GroupBy(d => (d.Meter, d.Seek)).Where(g => g.Count() > 1).Select(g => string.Join("=", g.Select(d => d.Name)) + g.Key))}; unused {string.Join(",", Enum.GetValues<Meter>().Except(um.Keys))}{string.Join(",", Enum.GetValues<SeekStyle>().Except(us.Keys))}");
    }

    static void GraphSheet(string to)
    {
        void Save(string name, int n, int cols, double cw, double ch, Action<DrawingContext, int, Point> f) { var v = new DrawingVisual(); int rows = (n + cols - 1) / cols; using (var dc = v.RenderOpen()) { dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(38, 34, 52)), null, new Rect(0, 0, cols * cw, rows * ch)); for (int i = 0; i < n; i++) f(dc, i, new Point(i % cols * cw + 14, i / cols * ch + 6)); } var b = new RenderTargetBitmap((int)(cols * cw * 1.25), (int)(rows * ch * 1.25), 120, 120, PixelFormats.Pbgra32); b.Render(v); var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(b)); using var s = File.Create(Path.Combine(to, name)); e.Save(s); }
        FormattedText T(string t) => new(t, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 12, Brushes.White, 1.25); var gold = new SolidColorBrush(Color.FromRgb(245, 190, 110)); var rest = new SolidColorBrush(Color.FromArgb(90, 255, 255, 255));
        var ms = Enum.GetValues<Meter>(); Save("meters.png", ms.Length, 3, 410, 84, (dc, i, p) => { dc.DrawText(T(ms[i].ToString()), p); dc.PushTransform(new TranslateTransform(p.X, p.Y + 20)); Tonearm.Controls.Graphs.Dance(dc, ms[i], 380, 50, Levels(i + 3), gold, 1.3); dc.Pop(); });
        var ks = Enum.GetValues<SeekStyle>(); Save("seeks.png", ks.Length, 2, 610, 62, (dc, i, p) => { dc.DrawText(T(ks[i].ToString()), p); dc.PushTransform(new TranslateTransform(p.X, p.Y + 18)); var g = Tonearm.Controls.Graphs.Song(ks[i], 580, 34, Song(580, i + 1)); dc.DrawGeometry(rest, null, g); dc.PushClip(new RectangleGeometry(new Rect(0, -9, 240, 60))); dc.DrawGeometry(gold, null, g); dc.Pop(); if (Tonearm.Controls.Graphs.Sparse(ks[i])) dc.DrawRoundedRectangle(gold, null, new Rect(239, 0, 2, 34), 1, 1); dc.Pop(); });
    }

    [STAThread]
    static int Main(string[] a)
    {
        if (a.Length > 2 && a[0] == "shots") { Shots(a[1], a[2..]); return 0; }
        if (a.Length >= 3 && a[0] == "sheet") { Sheets(a[1], a[2], a.ElementAtOrDefault(3) ?? ""); return 0; }
        if (a.Length == 2 && a[0] == "stats") { Stats(a[1]); return 0; }
        if (a.Length > 3 && a[0] == "big") { var all = Read(a[1]); foreach (var n in a[3..]) { var d = Designs.All.First(x => x.Name == n); var l = all.OrderBy(x => Designs.Rank(x.l).IndexOf(d)).ElementAt(1).l; l.Design = d; var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(Canvas.Render(l, 1280, 800, 1))); using var s = File.Create(Path.Combine(a[2], "big-" + n.Replace(' ', '-') + ".png")); e.Save(s); } return 0; }
        if (a.Length == 2 && a[0] == "graphs") { GraphSheet(a[1]); return 0; }
        GraphChecks(); if (a.Length == 1 && a[0] == "quick") return failed; Known(); Console.WriteLine(failed == 0 ? "all passed" : $"{failed} failed"); return failed;
    }
}
