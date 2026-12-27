using System.Windows;
using System.Windows.Controls;
using Tonearm.Core;

namespace Tonearm.Views;

/// <summary>Albums or artists as a wall of covers. Only visible rows exist, so big libraries stay quick.</summary>
public partial class GridPage : UserControl
{
    List<AlbumInfo> items = []; bool artists; int cols;
    public event Action<AlbumInfo, bool>? Opened;
    public GridPage() => InitializeComponent();

    public void Use(bool byArtist) { artists = byArtist; Refresh(); }
    public void Refresh()
    {
        items = artists ? App.Library.Artists() : App.Library.Albums();
        Heading.Text = artists ? "Artists" : "Albums";
        Sub.Text = items.Count == 0 ? (artists ? "Artists appear here once you add music." : "Albums appear here once you add music that has album names.") : artists ? (items.Count == 1 ? "1 artist" : $"{items.Count:N0} artists") : items.Count == 1 ? "1 album" : $"{items.Count:N0} albums";
        cols = 0; Arrange();
    }
    void Rows_SizeChanged(object s, SizeChangedEventArgs e) { if (e.WidthChanged) Arrange(); }
    void Arrange()
    {
        double w = Rows.ActualWidth - 14; if (w < 100) return;
        int n = Math.Max(2, (int)(w / 186)); Rows.Tag = Math.Floor(w / n);
        if (n == cols) return;
        cols = n; Rows.ItemsSource = items.Chunk(n).ToList();
    }
    void Tile_Click(object s, RoutedEventArgs e) => Opened?.Invoke((AlbumInfo)((FrameworkElement)s).DataContext, artists);
}
