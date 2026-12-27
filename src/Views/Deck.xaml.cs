using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Tonearm.Core;

namespace Tonearm.Views;

/// <summary>The bar at the bottom: transport, waveform, speed and pitch.</summary>
public partial class Deck : UserControl
{
    static Player P => App.Player;
    static MainWindow Main => (MainWindow)Application.Current.MainWindow;
    CancellationTokenSource? wave; Track? waveFor; bool syncing, filling; DateTime closedAt;

    public Deck()
    {
        InitializeComponent();
        if (App.Player == null) return;
        Wave.SeekTo += P.Seek; SpeedFader.Changed += P.SetSpeed; PitchFader.Changed += P.SetPitch;
        SoundPopup.CustomPopupPlacementCallback = (p, t, _) => [new CustomPopupPlacement(new Point((t.Width - p.Width) / 2, -p.Height - 14), PopupPrimaryAxis.None)];
        P.PropertyChanged += (_, e) =>
        {
            switch (e.PropertyName)
            {
                case nameof(Player.Current): Song(); break;
                case nameof(Player.IsPlaying): PlayIcon(); break;
                case nameof(Player.Speed) or nameof(Player.Pitch) or nameof(Player.Linked) or nameof(Player.KeepVoice): Sound(); break;
                case nameof(Player.Volume) or nameof(Player.Muted): Vol(); break;
                case nameof(Player.Shuffle) or nameof(Player.Repeat): Modes(); break;
                case nameof(Player.Duration): Sound(); break;
            }
        };
        App.Library.Changed += Heart;
        Song(); PlayIcon(); Sound(); Vol(); Modes();
    }

    public bool NowOpen { set { LyricsButton.Tag = value ? "On" : null; LyricsButton.ToolTip = value ? "Close lyrics" : "Lyrics"; CoverButton.ToolTip = value ? "Close lyrics" : "Show lyrics"; } }
    public bool QueueOpen { set => QueueButton.Tag = value ? "On" : null; }

    public void Tick()
    {
        if (Wave.Maximum != P.Duration) Wave.Maximum = P.Duration;
        Wave.Value = P.Position;
        var e = Track.Clock(P.Position); if (Elapsed.Text != e) Elapsed.Text = e;
        var d = Track.Clock(P.Duration); if (Total.Text != d) Total.Text = d;
    }

    void Song()
    {
        var t = P.Current; bool on = t != null;
        Info.Visibility = on ? Visibility.Visible : Visibility.Hidden;
        foreach (var b in new Control[] { PlayButton, PrevButton, NextButton, RewindButton, ForwardButton, Wave, LyricsButton }) b.IsEnabled = on;
        int s = App.Settings.SeekStep; RewindButton.ToolTip = $"Rewind {s} seconds (hold to keep going)"; ForwardButton.ToolTip = $"Forward {s} seconds (hold to keep going)";
        if (t != null) { TitleText.Text = t.Title; TitleText.ToolTip = t.Title; ArtistText.Text = t.ArtistText; Cover.Seed = t.CoverSeed; Cover.CoverKey = t.CoverKey; }
        Heart(); Tick();
        if (t != waveFor) _ = LoadWave(t);
    }

    async Task LoadWave(Track? t)
    {
        waveFor = t; wave?.Cancel(); Wave.SetPeaks(null);
        if (t == null) return;
        var cts = wave = new CancellationTokenSource();
        try
        {
            if (App.Db.GetWaveform(t.Id) is { } b) { Wave.SetPeaks([.. b.Select(x => x / 255f)]); return; }
            await Task.Delay(250, cts.Token); // skipping through songs should not read every one of them
            var r = await Engine.Waveform(t.Path, 600, cts.Token);
            if (r is not { } w) return;
            App.Db.SaveWaveform(t.Id, [.. w.peaks.Select(x => (byte)Math.Clamp(x * 255, 0, 255))]);
            App.Library.ExactDuration(t, w.duration);
            if (!cts.IsCancellationRequested) Wave.SetPeaks(w.peaks);
        }
        catch (OperationCanceledException) { }
    }

    void PlayIcon() { PlayButton.Content = P.IsPlaying ? "\uE769" : "\uE768"; PlayButton.ToolTip = P.IsPlaying ? "Pause" : "Play"; }
    void Heart() { bool l = P.Current?.Liked == true; LikeButton.Content = l ? "\uEB52" : "\uEB51"; LikeButton.ToolTip = l ? "Unlike" : "Like"; LikeButton.SetResourceReference(ForegroundProperty, l ? "Accent" : "TextDim"); }
    void Modes()
    {
        ShuffleButton.Tag = P.Shuffle ? "On" : null; ShuffleButton.ToolTip = P.Shuffle ? "Shuffle is on" : "Shuffle is off";
        RepeatButton.Tag = P.Repeat != RepeatMode.Off ? "On" : null; RepeatButton.Content = P.Repeat == RepeatMode.One ? "\uE8ED" : "\uE8EE";
        RepeatButton.ToolTip = P.Repeat switch { RepeatMode.One => "Repeating this song", RepeatMode.All => "Repeating the queue", _ => "Repeat is off" };
    }
    void Vol()
    {
        syncing = true; VolumeSlider.Value = P.Muted ? 0 : P.Volume; syncing = false;
        MuteButton.Content = P.Muted || P.Volume == 0 ? "\uE74F" : P.Volume < 0.35 ? "\uE993" : P.Volume < 0.7 ? "\uE994" : "\uE767"; MuteButton.ToolTip = P.Muted ? "Unmute" : "Mute";
    }

    static string Num(double v) => v.ToString("0.#", CultureInfo.CurrentCulture);
    void Sound()
    {
        SpeedRead.Text = Num(P.Speed) + "%"; PitchRead.Text = Num(P.Pitch) + "%";
        SpeedRead.SetResourceReference(TextBlock.ForegroundProperty, P.Speed != 100 ? "Accent" : "Text"); PitchRead.SetResourceReference(TextBlock.ForegroundProperty, P.Pitch != 100 ? "Accent" : "Text");
        AutomationProperties.SetHelpText(SoundButton, $"Speed {Num(P.Speed)} percent, pitch {Num(P.Pitch)} percent");
        SpeedFader.Value = P.Speed; PitchFader.Value = P.Pitch;
        if (!SpeedBox.IsKeyboardFocused) SpeedBox.Text = Num(P.Speed) + "%";
        if (!PitchBox.IsKeyboardFocused) PitchBox.Text = Num(P.Pitch) + "%";
        SpeedNote.Text = P.Current == null || P.Speed == 100 ? "Original speed" : $"{Track.Clock(P.Duration)} takes {Track.Clock(P.Duration / (P.Speed / 100))}";
        double st = 12 * Math.Log2(P.Pitch / 100);
        PitchNote.Text = P.Pitch == 100 ? "Original pitch" : $"{(st > 0 ? "+" : "−")}{Math.Abs(st):0.0#} semitones";
        filling = true; LinkBox.IsChecked = P.Linked; VoiceBox.IsChecked = P.KeepVoice; filling = false; ResetButton.IsEnabled = P.Speed != 100 || P.Pitch != 100;
    }

    void Commit(TextBox b)
    {
        var s = b.Text.Trim().TrimEnd('%').Trim().Replace(',', '.');
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) { if (b == SpeedBox) P.SetSpeed(v); else P.SetPitch(v); }
        SpeedBox.Text = Num(P.Speed) + "%"; PitchBox.Text = Num(P.Pitch) + "%";
    }
    void Box_Commit(object s, KeyboardFocusChangedEventArgs e) => Commit((TextBox)s);
    void Box_Focus(object s, KeyboardFocusChangedEventArgs e) { var b = (TextBox)s; b.Text = b.Text.TrimEnd('%'); b.Dispatcher.BeginInvoke(b.SelectAll); }
    void Box_KeyDown(object s, KeyEventArgs e)
    {
        var b = (TextBox)s;
        double d = e.Key switch { Key.Up => 1, Key.Down => -1, Key.PageUp => 10, Key.PageDown => -10, _ => 0 };
        if (e.Key == Key.Enter) { Commit(b); b.Text = b.Text.TrimEnd('%'); b.SelectAll(); e.Handled = true; }
        else if (d != 0) { Commit(b); if (b == SpeedBox) P.SetSpeed(P.Speed + d); else P.SetPitch(P.Pitch + d); b.Text = Num(b == SpeedBox ? P.Speed : P.Pitch); b.SelectAll(); e.Handled = true; }
    }
    void Step_Click(object s, RoutedEventArgs e)
    {
        var tag = (string)((FrameworkElement)s).Tag; double d = tag[1] == '+' ? 1 : -1;
        if (tag[0] == 'S') P.SetSpeed(P.Speed + d); else P.SetPitch(P.Pitch + d);
    }
    void Link_Click(object s, RoutedEventArgs e) { if (!filling) P.Linked = LinkBox.IsChecked == true; }
    void Voice_Click(object s, RoutedEventArgs e) { if (!filling) P.KeepVoice = VoiceBox.IsChecked == true; }
    void Reset_Click(object s, RoutedEventArgs e) => P.ResetSound();
    void Sound_Click(object s, RoutedEventArgs e) { if ((DateTime.UtcNow - closedAt).TotalMilliseconds > 250) { Sound(); SoundPopup.IsOpen = true; } }
    void Sound_Closed(object? s, EventArgs e) => closedAt = DateTime.UtcNow;

    void Play_Click(object s, RoutedEventArgs e) => P.Toggle();
    void Prev_Click(object s, RoutedEventArgs e) => P.Previous();
    void Next_Click(object s, RoutedEventArgs e) => P.Next();
    void Rewind_Click(object s, RoutedEventArgs e) => P.Skip(-App.Settings.SeekStep);
    void Forward_Click(object s, RoutedEventArgs e) => P.Skip(App.Settings.SeekStep);
    void Shuffle_Click(object s, RoutedEventArgs e) { P.Shuffle = !P.Shuffle; Modes(); }
    void Repeat_Click(object s, RoutedEventArgs e) { P.Repeat = (RepeatMode)(((int)P.Repeat + 1) % 3); Modes(); }
    void Like_Click(object s, RoutedEventArgs e) { if (P.Current is { } t) App.Library.ToggleLike(t); }
    void Mute_Click(object s, RoutedEventArgs e) => P.Muted = !P.Muted;
    void Volume_Changed(object s, RoutedPropertyChangedEventArgs<double> e) { if (!syncing && App.Player != null) P.Volume = e.NewValue; }
    void Volume_Wheel(object s, MouseWheelEventArgs e) { P.Volume = Math.Clamp(P.Volume + Math.Sign(e.Delta) * 0.04, 0, 1); e.Handled = true; }
    void Now_Click(object s, RoutedEventArgs e) => Main.ToggleNow();
    void Queue_Click(object s, RoutedEventArgs e) => Main.ToggleQueue();
}
