using System.IO;
using Windows.Media;
using Windows.Storage;
using Windows.Storage.Streams;

namespace Tonearm.Core;

/// <summary>Keyboard media keys, headset buttons and the Windows volume flyout.</summary>
public sealed class MediaKeys
{
    readonly SystemMediaTransportControls smtc;
    readonly Player player;
    DateTime lastTimeline;

    MediaKeys(Player p, IntPtr hwnd)
    {
        player = p;
        smtc = SystemMediaTransportControlsInterop.GetForWindow(hwnd);
        smtc.IsPlayEnabled = smtc.IsPauseEnabled = smtc.IsNextEnabled = smtc.IsPreviousEnabled = smtc.IsFastForwardEnabled = smtc.IsRewindEnabled = true;
        var ui = System.Windows.Threading.Dispatcher.CurrentDispatcher;
        smtc.ButtonPressed += (_, e) => ui.BeginInvoke(() =>
        {
            switch (e.Button)
            {
                case SystemMediaTransportControlsButton.Play: p.Play(); break;
                case SystemMediaTransportControlsButton.Pause: p.Pause(); break;
                case SystemMediaTransportControlsButton.Next: p.Next(); break;
                case SystemMediaTransportControlsButton.Previous: p.Previous(); break;
                case SystemMediaTransportControlsButton.FastForward: p.Skip(10); break;
                case SystemMediaTransportControlsButton.Rewind: p.Skip(-10); break;
            }
        });
        smtc.PlaybackPositionChangeRequested += (_, e) => ui.BeginInvoke(() => p.Seek(e.RequestedPlaybackPosition.TotalSeconds));
        p.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(Player.Current)) _ = Show();
            else if (e.PropertyName == nameof(Player.IsPlaying)) { Status(); Timeline(); }
            else if (e.PropertyName == nameof(Player.Position) && (DateTime.UtcNow - lastTimeline).TotalSeconds > 4) Timeline();
        };
        p.Seeked += Timeline;
        _ = Show();
    }

    public static MediaKeys? TryCreate(Player p, IntPtr hwnd)
    {
        try { return new(p, hwnd); }
        catch (Exception e) { Log.Write("media keys", e); return null; } // e.g. Windows N editions
    }

    void Status() => smtc.PlaybackStatus = player.Current == null ? MediaPlaybackStatus.Closed : player.IsPlaying ? MediaPlaybackStatus.Playing : MediaPlaybackStatus.Paused;

    void Timeline()
    {
        lastTimeline = DateTime.UtcNow;
        if (player.Current == null) return;
        smtc.UpdateTimelineProperties(new() { StartTime = TimeSpan.Zero, MinSeekTime = TimeSpan.Zero, Position = TimeSpan.FromSeconds(player.Position), EndTime = TimeSpan.FromSeconds(player.Duration), MaxSeekTime = TimeSpan.FromSeconds(player.Duration) });
    }

    async Task Show()
    {
        var t = player.Current;
        Status();
        var d = smtc.DisplayUpdater;
        if (t == null) { d.ClearAll(); d.Update(); return; }
        d.Type = MediaPlaybackType.Music;
        d.MusicProperties.Title = t.Title; d.MusicProperties.Artist = t.ArtistText; d.MusicProperties.AlbumTitle = t.Album;
        d.Thumbnail = null;
        try
        {
            if (Covers.PathOf(t.CoverKey) is { } f)
            {
                var file = await StorageFile.GetFileFromPathAsync(Path.GetFullPath(f));
                if (player.Current != t) return;
                d.Thumbnail = RandomAccessStreamReference.CreateFromFile(file);
            }
        }
        catch (Exception e) { Log.Write("media keys cover", e); }
        d.Update(); Timeline();
    }
}
