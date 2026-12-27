using System.Windows;
using System.Windows.Controls;
using Tonearm.Core;

namespace Tonearm.Views;

/// <summary>Cover on the left, lyrics on the right.</summary>
public partial class NowPlaying : UserControl
{
    static Player P => App.Player;
    static MainWindow Main => (MainWindow)Application.Current.MainWindow;
    Track? shown; StoredLyrics? lyrics; CancellationTokenSource? auto; string? trouble; bool filling;

    public NowPlaying()
    {
        InitializeComponent();
        filling = true; (App.Settings is { ReadLyrics: true } ? ReadMode : FollowMode).IsChecked = true; filling = false;
        if (App.Player == null) return;
        Words.SeekTo += t => { P.Seek(t - Offset); P.Play(); };
        P.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Player.Current)) Song(); };
        App.Lyrics.Updated += t => { if (t == P.Current) Load(); };
        Song();
    }

    double Offset => (lyrics?.OffsetMs ?? 0) / 1000.0;
    public void Open() { if (shown != P.Current) Song(); Dispatcher.BeginInvoke(Tick); }
    public void Tick() { Words.Tick(P.Position + Offset); Bars.Update(); }

    void Song()
    {
        var t = P.Current; if (t == null) return;
        bool same = t == shown; shown = t;
        TitleText.Text = t.Title; ArtistText.Text = t.Album.Length > 0 ? $"{t.ArtistText}  ·  {t.Album}" : t.ArtistText; FormatText.Text = t.FormatText;
        Cover.Seed = t.CoverSeed; Cover.CoverKey = t.CoverKey;
        if (same) return;
        trouble = null; Load(); _ = Auto(t);
    }

    /// <summary>Looks lyrics up quietly the first time a song plays.</summary>
    async Task Auto(Track t)
    {
        auto?.Cancel(); var c = auto = new CancellationTokenSource();
        if (!App.Settings.AutoLyrics || !t.WantsLyrics) return;
        try { await Task.Delay(1200, c.Token); while (!P.IsPlaying) await Task.Delay(500, c.Token); if (t.WantsLyrics) await Search(t, c.Token); }
        catch (OperationCanceledException) { }
    }

    async Task Search(Track t, CancellationToken ct)
    {
        trouble = null;
        var job = App.Lyrics.Find(t, ct); if (t == P.Current) Load();
        try { await job; }
        catch (LyricsOfflineException e) { trouble = e.Message; }
        if (t == P.Current) Load();
    }

    /// <summary>Switches between lyrics that follow the song and a still page that only the reader moves.</summary>
    void Mode_Checked(object s, RoutedEventArgs e)
    {
        if (filling) return;
        var place = Words.Place; App.Settings.ReadLyrics = s == ReadMode; App.Settings.Save();
        Load(place); Tick();
    }
    public bool ScrollLyrics(System.Windows.Input.Key k) => Words.ScrollBy(k);
    void Tools_SizeChanged(object s, SizeChangedEventArgs e) => TimingLabel.Visibility = SourceText.Visibility = e.NewSize.Width < 640 ? Visibility.Collapsed : Visibility.Visible;

    void Load((string, double)? place = null)
    {
        var t = P.Current; if (t == null) return;
        lyrics = App.Lyrics.Get(t);
        bool has = (lyrics?.Synced ?? lyrics?.Plain) is { Length: > 0 }, synced = lyrics?.Synced != null;
        Words.Visibility = has ? Visibility.Visible : Visibility.Collapsed; Empty.Visibility = has ? Visibility.Collapsed : Visibility.Visible; Tools.Visibility = has ? Visibility.Visible : Visibility.Hidden;
        bool read = App.Settings.ReadLyrics;
        // Both choices are always shown; without timing there is nothing to follow, and the page says so.
        filling = true; (read || !synced ? ReadMode : FollowMode).IsChecked = true; FollowMode.IsEnabled = synced; filling = false;
        NoTiming.Visibility = has && !synced ? Visibility.Visible : Visibility.Collapsed; NoTiming.Text = t.LyricsActivity.Length > 0 ? "Looking for timed lyrics…" : "No timing for this song";
        Timing.Visibility = synced && !read ? Visibility.Visible : Visibility.Collapsed;
        if (has) { var plain = lyrics!.Plain is { Length: > 0 } p ? p : Lrc.ToPlain(lyrics.Synced!); Words.Show(read ? null : lyrics.Synced, plain, place); SourceText.Text = lyrics.Source == "Edited" ? "Edited by you" : lyrics.Source == "Song file" ? "From the song file" : "From " + lyrics.Source; OffsetLabel(); return; }
        Words.Show(null, null);
        bool busy = t.LyricsActivity.Length > 0;
        (EmptyTitle.Text, EmptyText.Text) = busy ? ("Looking for lyrics…", "Checking title, artist and length against the online databases.")
            : trouble != null ? ("Couldn’t search for lyrics", trouble + ". Check your internet connection and try again.")
            : t.Lyrics switch
            {
                LyricsState.Instrumental => ("Instrumental", "This one has no words. Enjoy the music."),
                LyricsState.Review => ("Is it one of these?", "Some lyrics came close, but not close enough to be sure. Pick the right ones yourself."),
                LyricsState.NotFound => ("No lyrics found", "The online databases don’t have this song under this name. A corrected title or artist often helps."),
                _ => ("No lyrics yet", "Tonearm can look them up online by title, artist and length."),
            };
        FindButton.Visibility = busy || t.Lyrics == LyricsState.Review ? Visibility.Collapsed : Visibility.Visible; FindButton.Content = trouble != null || t.Lyrics == LyricsState.NotFound ? "Try again" : "Find lyrics";
        ChooseButton.Visibility = busy ? Visibility.Collapsed : Visibility.Visible; ChooseButton.Content = t.Lyrics == LyricsState.Review ? "See the matches" : "Search by hand";
    }

    void OffsetLabel() => OffsetText.Content = (lyrics?.OffsetMs ?? 0) == 0 ? "0 s" : $"{lyrics!.OffsetMs / 1000.0:+0.0;−0.0} s";
    void SetOffset(int ms) { if (lyrics == null || shown == null) return; lyrics = lyrics with { OffsetMs = Math.Clamp(ms, -30000, 30000) }; App.Lyrics.SetOffset(shown, lyrics.OffsetMs); OffsetLabel(); }
    void Offset_Click(object s, RoutedEventArgs e) => SetOffset((lyrics?.OffsetMs ?? 0) + ((string)((FrameworkElement)s).Tag == "+" ? 100 : -100));
    void OffsetReset_Click(object s, RoutedEventArgs e) => SetOffset(0);

    void Find_Click(object s, RoutedEventArgs e) { if (P.Current is { } t) _ = Search(t, default); }
    void Choose_Click(object s, RoutedEventArgs e) { if (P.Current is { } t) LyricsPicker.Open(Main, t); }
    void Close_Click(object s, RoutedEventArgs e) => Main.ToggleNow();

    void Left_SizeChanged(object s, SizeChangedEventArgs e)
    {
        double side = Math.Max(140, Math.Min(Left.ActualWidth, Left.ActualHeight - 230));
        Cover.Width = Cover.Height = side; Bars.Width = side;
    }
}
