using System.IO;
using System.IO.Pipes;
using System.Windows;
using Tonearm.Core;

namespace Tonearm;

public partial class App : Application
{
    public static Settings Settings { get; private set; } = null!;
    public static Database Db { get; private set; } = null!;
    public static Library Library { get; private set; } = null!;
    public static Player Player { get; private set; } = null!;
    public static LyricsService Lyrics { get; private set; } = null!;

    Mutex? single;
    static string Channel => "Tonearm-" + Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(System.Text.Encoding.UTF8.GetBytes(Settings.Dir.ToLowerInvariant())))[..12];

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        AppDomain.CurrentDomain.UnhandledException += (_, x) => Log.Write("fatal", (Exception)x.ExceptionObject);
        TaskScheduler.UnobservedTaskException += (_, x) => { Log.Write("task", x.Exception); x.SetObserved(); };
        DispatcherUnhandledException += (_, x) => { Log.Write("ui", x.Exception); x.Handled = true; (MainWindow as MainWindow)?.Toast("Something went wrong. Details were saved to the log file."); };

        single = new Mutex(true, Channel, out bool first);
        if (!first) { Forward(e.Args); Shutdown(); return; }
        Guard.Start();

        Theme.Init(Resources);
        Controls.SmoothScroll.Enable();
        Settings = Settings.Load();
        try { Db = new Database(); }
        catch (Microsoft.Data.Sqlite.SqliteException x)
        {
            Log.Write("database", x);
            MessageBox.Show($"The music library could not be opened.\n\n{x.Message}\n\nIt is stored in:\n{Settings.Dir}", "Tonearm");
            Shutdown(); return;
        }
        Engine.LogCrashes(Log.FilePath);
        bool sound = Engine.Init();
        if (Settings.Device != null) Engine.SelectDevice(Settings.Device);
        Library = new Library(Db, Settings);
        Player = new Player(Settings, Library);
        Lyrics = new LyricsService(Db, Settings);

        var w = new MainWindow(); MainWindow = w; w.Show();
        if (!sound) w.Toast("No sound output was found. Connect speakers or headphones and press play.");
        _ = Listen();
        if (e.Args.Length > 0) w.Open(e.Args); else Player.Restore();
        if (Settings.Folders.Count > 0) w.Watch(Library.Scan());
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (Player != null) { Lyrics.Stop(); Player.Remember(); Settings.Save(); Engine.Shutdown(); Db.Dispose(); }
        Guard.Closing();
        base.OnExit(e);
    }

    // A second start hands its files to the window that is already open.
    static void Forward(string[] args)
    {
        try
        {
            using var p = new NamedPipeClientStream(".", Channel, PipeDirection.Out);
            p.Connect(2000);
            using var w = new StreamWriter(p);
            foreach (var a in args) w.WriteLine(Path.GetFullPath(a));
        }
        catch (Exception e) when (e is IOException or TimeoutException) { }
    }

    async Task Listen()
    {
        while (true)
        {
            try
            {
                using var p = new NamedPipeServerStream(Channel, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await p.WaitForConnectionAsync();
                using var r = new StreamReader(p);
                var files = (await r.ReadToEndAsync()).Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (MainWindow is MainWindow w) { w.BringForward(); if (files.Length > 0) w.Open(files); }
            }
            catch (IOException) { await Task.Delay(500); }
        }
    }
}
