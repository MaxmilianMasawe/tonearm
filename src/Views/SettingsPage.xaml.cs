using System.IO;
using System.Windows;
using System.Windows.Controls;
using Tonearm.Core;

namespace Tonearm.Views;

public partial class SettingsPage : UserControl
{
    static readonly int[] Steps = [3, 5, 10, 15, 30, 60];
    static MainWindow Main => (MainWindow)Application.Current.MainWindow;
    bool filling;

    public SettingsPage()
    {
        InitializeComponent();
        string[,] k = { { "Space", "Play or pause" }, { "Left / Right", "Rewind or forward" }, { "Ctrl + Left / Right", "Previous or next song" }, { "[  and  ]", "Speed down or up 1% (with Shift: 5%)" }, { "-  and  =", "Pitch down or up 1% (with Shift: 5%)" }, { "0", "Speed and pitch back to 100%" }, { "Ctrl + Up / Down", "Volume" }, { "M", "Mute" }, { "Ctrl + L", "Lyrics" }, { "Up / Down", "Scroll lyrics in “Just read” mode" }, { "Ctrl + Q", "Up next" }, { "Ctrl + F", "Search" } };
        KeysGrid.ColumnDefinitions.Add(new() { Width = new(200) }); KeysGrid.ColumnDefinitions.Add(new());
        for (int i = 0; i < k.GetLength(0); i++)
        {
            KeysGrid.RowDefinitions.Add(new() { Height = new(30) });
            for (int c = 0; c < 2; c++) { var t = new TextBlock { Text = k[i, c], VerticalAlignment = VerticalAlignment.Center }; if (c == 1) t.SetResourceReference(TextBlock.ForegroundProperty, "TextDim"); else t.FontWeight = FontWeights.Medium; Grid.SetRow(t, i); Grid.SetColumn(t, c); KeysGrid.Children.Add(t); }
        }
    }

    public void Refresh()
    {
        filling = true; var s = App.Settings;
        Folders.Children.Clear();
        if (s.Folders.Count == 0) Folders.Children.Add(new TextBlock { Text = "No folders yet.", Style = (Style)FindResource("Dim"), Margin = new Thickness(0, 0, 0, 8) });
        foreach (var f in s.Folders)
        {
            var row = new DockPanel { Height = 40 };
            var b = new Button { Style = (Style)FindResource("ButtonBase"), Content = "Remove", Height = 32, Padding = new Thickness(12, 0, 12, 0), ToolTip = "Take this folder out of the library; files stay on disk" }; DockPanel.SetDock(b, Dock.Right);
            b.Click += (_, _) => { App.Library.RemoveFolder(f); Refresh(); };
            row.Children.Add(b); row.Children.Add(new TextBlock { Text = Directory.Exists(f) ? f : f + "  (not connected)", ToolTip = f, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis }); Folders.Children.Add(row);
        }
        var d = Engine.Devices(); Device.ItemsSource = new[] { "Windows default" }.Concat(d).ToList(); Device.SelectedIndex = s.Device != null && d.Contains(s.Device) ? d.IndexOf(s.Device) + 1 : 0;
        Step.ItemsSource = Steps.Select(x => $"{x} seconds").ToList(); Step.SelectedIndex = Math.Max(0, Array.IndexOf(Steps, s.SeekStep));
        Auto.IsChecked = s.AutoLyrics; Files.IsChecked = s.SaveLrcFiles; Texture.IsChecked = s.CoverTexture; TextureText.Text = $"Picks from {Designs.All.Length} designs by the cover’s colours, texture and shapes, without repeating recent ones. Turn this off for one calm colour."; filling = false;
    }

    void Add_Click(object s, RoutedEventArgs e) { Main.AddFolderDialog(); Refresh(); }
    async void Scan_Click(object s, RoutedEventArgs e) { int n = App.Library.Tracks.Count(); try { await App.Library.Scan(); int d = App.Library.Tracks.Count() - n; Main.Toast(d > 0 ? $"Added {Library.Count(d)}." : "Your library is up to date."); } catch (OperationCanceledException) { } }
    void Device_Changed(object s, SelectionChangedEventArgs e)
    {
        if (filling || Device.SelectedIndex < 0) return;
        var name = Device.SelectedIndex == 0 ? null : (string)Device.SelectedItem; App.Settings.Device = name; App.Settings.Save();
        if (!Engine.SelectDevice(name)) Main.Toast("That output could not be opened.");
    }
    void Step_Changed(object s, SelectionChangedEventArgs e) { if (!filling && Step.SelectedIndex >= 0) { App.Settings.SeekStep = Steps[Step.SelectedIndex]; App.Settings.Save(); } }
    void Texture_Click(object s, RoutedEventArgs e) { if (filling) return; App.Settings.CoverTexture = Texture.IsChecked == true; App.Settings.Save(); Main.Paint(); }
    void Lyrics_Click(object s, RoutedEventArgs e) { if (filling) return; App.Settings.AutoLyrics = Auto.IsChecked == true; App.Settings.SaveLrcFiles = Files.IsChecked == true; App.Settings.Save(); }
}
