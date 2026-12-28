using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using Tonearm.Core;
using Tonearm.Views;

namespace Tonearm;

public partial class MainWindow : Window
{
    static Player P => App.Player;
    readonly SongsView songs = new(); readonly LyricsPage lyricsPage = new(); readonly SettingsPage settingsPage = new(); readonly GridPage grid = new();
    MediaKeys? keys; Action? back;

    public MainWindow()
    {
        InitializeComponent();
        var s = App.Settings;
        if (s.Window is [var x, var y, var w, var h] && w >= MinWidth && h >= MinHeight && x + 100 < SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth && x + w - 100 > SystemParameters.VirtualScreenLeft && y >= SystemParameters.VirtualScreenTop - 10 && y + 100 < SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight)
        { WindowStartupLocation = WindowStartupLocation.Manual; (Left, Top, Width, Height) = (x, y, w, h); }
        if (s.Maximized) WindowState = WindowState.Maximized;

        NavSongs.IsChecked = true;
        FillPlaylists(); App.Library.Playlists.CollectionChanged += (_, _) => FillPlaylists();
        App.Library.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Library.ScanText)) ScanLabel.Text = App.Library.ScanText; };
        App.Library.Changed += () => { if (Page.Content == grid) grid.Refresh(); };
        grid.Opened += OpenAlbum;
        P.Problem += Toast;
        P.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Player.Current)) { Paint(); Title = P.Current is { } t ? $"{t.Title} - {t.ArtistText}" : "Tonearm"; } };
        P.Tick += () => { if (WindowState != WindowState.Minimized) { Deck.Tick(); if (Now.IsVisible) Now.Tick(); } };
        SourceInitialized += (_, _) => keys = MediaKeys.TryCreate(P, new WindowInteropHelper(this).Handle);
        StateChanged += (_, _) => Frame(); Loaded += (_, _) => Frame();
        Closing += (_, _) => { var r = RestoreBounds; if (!r.IsEmpty) s.Window = [r.X, r.Y, r.Width, r.Height]; s.Maximized = WindowState == WindowState.Maximized; };
        Wardrobe.Recent = App.Settings.RecentDesigns;
        PreviewKeyDown += Keys_Down;
        DragEnter += Drag; DragOver += Drag; DragLeave += (_, _) => DropHint.Visibility = Visibility.Collapsed;
        Drop += (_, e) => { DropHint.Visibility = Visibility.Collapsed; if (e.Data.GetData(DataFormats.FileDrop) is string[] f) Open(f, false); };
        Paint();
    }

    void Frame()
    {
        bool max = WindowState == WindowState.Maximized;
        Root.Margin = max ? new Thickness(SystemParameters.WindowResizeBorderThickness.Left + 4) : default; // Windows pushes a maximised frame past the screen edge
        MaxButton.Content = max ? "\uE923" : "\uE922"; MaxButton.ToolTip = max ? "Restore" : "Maximise";
    }

    // ── colour and design ──

    string? lookFor; Look? look;
    static string DesignKey(Track t) => t.CoverKey ?? "name:" + t.CoverSeed;

    public async void Paint()
    {
        var t = P.Current;
        if (t == null) { Theme.Rest(); return; }
        var key = DesignKey(t);
        if (lookFor != key)
        {
            var img = await Covers.Get(t.CoverKey, 480); if (P.Current != t) return;
            img ??= Controls.CoverView.Sleeve(t.CoverSeed);
            var l = await Task.Run(() => Look.From(img)); if (P.Current != t) return;
            (lookFor, look) = (key, l);
        }
        if (!App.Settings.CoverTexture) { Theme.Wear(look!.ColourOnly()); return; }
        look!.Design = Wardrobe.Pick(key, look); App.Settings.RecentDesigns = Wardrobe.Recent; Theme.Wear(look);
    }

    // ── navigation ──

    // Checked covers mouse, keyboard and screen readers; Click covers pressing the page you are already on.
    object? justChecked;
    void Nav_Checked(object s, RoutedEventArgs e) { justChecked = s; Dispatcher.BeginInvoke(() => justChecked = null); Go(s); }
    void Nav_Click(object s, RoutedEventArgs e) { if (s != justChecked) Go(s); }
    void Go(object s)
    {
        Search.Text = "";
        if (s == NavSongs) ShowSongs();
        else if (s == NavAlbums) ShowGrid(false);
        else if (s == NavArtists) ShowGrid(true);
        else if (s == NavLiked) Show(songs.Use(new("Liked", () => App.Library.Tracks.Where(t => t.Liked)) { Empty = "Songs you like will gather here. Press the heart next to any song." }));
        else if (s == NavLyrics) { lyricsPage.Refresh(); Show(lyricsPage); }
        else if (s == NavSettings) { settingsPage.Refresh(); Show(settingsPage); }
    }

    void Show(UIElement page, Action? goBack = null)
    {
        Page.Content = page; back = goBack; BackButton.Visibility = goBack != null ? Visibility.Visible : Visibility.Collapsed;
        if (Now.IsVisible) ToggleNow();
    }
    void ShowSongs() => Show(songs.Use(new("Songs", () => App.Library.Tracks) { IsLibrary = true }));
    void ShowGrid(bool artists) { grid.Use(artists); Show(grid); }
    void OpenAlbum(AlbumInfo a, bool artist)
    {
        Search.Text = "";
        var key = a.Key;
        Show(songs.Use(new(a.Name, () => (artist ? App.Library.Artists() : App.Library.Albums()).FirstOrDefault(x => x.Key == key)?.Tracks ?? []) { Sub = artist ? "" : a.Line, Cover = a, Ordered = true }), () => ShowGrid(artist));
    }
    void Back_Click(object s, RoutedEventArgs e) => back?.Invoke();

    void FillPlaylists()
    {
        PlaylistNav.Children.Clear();
        foreach (var p in App.Library.Playlists)
        {
            var b = new RadioButton { Style = (Style)FindResource("Nav"), GroupName = "Nav", Tag = "\uE90B", Content = p.Name };
            b.Checked += (_, _) => { Search.Text = ""; ShowPlaylist(p); };
            var m = new ContextMenu();
            Item(m, "Play", () => P.PlayList(App.Library.PlaylistTracks(p)));
            Item(m, "Rename…", () => { if (PromptWindow.Ask(this, "Rename playlist", p.Name, "Rename") is { } n) { App.Library.RenamePlaylist(p, n); FillPlaylists(); } });
            Item(m, "Delete…", () => { if (PromptWindow.Confirm(this, $"Delete “{p.Name}”?", "The songs stay in your library.", "Delete playlist")) { App.Library.DeletePlaylist(p); NavSongs.IsChecked = true; } });
            b.ContextMenu = m; PlaylistNav.Children.Add(b);
        }
    }
    public static void Item(ItemsControl m, string text, Action run) { var i = new MenuItem { Header = text }; i.Click += (_, _) => run(); m.Items.Add(i); }

    void ShowPlaylist(Playlist p) => Show(songs.Use(new(p.Name, () => App.Library.PlaylistTracks(p)) { List = p, Ordered = true, Empty = "This playlist is empty. Right-click a song and choose Add to playlist." }));
    void NewPlaylist_Click(object s, RoutedEventArgs e) => NewPlaylist([]);
    public void NewPlaylist(IEnumerable<Track> with)
    {
        if (PromptWindow.Ask(this, "New playlist", "", "Create") is not { } name) return;
        var p = App.Library.CreatePlaylist(name); var l = with.ToList();
        if (l.Count > 0) { App.Library.AddToPlaylist(p, l); Toast($"Added {Library.Count(l.Count)} to “{name}”."); }
    }

    // ── search ──

    void Search_TextChanged(object s, TextChangedEventArgs e)
    {
        if (Page.Content is not SongsView && Search.Text.Length > 0) { var q = Search.Text; if (NavSongs.IsChecked == true) ShowSongs(); else NavSongs.IsChecked = true; Search.Text = q; Search.CaretIndex = q.Length; }
        songs.Filter = Search.Text;
    }
    void Search_KeyDown(object s, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { if (Search.Text.Length > 0) Search.Text = ""; else songs.FocusList(); e.Handled = true; }
        else if (e.Key is Key.Down or Key.Enter) { songs.FocusList(); e.Handled = true; }
    }

    // ── files ──

    void Drag(object s, DragEventArgs e)
    {
        bool ok = e.Data.GetDataPresent(DataFormats.FileDrop); e.Effects = ok ? DragDropEffects.Copy : DragDropEffects.None; e.Handled = true;
        DropHint.Visibility = ok ? Visibility.Visible : Visibility.Collapsed;
    }

    public async void Open(string[] paths, bool play = true)
    {
        try
        {
            foreach (var d in paths.Where(Directory.Exists)) await App.Library.AddFolder(d);
            var files = paths.Where(File.Exists).Where(f => Library.Extensions.Contains(Path.GetExtension(f))).ToList();
            if (files.Count > 0)
            {
                var t = await App.Library.AddFiles(files);
                if (t.Count == 0) Toast("Nothing playable was found in those files.");
                else if (play || P.Current == null) P.PlayList(t, t[0]);
                else Toast($"Added {Library.Count(t.Count)}.");
            }
            else if (!paths.Any(Directory.Exists)) Toast("Those files are not music that Tonearm can play.");
        }
        catch (OperationCanceledException) { }
    }

    public async void Watch(Task t) { try { await t; } catch (OperationCanceledException) { } catch (Exception e) { Log.Write("background", e); Toast("Reading the music folders failed. Details were saved to the log file."); } }

    public void AddFolderDialog()
    {
        var d = new Microsoft.Win32.OpenFolderDialog { Title = "Choose a music folder", InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), Multiselect = true };
        if (d.ShowDialog(this) == true) Watch(AddAll(d.FolderNames));
        static async Task AddAll(string[] f) { foreach (var x in f) await App.Library.AddFolder(x); }
    }

    // ── overlays ──

    public void ToggleNow()
    {
        bool on = !Now.IsVisible; Now.Visibility = on ? Visibility.Visible : Visibility.Collapsed; Deck.NowOpen = on;
        if (on) { Now.Open(); Now.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180))); }
        Shell.Visibility = on ? Visibility.Hidden : Visibility.Visible;
    }
    public void ToggleQueue() { if (Now.IsVisible) ToggleNow(); QueueSide.Visibility = QueueSide.IsVisible ? Visibility.Collapsed : Visibility.Visible; Deck.QueueOpen = QueueSide.Visibility == Visibility.Visible; TopBar.Margin = new Thickness(28, 0, QueueSide.Visibility == Visibility.Visible ? 24 : 150, 0); }

    public void Toast(string text)
    {
        ToastText.Text = text;
        var a = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromSeconds(4.6) };
        a.KeyFrames.Add(new LinearDoubleKeyFrame(1, TimeSpan.FromSeconds(0.15))); a.KeyFrames.Add(new LinearDoubleKeyFrame(1, TimeSpan.FromSeconds(4.2))); a.KeyFrames.Add(new LinearDoubleKeyFrame(0, TimeSpan.FromSeconds(4.6)));
        ToastBox.BeginAnimation(OpacityProperty, a);
    }

    public void BringForward() { if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal; Activate(); Topmost = true; Topmost = false; }

    // ── keyboard ──

    void Keys_Down(object s, KeyEventArgs e)
    {
        var mod = Keyboard.Modifiers; var k = e.Key == Key.System ? e.SystemKey : e.Key;
        bool typing = Keyboard.FocusedElement is TextBox;
        if (mod == ModifierKeys.Control)
        {
            switch (k)
            {
                case Key.F: if (Now.IsVisible) ToggleNow(); Search.Focus(); Search.SelectAll(); break;
                case Key.Right when !typing: P.Next(); break;
                case Key.Left when !typing: P.Previous(); break;
                case Key.Up: P.Volume = Math.Min(1, P.Volume + 0.05); break;
                case Key.Down: P.Volume = Math.Max(0, P.Volume - 0.05); break;
                case Key.L: ToggleNow(); break;
                case Key.Q: ToggleQueue(); break;
                default: return;
            }
            e.Handled = true; return;
        }
        if (k == Key.Escape && Now.IsVisible) { ToggleNow(); e.Handled = true; return; }
        if (typing || mod is not (ModifierKeys.None or ModifierKeys.Shift)) return;
        double step = mod == ModifierKeys.Shift ? 5 : 1;
        bool onControl = Keyboard.FocusedElement is System.Windows.Controls.Primitives.RangeBase or ComboBox or ComboBoxItem;
        switch (k)
        {
            case Key.Space when Keyboard.FocusedElement is not CheckBox: P.Toggle(); break;
            case Key.Right when !onControl: P.Skip(App.Settings.SeekStep); break;
            case Key.Left when !onControl: P.Skip(-App.Settings.SeekStep); break;
            case Key.OemOpenBrackets: P.SetSpeed(P.Speed - step); break;
            case Key.OemCloseBrackets: P.SetSpeed(P.Speed + step); break;
            case Key.OemMinus: P.SetPitch(P.Pitch - step); break;
            case Key.OemPlus: P.SetPitch(P.Pitch + step); break;
            case Key.D0: P.ResetSound(); break;
            case Key.Up or Key.Down or Key.PageUp or Key.PageDown or Key.Home or Key.End when Now.IsVisible && !onControl: if (!Now.ScrollLyrics(k)) return; break;
            case Key.M: P.Muted = !P.Muted; break;
            default: return;
        }
        e.Handled = true;
    }

    void Min_Click(object s, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    void Max_Click(object s, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    void Close_Click(object s, RoutedEventArgs e) => Close();
}
