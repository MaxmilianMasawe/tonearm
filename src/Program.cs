using System.Globalization;

namespace Tonearm;

static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        if (args is ["--watch", var id]) { if (int.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out int n)) Core.Guard.Watch(n); return 0; }
        Core.Guard.Enabled = true;
        var app = new App(); app.InitializeComponent(); return app.Run();
    }
}
