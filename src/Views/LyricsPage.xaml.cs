using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Tonearm.Core;

namespace Tonearm.Views;

/// <summary>Bulk lyrics search, and a place to settle the uncertain ones.</summary>
public partial class LyricsPage : UserControl
{
    static LyricsService S => App.Lyrics;
    static MainWindow Main => (MainWindow)Application.Current.MainWindow;
    string kind = "None"; List<Track> shown = [];

    public LyricsPage()
    {
        InitializeComponent();
        S.PropertyChanged += (_, _) => Progress();
        S.Updated += _ => { Counts(); if (!S.Running) Refresh(); }; // rows stay put while a search is running
        App.Library.Changed += () => { if (IsVisible && !S.Running) Refresh(); };
    }

    static bool Has(Track t) => t.Lyrics is LyricsState.Synced or LyricsState.Plain or LyricsState.Instrumental;

    public void Refresh()
    {
        shown = [.. App.Library.Tracks.Where(t => kind == "All" || (kind == "None" ? t.WantsLyrics : t.Lyrics.ToString() == kind)).OrderBy(t => t.ArtistText, StringComparer.CurrentCultureIgnoreCase).ThenBy(t => t.Title, StringComparer.CurrentCultureIgnoreCase)];
        List.ItemsSource = shown; Counts(); Progress();
        Empty.Text = shown.Count > 0 ? "" : kind switch { "None" => App.Library.Tracks.Any() ? "Every song has been looked up." : "Add music first, then find lyrics for all of it here.", "Review" => "Nothing to check. Uncertain matches wait here for your decision instead of being applied.", "NotFound" => "No misses so far.", _ => "Nothing here yet." };
    }

    void Counts()
    {
        var all = App.Library.Tracks.ToList(); int N(LyricsState s) => all.Count(t => t.Lyrics == s);
        Sub.Text = all.Count == 0 ? "Finds lyrics online for one song or your whole library." : $"{all.Count(Has):N0} of {Library.Count(all.Count)} have lyrics";
        foreach (RadioButton c in Chips.Children) c.Content = (string)c.Tag switch { "None" => $"To search  {all.Count(t => t.WantsLyrics):N0}", "Review" => $"Check match  {N(LyricsState.Review):N0}", "NotFound" => $"Not found  {N(LyricsState.NotFound):N0}", "Plain" => $"Text only  {N(LyricsState.Plain):N0}", "Synced" => $"Synced  {N(LyricsState.Synced):N0}", _ => $"All  {all.Count:N0}" };
        Label();
    }

    List<Track> Targets() => List.SelectedItems.Count > 0 ? [.. List.SelectedItems.Cast<Track>()] : kind == "All" ? [.. shown.Where(t => !Has(t) || t.WantsLyrics)] : shown;
    void Label()
    {
        int n = Targets().Count; bool sel = List.SelectedItems.Count > 0;
        FindButton.Content = n == 0 ? "Find lyrics" : (kind is "NotFound" or "Review" ? "Search again for " : kind is "Plain" ? "Look for synced lyrics for " : "Find lyrics for ") + (sel ? $"{n:N0} selected" : Library.Count(n));
        FindButton.IsEnabled = n > 0;
    }

    void Progress()
    {
        bool r = S.Running; FindButton.Visibility = r ? Visibility.Collapsed : Visibility.Visible; StopButton.Visibility = Bar.Visibility = r ? Visibility.Visible : Visibility.Collapsed;
        Bar.Maximum = Math.Max(1, S.Total); Bar.Value = S.Done;
        StatusText.Text = r ? $"{S.Done:N0} of {S.Total:N0} searched, {S.Found:N0} found" + (S.Review > 0 ? $", {S.Review:N0} to check" : "") : S.Status;
    }

    async void Find_Click(object s, RoutedEventArgs e) { var t = Targets(); List.UnselectAll(); await S.FindMany(t); Refresh(); if (!IsVisible) Main.Toast(S.Status); }
    void Stop_Click(object s, RoutedEventArgs e) => S.Stop();
    void Chip_Click(object s, RoutedEventArgs e) { kind = (string)((FrameworkElement)s).Tag; if (Chips != null && IsInitialized) Refresh(); }
    void List_SelectionChanged(object s, SelectionChangedEventArgs e) => Label();
    void Choose_Click(object s, RoutedEventArgs e) => LyricsPicker.Open(Main, (Track)((FrameworkElement)s).DataContext);
    void List_DoubleClick(object s, MouseButtonEventArgs e) { if ((e.OriginalSource as FrameworkElement)?.DataContext is Track t && e.OriginalSource is not Button) App.Player.PlayList(shown, t); }
}
