using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Tonearm.Core;

namespace Tonearm.Views;

/// <summary>What a song list shows: the whole library, an album, an artist, a playlist…</summary>
public record SongSource(string Title, Func<IEnumerable<Track>> Tracks)
{
    public string Sub = ""; public string Empty = ""; public AlbumInfo? Cover; public Playlist? List; public bool IsLibrary;
    /// <summary>Has an order of its own that is kept until a column is clicked.</summary>
    public bool Ordered;
}

public partial class SongsView : UserControl
{
    static Player P => App.Player;
    static MainWindow Main => (MainWindow)Application.Current.MainWindow;
    SongSource source = new("", () => []); List<Track> shown = []; string filter = "", sort = App.Settings.SortBy; bool down = App.Settings.SortDescending, sorted = true;

    // Narrow windows drop the album column first, then lyrics, so titles stay readable.
    public static readonly DependencyProperty AlbumColProperty = DependencyProperty.Register(nameof(AlbumCol), typeof(GridLength), typeof(SongsView), new PropertyMetadata(new GridLength(3.4, GridUnitType.Star)));
    public static readonly DependencyProperty LyricsColProperty = DependencyProperty.Register(nameof(LyricsCol), typeof(GridLength), typeof(SongsView), new PropertyMetadata(new GridLength(112)));
    public GridLength AlbumCol { get => (GridLength)GetValue(AlbumColProperty); set => SetValue(AlbumColProperty, value); }
    public GridLength LyricsCol { get => (GridLength)GetValue(LyricsColProperty); set => SetValue(LyricsColProperty, value); }

    public SongsView()
    {
        InitializeComponent(); App.Library.Changed += Refresh;
        SizeChanged += (_, e) =>
        {
            AlbumCol = e.NewSize.Width < 640 ? new GridLength(0) : new GridLength(3.4, GridUnitType.Star); HAlbum.Visibility = AlbumCol.Value == 0 ? Visibility.Collapsed : Visibility.Visible;
            LyricsCol = new GridLength(e.NewSize.Width < 460 ? 0 : 112); HLyrics.Visibility = LyricsCol.Value == 0 ? Visibility.Collapsed : Visibility.Visible;
        };
    }

    public SongsView Use(SongSource s) { source = s; filter = ""; sorted = !s.Ordered; List.SelectedItem = null; Refresh(); if (shown.Count > 0) List.ScrollIntoView(shown[0]); return this; }
    public string Filter { set { if (filter == value.Trim()) return; filter = value.Trim(); Refresh(); } }
    public void FocusList() { if (shown.Count == 0) return; if (List.SelectedIndex < 0) List.SelectedIndex = 0; List.ScrollIntoView(List.SelectedItem); List.UpdateLayout(); (List.ItemContainerGenerator.ContainerFromItem(List.SelectedItem) as ListBoxItem)?.Focus(); }

    void Refresh()
    {
        var all = source.Tracks().ToList(); IEnumerable<Track> q = all;
        if (filter.Length > 0)
        {
            var words = Names.Normal(filter).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            q = q.Where(t => { var hay = Names.Normal(t.Title + " " + t.Artist + " " + t.Album); return words.All(w => hay.Contains(w)); });
        }
        if (sorted)
        {
            var c = StringComparer.CurrentCultureIgnoreCase;
            IOrderedEnumerable<Track> By<K>(Func<Track, K> k, IComparer<K>? cmp = null) => down ? q.OrderByDescending(k, cmp) : q.OrderBy(k, cmp);
            q = sort switch { "Artist" => By(t => t.ArtistText, c).ThenBy(t => t.Title, c), "Album" => By(t => t.Album.Length == 0 ? "\uffff" : t.Album, c).ThenBy(t => t.DiscNo).ThenBy(t => t.TrackNo), "Length" => By(t => t.Duration), "Lyrics" => By(t => t.Lyrics).ThenBy(t => t.Title, c), "Added" => By(t => -t.AddedAt), _ => By(t => t.Title, c) };
        }
        shown = [.. q];
        var keep = List.SelectedItems.Cast<Track>().ToHashSet();
        List.ItemsSource = shown;
        if (keep.Count is > 0 and < 500) foreach (var t in shown.Where(keep.Contains)) List.SelectedItems.Add(t);

        Heading.Text = source.Title; Heading.ToolTip = source.Title;
        var total = shown.Sum(t => t.Duration); var parts = new List<string>();
        if (source.Sub.Length > 0) parts.Add(source.Sub);
        if (all.Count > 0) { parts.Add(filter.Length > 0 ? $"{shown.Count:N0} of {Library.Count(all.Count)}" : Library.Count(all.Count)); if (shown.Count > 0) parts.Add(total >= 3600 ? $"{(int)(total / 3600)} hr {(int)(total / 60) % 60} min" : $"{Math.Max(1, (int)(total / 60))} min"); }
        Sub.Text = string.Join("  ·  ", parts); Sub.Visibility = parts.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        Art.Visibility = source.Cover != null ? Visibility.Visible : Visibility.Collapsed;
        if (source.Cover is { } a) { Art.Round = a.Round; Art.Seed = a.Seed; Art.CoverKey = a.CoverKey; }

        bool none = shown.Count == 0; Head.Visibility = none ? Visibility.Collapsed : Visibility.Visible; Empty.Visibility = none ? Visibility.Visible : Visibility.Collapsed; Actions.Visibility = none ? Visibility.Collapsed : Visibility.Visible;
        AddButton.Visibility = source.IsLibrary && all.Count == 0 && !App.Library.Scanning ? Visibility.Visible : Visibility.Collapsed;
        EmptyText.Text = all.Count > 0 ? $"Nothing matches “{filter}”. Try part of a title, artist or album." : source.IsLibrary ? (App.Library.Scanning ? "Reading your music…" : "Choose the folder where your music is, or drop files and folders anywhere in this window. MP3, FLAC, M4A, OGG, Opus, WAV, WMA, APE, DSD and many more will play.") : source.Empty;
        foreach (var b in new[] { HTitle, HAlbum, HLyrics, HLength })
        {
            var tag = (string)b.Tag; bool on = sorted && (tag == sort || (tag == "Title" && sort is "Artist" or "Added" && tag == "Title"));
            b.Content = (tag == "Title" && sorted && sort is "Artist" or "Added" && tag == "Title" ? (sort == "Artist" ? "Artist" : "Recently added") : tag) + (on ? down ? "  ↓" : "  ↑" : ""); b.SetResourceReference(ForegroundProperty, on ? "TextDim" : "TextFaint");
        }
    }

    void Sort_Click(object s, RoutedEventArgs e)
    {
        var tag = (string)((FrameworkElement)s).Tag;
        // The first column holds title and artist, so it cycles through both.
        if (tag == "Title") (sort, down) = !sorted ? ("Title", false) : (sort, down) switch { ("Title", false) => ("Title", true), ("Title", true) => ("Artist", false), ("Artist", false) => ("Artist", true), ("Artist", true) => ("Added", false), _ => ("Title", false) };
        else (sort, down) = (tag, sorted && sort == tag && !down);
        sorted = true; App.Settings.SortBy = sort; App.Settings.SortDescending = down; Refresh();
    }

    static T? Up<T>(object? o) where T : DependencyObject { var d = o as DependencyObject; while (d != null && d is not T) d = d is Visual ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d); return d as T; }
    void PlayFrom(Track t) { if (t == P.Current && P.Queue.Count > 0) P.Toggle(); else P.PlayList(shown, t); }
    void List_DoubleClick(object s, MouseButtonEventArgs e) { if (e.ChangedButton == MouseButton.Left && Up<ButtonBase>(e.OriginalSource) == null && Up<ListBoxItem>(e.OriginalSource)?.DataContext is Track t) P.PlayList(shown, t); }
    void Go_Click(object s, RoutedEventArgs e) => PlayFrom((Track)((FrameworkElement)s).DataContext);
    void Heart_Click(object s, RoutedEventArgs e) => App.Library.ToggleLike((Track)((FrameworkElement)s).DataContext);
    void Play_Click(object s, RoutedEventArgs e) { P.Shuffle = false; P.PlayList(shown); }
    void Shuffle_Click(object s, RoutedEventArgs e) { P.Shuffle = true; P.PlayList(shown); }
    void Add_Click(object s, RoutedEventArgs e) => Main.AddFolderDialog();

    List<Track> Picked() => [.. List.SelectedItems.Cast<Track>().OrderBy(shown.IndexOf)];
    void List_KeyDown(object s, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && List.SelectedItem is Track t) P.PlayList(shown, t);
        else if (e.Key == Key.Delete && source.List is { } p && List.SelectedItems.Count > 0) App.Library.RemoveFromPlaylist(p, Picked());
        else return;
        e.Handled = true;
    }

    void List_Menu(object s, ContextMenuEventArgs e)
    {
        e.Handled = true; var sel = Picked(); if (sel.Count == 0) return;
        var m = new ContextMenu { PlacementTarget = List }; bool one = sel.Count == 1;
        MainWindow.Item(m, "Play", () => { if (one) P.PlayList(shown, sel[0]); else P.PlayList(sel); });
        MainWindow.Item(m, "Play next", () => P.PlayNext(sel));
        MainWindow.Item(m, "Add to queue", () => { P.Enqueue(sel); Main.Toast($"Added {Library.Count(sel.Count)} to the queue."); });
        var add = new MenuItem { Header = "Add to playlist" }; MainWindow.Item(add, "New playlist…", () => Main.NewPlaylist(sel));
        foreach (var p in App.Library.Playlists) MainWindow.Item(add, p.Name, () => { App.Library.AddToPlaylist(p, sel); Main.Toast($"Added {Library.Count(sel.Count)} to “{p.Name}”."); });
        m.Items.Add(add); m.Items.Add(new Separator());
        if (one)
        {
            MainWindow.Item(m, sel[0].Lyrics is LyricsState.Synced or LyricsState.Plain ? "Change lyrics…" : "Search lyrics by hand…", () => LyricsPicker.Open(Main, sel[0]));
            MainWindow.Item(m, "Find lyrics automatically", async () => await FindOne(sel[0]));
        }
        else { MainWindow.Item(m, $"Find lyrics for {sel.Count:N0} songs", async () => { await App.Lyrics.FindMany(sel); Main.Toast(App.Lyrics.Status); }); ((MenuItem)m.Items[^1]).IsEnabled = !App.Lyrics.Running; }
        m.Items.Add(new Separator());
        MainWindow.Item(m, sel.All(t => t.Liked) ? "Unlike" : "Like", () => { bool on = !sel.All(t => t.Liked); foreach (var t in sel.Where(t => t.Liked != on).ToList()) App.Library.ToggleLike(t); });
        if (one) MainWindow.Item(m, "Show file in folder", () => Process.Start("explorer.exe", $"/select,\"{sel[0].Path}\""));
        if (source.List is { } pl) MainWindow.Item(m, "Remove from this playlist", () => App.Library.RemoveFromPlaylist(pl, sel));
        MainWindow.Item(m, "Remove from library…", () => { if (PromptWindow.Confirm(Main, $"Remove {(one ? $"“{sel[0].Title}”" : Library.Count(sel.Count))} from the library?", "The files stay on your computer.", "Remove")) App.Library.Remove(sel); });
        m.IsOpen = true;
    }

    public static async Task FindOne(Track t)
    {
        try
        {
            switch (await App.Lyrics.Find(t))
            {
                case LyricsVerdict.Found: Main.Toast(t.Lyrics == LyricsState.Synced ? $"Found synced lyrics for “{t.Title}”." : t.Lyrics == LyricsState.Instrumental ? $"“{t.Title}” is instrumental." : $"Found lyrics for “{t.Title}”, without timing."); break;
                case LyricsVerdict.Review: LyricsPicker.Open(Main, t); break;
                case LyricsVerdict.NotFound: Main.Toast($"No lyrics found for “{t.Title}”. Search by hand to try another spelling."); break;
            }
        }
        catch (LyricsOfflineException e) { Main.Toast(e.Message + ". Check your internet connection and try again."); }
    }
}
