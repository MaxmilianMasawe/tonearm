using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Tonearm.Core;

namespace Tonearm.Controls;

/// <summary>
/// Lyrics in one of two ways. Timed: they follow the song, and clicking a line jumps there.
/// Still (no timed text given): a plain page that only the reader scrolls and that never touches playback.
/// </summary>
public class LyricsView : ScrollViewer
{
    readonly StackPanel panel = new();
    readonly List<(double time, TextBlock text)> lines = [];
    int active = -2; DateTime holdUntil; bool synced; (string? lrc, string? plain) showing;
    public event Action<double>? SeekTo;

    static readonly DependencyProperty OffsetProperty = DependencyProperty.Register("Offset", typeof(double), typeof(LyricsView), new PropertyMetadata(0.0, (o, e) => ((LyricsView)o).ScrollToVerticalOffset((double)e.NewValue)));

    public LyricsView()
    {
        Content = panel; VerticalScrollBarVisibility = ScrollBarVisibility.Hidden; HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled; Focusable = false;
        SizeChanged += (_, _) => { Pad(); Center(false); };
        PreviewMouseWheel += (_, _) => { holdUntil = DateTime.UtcNow.AddSeconds(3.5); BeginAnimation(OffsetProperty, null); };
        OpacityMask = new LinearGradientBrush([new(Colors.Transparent, 0), new(Colors.Black, 0.10), new(Colors.Black, 0.86), new(Colors.Transparent, 1)], new Point(0, 0), new Point(0, 1));
    }

    void Pad() => panel.Margin = synced ? new Thickness(0, ActualHeight * 0.38, 12, ActualHeight * 0.55) : new Thickness(0, 60, 18, 80);

    /// <summary>The line being sung and how far through the song it is, to keep the reader's place when switching to the still page.</summary>
    public (string text, double part)? Place => synced && active >= 0 && active < lines.Count ? (lines[active].text.Text, (double)active / lines.Count) : null;

    public void Show(string? lrc, string? plain, (string text, double part)? place = null)
    {
        if (panel.Children.Count > 0 && showing == (lrc, plain)) return; // nothing new: keep the reader's place
        showing = (lrc, plain); panel.Children.Clear(); lines.Clear(); active = -2; holdUntil = default; synced = lrc != null;
        VerticalScrollBarVisibility = synced ? ScrollBarVisibility.Hidden : ScrollBarVisibility.Auto;
        BeginAnimation(OffsetProperty, null); ScrollToTop(); Pad();
        if (lrc != null)
            foreach (var l in Lrc.Parse(lrc)) lines.Add((l.Time, Add(l.Text.Length > 0 ? l.Text : "♪", l.Time)));
        else if (plain != null)
            foreach (var l in plain.Split('\n')) Add(l.Trim(), null);
        if (lrc == null && place is { } p && panel.Children.Count > 0)
        {
            // Choruses repeat, so take the matching line nearest to the same point in the song.
            var all = panel.Children.Cast<TextBlock>().ToList(); int guess = (int)(p.part * all.Count);
            var hit = all.Select((t, i) => (t, i)).Where(x => x.t.Text.Length > 0 && x.t.Text == p.text).OrderBy(x => Math.Abs(x.i - guess)).Select(x => x.t).FirstOrDefault() ?? all[Math.Min(guess, all.Count - 1)];
            UpdateLayout();
            ScrollToVerticalOffset(hit.TranslatePoint(new Point(), panel).Y + panel.Margin.Top - ActualHeight * 0.35);
        }
    }

    TextBlock Add(string s, double? time)
    {
        var t = new TextBlock { Text = s, TextWrapping = TextWrapping.Wrap, LineStackingStrategy = LineStackingStrategy.BlockLineHeight, FontWeight = FontWeights.SemiBold };
        t.SetResourceReference(TextBlock.ForegroundProperty, "Text");
        t.SetResourceReference(TextBlock.FontFamilyProperty, "Display");
        if (time is { } at)
        {
            t.FontSize = 29; t.LineHeight = 35; t.Margin = new Thickness(0, 10, 0, 10); t.Opacity = 0.34; t.Cursor = Cursors.Hand; t.Background = Brushes.Transparent;
            t.RenderTransformOrigin = new Point(0, 0.5);
            t.MouseLeftButtonUp += (_, _) => { holdUntil = default; SeekTo?.Invoke(at); };
            t.MouseEnter += (_, _) => { if (lines.FindIndex(l => l.text == t) != active) Fade(t, 0.7); };
            t.MouseLeave += (_, _) => { int i = lines.FindIndex(l => l.text == t); if (i != active) Fade(t, i < active ? 0.5 : 0.34); };
        }
        else { t.FontSize = 21; t.LineHeight = 31; t.Opacity = 0.92; t.MinHeight = s.Length == 0 ? 20 : 0; }
        panel.Children.Add(t);
        return t;
    }

    /// <summary>Keyboard scrolling for the still page. False when the key means nothing here.</summary>
    public bool ScrollBy(Key k)
    {
        if (synced || !IsVisible) return false;
        switch (k)
        {
            case Key.Up: ScrollToVerticalOffset(VerticalOffset - 62); break;
            case Key.Down: ScrollToVerticalOffset(VerticalOffset + 62); break;
            case Key.PageUp: ScrollToVerticalOffset(VerticalOffset - ActualHeight * 0.75); break;
            case Key.PageDown: ScrollToVerticalOffset(VerticalOffset + ActualHeight * 0.75); break;
            case Key.Home: ScrollToTop(); break;
            case Key.End: ScrollToBottom(); break;
            default: return false;
        }
        return true;
    }

    static void Fade(TextBlock t, double to) => t.BeginAnimation(OpacityProperty, new DoubleAnimation(to, TimeSpan.FromMilliseconds(260)));

    public void Tick(double position)
    {
        if (!synced || lines.Count == 0 || !IsVisible) return;
        int i = lines.FindLastIndex(l => l.time <= position + 0.12);
        if (i != active)
        {
            int from = Math.Clamp(Math.Min(active, i) - 1, 0, lines.Count - 1), to = Math.Clamp(Math.Max(active, i) + 1, 0, lines.Count - 1);
            active = i;
            for (int k = from; k <= to; k++) { Fade(lines[k].text, k == i ? 1 : k < i ? 0.5 : 0.34); AutomationProperties.SetItemStatus(lines[k].text, k == i ? "current" : ""); }
            Center(true);
        }
        else if (holdUntil != default && DateTime.UtcNow > holdUntil) { holdUntil = default; Center(true); }
    }

    void Center(bool smooth)
    {
        if (!synced || active < 0 || active >= lines.Count || DateTime.UtcNow < holdUntil || !IsLoaded) return;
        var t = lines[active].text; UpdateLayout();
        double y = t.TranslatePoint(new Point(0, t.ActualHeight / 2), panel).Y + panel.Margin.Top - ActualHeight * 0.40;
        y = Math.Clamp(y, 0, ScrollableHeight);
        if (!smooth || !SystemParameters.ClientAreaAnimation) { BeginAnimation(OffsetProperty, null); SetValue(OffsetProperty, y); ScrollToVerticalOffset(y); return; }
        BeginAnimation(OffsetProperty, new DoubleAnimation(VerticalOffset, y, TimeSpan.FromMilliseconds(520)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
    }
}
