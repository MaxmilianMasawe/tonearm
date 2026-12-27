using CommunityToolkit.Mvvm.ComponentModel;

namespace Tonearm.Core;

public enum LyricsState { None, Synced, Plain, Instrumental, Review, NotFound }

public partial class Track : ObservableObject
{
    public long Id;
    public string Path { get; set; } = "";
    public string Title { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Album { get; set; } = "";
    public string AlbumArtist { get; set; } = "";
    public string Genre { get; set; } = "";
    public int Year { get; set; }
    public int TrackNo { get; set; }
    public int DiscNo { get; set; }
    public string Codec { get; set; } = "";
    public int Bitrate { get; set; }
    public int SampleRate { get; set; }
    public int Bits { get; set; }
    public string? CoverKey { get; set; }
    public long AddedAt { get; set; }
    public long Mtime { get; set; }
    public long Size { get; set; }
    public bool Missing { get; set; }
    public bool Hidden { get; set; }
    public bool Visible => !Missing && !Hidden;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(LengthText))] double duration;
    [ObservableProperty] bool liked;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(LyricsText))] LyricsState lyrics;
    /// <summary>What the lyrics finder is doing with this song right now; empty when idle.</summary>
    [ObservableProperty, NotifyPropertyChangedFor(nameof(LyricsText))] string lyricsActivity = "";
    /// <summary>An online search for time-synced lyrics has been done, or the user picked these lyrics.</summary>
    public bool TimingChecked { get; set; }
    /// <summary>Worth searching for: no lyrics yet, or only untimed text that was never compared with the online databases.</summary>
    public bool WantsLyrics => Lyrics == LyricsState.None || (Lyrics == LyricsState.Plain && !TimingChecked);
    [ObservableProperty] bool isCurrent;
    [ObservableProperty] bool isSounding;

    public string ArtistText => Artist.Length > 0 ? Artist : "Unknown artist";
    public string AlbumText => Album.Length > 0 ? Album : "—";
    public string LengthText => Clock(Duration);
    public string CoverSeed => Album.Length > 0 ? AlbumKey : Title;
    public string AlbumKey => (AlbumArtist.Length > 0 ? AlbumArtist : Album.Length > 0 && Artist.Length > 0 ? Artist : "") + "\u001f" + Album;

    public string LyricsText => LyricsActivity.Length > 0 ? LyricsActivity : Lyrics switch
    {
        LyricsState.Synced => "Synced",
        LyricsState.Plain => "Text only",
        LyricsState.Instrumental => "Instrumental",
        LyricsState.Review => "Check match",
        LyricsState.NotFound => "Not found",
        _ => "No lyrics yet",
    };

    public string FormatText
    {
        get
        {
            var s = Codec switch { var c when c.StartsWith("pcm") => "WAV", "wmav2" or "wmav1" => "WMA", "vorbis" => "OGG", var c => c.ToUpperInvariant() };
            if (SampleRate > 0) s += $"  {SampleRate / 1000.0:0.#} kHz";
            if (Bitrate > 0) s += $"  {Bitrate / 1000} kbps";
            return s;
        }
    }

    public static string Clock(double sec)
    {
        if (!(sec >= 0) || sec > 1e7) sec = 0;
        var t = (long)sec;
        return t >= 3600 ? $"{t / 3600}:{t / 60 % 60:00}:{t % 60:00}" : $"{t / 60}:{t % 60:00}";
    }
}

public partial class Playlist : ObservableObject
{
    public long Id;
    [ObservableProperty] string name = "";
}
