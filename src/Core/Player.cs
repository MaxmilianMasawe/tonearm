using System.Collections.ObjectModel;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Tonearm.Core;

public enum RepeatMode { Off, All, One }

public partial class QueueItem(Track track) : ObservableObject
{
    public Track Track { get; } = track;
    [ObservableProperty] bool isCurrent;
}

/// <summary>Queue, transport, speed and pitch. Lives on the UI thread; the engine does the real-time work.</summary>
public partial class Player : ObservableObject
{
    public const double Min = 10, Max = 400;

    readonly Settings settings;
    readonly Library library;
    readonly DispatcherTimer timer;
    int nextToken = 1;                 // engine ids; a fresh one for every load
    int curToken, queuedToken;         // what the engine is playing / has lined up
    QueueItem? queuedItem;
    int failures;
    List<QueueItem>? unshuffled;       // original order while shuffle is on
    DateTime lastSave = DateTime.UtcNow, lastNextCheck;
    bool ended;

    public ObservableCollection<QueueItem> Queue { get; } = [];
    [ObservableProperty] int index = -1;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasTrack))] Track? current;
    [ObservableProperty] bool isPlaying;
    [ObservableProperty] double position;
    [ObservableProperty] double duration;
    [ObservableProperty] double speed, pitch;
    [ObservableProperty] double volume;
    [ObservableProperty] bool muted, shuffle, linked, keepVoice;
    [ObservableProperty] RepeatMode repeat;

    public bool HasTrack => Current != null;
    public event Action<string>? Problem;
    public event Action? Tick;
    public event Action? Seeked;

    public Player(Settings s, Library lib)
    {
        settings = s; library = lib;
        speed = Clamp(s.Speed); pitch = Clamp(s.Pitch); volume = Math.Clamp(s.Volume, 0, 1);
        linked = s.Linked; keepVoice = s.KeepVoice; shuffle = s.Shuffle;
        Enum.TryParse(s.Repeat, out repeat);
        Engine.SetSpeed(speed); Engine.SetPitch(pitch); Engine.SetVolume(volume); Engine.SetKeepVoice(keepVoice);
        timer = new DispatcherTimer(DispatcherPriority.Input) { Interval = TimeSpan.FromMilliseconds(33) };
        timer.Tick += (_, _) => Poll();
        timer.Start();
    }

    /// <summary>Puts back the queue from last time, paused where it stopped.</summary>
    public void Restore()
    {
        var items = settings.Queue.Select(library.Find).ToList();
        var cur = settings.QueueIndex >= 0 && settings.QueueIndex < items.Count ? items[settings.QueueIndex] : null;
        foreach (var t in items) if (t is { Visible: true }) Queue.Add(new(t));
        if (cur is not { Visible: true }) { if (Queue.Count == 0) return; cur = Queue[0].Track; settings.Position = 0; }
        Start(Queue.ToList().FindIndex(q => q.Track == cur), false, settings.Position);
    }

    // ── queue ──

    public void PlayList(IEnumerable<Track> tracks, Track? first = null)
    {
        var items = tracks.Select(t => new QueueItem(t)).ToList();
        if (items.Count == 0) return;
        unshuffled = null;
        int i = first == null ? (Shuffle ? Random.Shared.Next(items.Count) : 0) : Math.Max(0, items.FindIndex(q => q.Track == first));
        if (Shuffle)
        {
            unshuffled = [.. items];
            var head = items[i]; items.RemoveAt(i);
            Mix(items); items.Insert(0, head); i = 0;
        }
        Queue.Clear(); foreach (var q in items) Queue.Add(q);
        Start(i, true);
    }

    static void Mix(List<QueueItem> l) { for (int i = l.Count - 1; i > 0; i--) { int j = Random.Shared.Next(i + 1); (l[i], l[j]) = (l[j], l[i]); } }

    public void PlayNext(IEnumerable<Track> tracks)
    {
        int at = Index + 1; var add = tracks.Select(t => new QueueItem(t)).ToList();
        if (Current == null) { PlayList(tracks); return; }
        foreach (var q in add) Queue.Insert(at++, q);
        unshuffled?.AddRange(add);
        LineUp();
    }

    public void Enqueue(IEnumerable<Track> tracks)
    {
        if (Current == null) { PlayList(tracks); return; }
        foreach (var t in tracks) { var q = new QueueItem(t); Queue.Add(q); unshuffled?.Add(q); }
        LineUp();
    }

    public void RemoveAt(int i)
    {
        if (i < 0 || i >= Queue.Count) return;
        bool wasCurrent = i == Index, play = IsPlaying;
        unshuffled?.Remove(Queue[i]); Queue.RemoveAt(i);
        if (i < Index) Index--;
        else if (wasCurrent)
        {
            if (Queue.Count == 0) { Clear(); return; }
            Start(Math.Min(i, Queue.Count - 1), play);
            return;
        }
        LineUp();
    }

    public void Move(int from, int to)
    {
        if (from < 0 || from >= Queue.Count || to < 0 || to >= Queue.Count || from == to) return;
        var cur = Index >= 0 ? Queue[Index] : null;
        Queue.Move(from, to);
        if (cur != null) Index = Queue.IndexOf(cur);
        LineUp();
    }

    public void ClearUpcoming() { while (Queue.Count > Index + 1) { unshuffled?.Remove(Queue[^1]); Queue.RemoveAt(Queue.Count - 1); } LineUp(); }

    void Clear()
    {
        Engine.Stop(); Queue.Clear(); unshuffled = null; curToken = queuedToken = 0; queuedItem = null;
        SetCurrent(-1); IsPlaying = false; Position = Duration = 0;
    }

    partial void OnShuffleChanged(bool value)
    {
        settings.Shuffle = value;
        if (Current == null) return;
        var cur = Queue[Index];
        List<QueueItem> order;
        if (value)
        {
            unshuffled = [.. Queue];
            var rest = Queue.Where(q => q != cur).ToList(); Mix(rest);
            order = [cur, .. rest];
        }
        else { order = unshuffled ?? [.. Queue]; unshuffled = null; }
        Queue.Clear(); foreach (var q in order) Queue.Add(q);
        Index = Queue.IndexOf(cur);
        LineUp();
    }
    partial void OnRepeatChanged(RepeatMode value) { settings.Repeat = value.ToString(); LineUp(); }

    // ── transport ──

    public void PlayAt(int i) { failures = 0; Start(i, true); }

    void Start(int i, bool play, double at = 0)
    {
        if (i < 0 || i >= Queue.Count) return;
        curToken = nextToken++; queuedToken = 0; queuedItem = null; ended = false;
        SetCurrent(i);
        Position = at; Duration = Queue[i].Track.Duration;
        Engine.Load(Queue[i].Track.Path, curToken, at, play);
        IsPlaying = play;
        LineUp();
    }

    void SetCurrent(int i)
    {
        foreach (var q in Queue) q.IsCurrent = false;
        if (Current != null) Current.IsCurrent = Current.IsSounding = false;
        Index = i;
        var t = i >= 0 ? Queue[i].Track : null;
        if (t != null) { Queue[i].IsCurrent = true; t.IsCurrent = true; t.IsSounding = IsPlaying; }
        if (t == Current && t != null) OnPropertyChanged(nameof(Current)); else Current = t;
    }

    int NextIndex(bool auto)
    {
        if (Queue.Count == 0) return -1;
        if (auto && Repeat == RepeatMode.One) return Index;
        if (Index + 1 < Queue.Count) return Index + 1;
        return Repeat != RepeatMode.Off || !auto ? 0 : -1;
    }

    /// <summary>Tells the engine what follows, so the change of songs has no gap.</summary>
    void LineUp()
    {
        if (Current == null) return;
        int n = NextIndex(true);
        if (n < 0) { if (queuedToken != 0) { queuedToken = 0; queuedItem = null; Engine.SetNext(null, 0); } return; }
        if (queuedToken != 0 && queuedItem == Queue[n] && Engine.NextId() == queuedToken) return;
        queuedToken = nextToken++; queuedItem = Queue[n];
        Engine.SetNext(queuedItem.Track.Path, queuedToken);
    }

    public void Toggle()
    {
        if (Current == null) return;
        if (IsPlaying) { Engine.Pause(); IsPlaying = false; return; }
        if (ended) { Start(NextIndex(true) is >= 0 and var n ? n : Index, true); return; }
        Engine.Play(); IsPlaying = true;
    }
    public void Pause() { if (IsPlaying) Toggle(); }
    public void Play() { if (!IsPlaying) Toggle(); }

    public void Next() { failures = 0; if (Current != null) Start(NextIndex(false), IsPlaying || ended); }

    /// <summary>Back to the start of the song, or to the previous one when pressed near the start.</summary>
    public void Previous()
    {
        if (Current == null) return;
        failures = 0;
        if (Position > 3 || (Index == 0 && Repeat == RepeatMode.Off)) Seek(0);
        else Start(Index > 0 ? Index - 1 : Queue.Count - 1, IsPlaying || ended);
    }

    public void Seek(double sec)
    {
        if (Current == null) return;
        sec = Math.Clamp(sec, 0, Math.Max(0, Duration - 0.05));
        if (ended) { ended = false; Start(Index, IsPlaying, sec); return; }
        Engine.Seek(sec); Position = sec;
        Seeked?.Invoke();
    }
    public void Skip(double by)
    {
        if (Current == null) return;
        if (by > 0 && Position + by >= Duration - 0.5) { if (NextIndex(true) >= 0 && Repeat != RepeatMode.One) Next(); else Seek(Duration - 0.5); }
        else Seek(Position + by);
    }

    partial void OnIsPlayingChanged(bool value) { if (Current != null) Current.IsSounding = value; }

    // ── sound ──

    static double Clamp(double v) => double.IsFinite(v) ? Math.Clamp(Math.Round(v, 1), Min, Max) : 100;

    /// <summary>Speed in percent; 100 is the recording as made. Any value from 10 to 400.</summary>
    public void SetSpeed(double v) { Speed = Clamp(v); if (Linked) Pitch = Speed; }
    public void SetPitch(double v) { Pitch = Clamp(v); if (Linked) Speed = Pitch; }
    public void ResetSound() { Speed = 100; Pitch = 100; }

    partial void OnSpeedChanged(double value) { Engine.SetSpeed(value); settings.Speed = value; }
    partial void OnPitchChanged(double value) { Engine.SetPitch(value); settings.Pitch = value; }
    partial void OnLinkedChanged(bool value) { settings.Linked = value; if (value) Pitch = Speed; }
    partial void OnKeepVoiceChanged(bool value) { settings.KeepVoice = value; Engine.SetKeepVoice(value); }
    partial void OnVolumeChanged(double value) { settings.Volume = value; Muted = false; Engine.SetVolume(value); }
    partial void OnMutedChanged(bool value) => Engine.SetVolume(value ? 0 : Volume);

    // ── engine polling ──

    void Poll()
    {
        var s = Engine.State();
        if (Current != null)
        {
            if (s.ErrorTrackId == curToken && s.Status == EngineStatus.Error) { Failed(); return; }
            if (s.TrackId != curToken && s.TrackId != 0 && s.TrackId == queuedToken && queuedItem != null)
            {
                int i = Queue.IndexOf(queuedItem); // the engine moved on by itself
                curToken = queuedToken; queuedToken = 0; queuedItem = null; failures = 0;
                SetCurrent(i < 0 ? Index : i);
                LineUp();
            }
            if (s.TrackId == curToken)
            {
                Position = s.Position;
                double d = Current.Duration > 0 ? Current.Duration : s.Duration;
                if (d > 0) Duration = Math.Max(d, s.Position);
                if (s.Position > 1) failures = 0;
                if (s.Status == EngineStatus.Ended && s.Busy == 0 && IsPlaying) Finished();
            }
            var now = DateTime.UtcNow;
            if ((now - lastNextCheck).TotalMilliseconds > 400 && s.Busy == 0 && !ended) { lastNextCheck = now; if (queuedToken != 0 && Engine.NextId() == 0) { queuedToken = 0; LineUp(); } }
            if ((now - lastSave).TotalSeconds > 15) { lastSave = now; Remember(); settings.Save(); }
        }
        Tick?.Invoke();
    }

    void Finished()
    {
        int n = NextIndex(true);
        if (n >= 0) { Start(n, true); return; }
        ended = true; IsPlaying = false; Engine.Pause(); Position = Duration;
    }

    void Failed()
    {
        var name = Current!.Title; var why = Engine.LastError(); bool play = IsPlaying;
        Problem?.Invoke($"Skipped “{name}”. {(System.IO.File.Exists(Current.Path) ? why : "The file is no longer there")}.");
        curToken = 0;
        int n = Repeat == RepeatMode.One ? -1 : NextIndex(true);
        if (n >= 0 && ++failures < Queue.Count && failures < 25) Start(n, play);
        else { IsPlaying = false; failures = 0; }
    }

    public void Remember()
    {
        settings.Queue = [.. Queue.Take(5000).Select(q => q.Track.Id)]; settings.QueueIndex = Index; settings.Position = ended ? 0 : Position;
    }
}
