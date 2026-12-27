using System.Windows;
using System.Windows.Controls;
using Tonearm.Core;

namespace Tonearm.Views;

/// <summary>Search by hand, compare candidates, edit or paste lyrics.</summary>
public partial class LyricsPicker : Window
{
    readonly Track track; CancellationTokenSource? search; string original = "";

    LyricsPicker(Window owner, Track t)
    {
        InitializeComponent(); Owner = owner; track = t;
        ForText.Text = $"For “{t.Title}” by {t.ArtistText}, {t.LengthText}";
        TitleBox.Text = Names.SearchTitle(t.Title); ArtistBox.Text = Names.MainArtist(t.Artist);
        var have = App.Lyrics.Get(t); RemoveButton.Visibility = have != null ? Visibility.Visible : Visibility.Collapsed;
        Preview.Text = original = have?.Synced ?? have?.Plain ?? ""; Update();
        Loaded += (_, _) => Search_Click(this, new()); Closed += (_, _) => search?.Cancel();
    }

    public static void Open(Window owner, Track t) => new LyricsPicker(owner, t).ShowDialog();

    async void Search_Click(object s, RoutedEventArgs e)
    {
        var title = TitleBox.Text.Trim(); var artist = ArtistBox.Text.Trim(); if (title.Length + artist.Length == 0) return;
        search?.Cancel(); var c = search = new CancellationTokenSource();
        Hits.ItemsSource = null; Note.Text = "Searching…";
        try
        {
            var hits = await App.Lyrics.Finder.Browse(title, artist, track.Duration, c.Token);
            if (c.IsCancellationRequested) return;
            Hits.ItemsSource = hits; Note.Text = hits.Count == 0 ? "Nothing found. Try a shorter title, or paste lyrics on the right." : "";
            if (hits.Count > 0 && (original.Length == 0 || s == SearchButton)) Hits.SelectedIndex = 0;
        }
        catch (OperationCanceledException) { }
        catch (LyricsOfflineException x) { Note.Text = x.Message + ". Check your internet connection and search again."; }
    }

    void Hits_SelectionChanged(object s, SelectionChangedEventArgs e) { if (Hits.SelectedItem is LyricsHit h) { Preview.Text = h.Words; Preview.ScrollToHome(); Update(); } }
    void Preview_TextChanged(object s, TextChangedEventArgs e) => Update();

    void Update()
    {
        if (UseButton == null) return;
        var h = Hits.SelectedItem as LyricsHit; bool untouched = h != null && Preview.Text.Replace("\r", "") == h.Words;
        UseButton.IsEnabled = Preview.Text.Trim().Length > 0 || (h?.Instrumental ?? false); UseButton.Content = untouched || Preview.Text.Length == 0 ? "Use these lyrics" : "Save lyrics";
        Hint.Text = untouched && h!.Synced != null && h.LengthGap > 3 ? $"This version is {h.LengthGap:0} seconds {(h.Duration > track.Duration ? "longer" : "shorter")} than your file, so the timing may be off." : "You can edit the text before using it, or paste your own.";
    }

    void Use_Click(object s, RoutedEventArgs e)
    {
        var text = Preview.Text.Replace("\r", "").Trim(); var h = Hits.SelectedItem as LyricsHit;
        if (h != null && (text == h.Words.Trim() || text.Length == 0)) App.Lyrics.Apply(track, h, h.Synced != null);
        else if (Lrc.IsSynced(text)) App.Lyrics.Set(track, text, Lrc.ToPlain(text), "Edited"); else App.Lyrics.Set(track, null, text, "Edited");
        DialogResult = true;
    }
    void Remove_Click(object s, RoutedEventArgs e) { App.Lyrics.Set(track, null, null, ""); DialogResult = true; }
}
