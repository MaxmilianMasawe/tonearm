using System.Collections.Concurrent;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Tonearm.Core;

/// <summary>Cover art: stored once per distinct image, decoded at the size it is shown.</summary>
public static class Covers
{
    static string Dir => Path.Combine(Settings.Dir, "covers");
    static readonly ConcurrentDictionary<(string, int), WeakReference<BitmapSource>> cache = new();
    static readonly ConcurrentDictionary<string, string?> folderArt = new(StringComparer.OrdinalIgnoreCase);
    static readonly Lock writing = new();
    static readonly SemaphoreSlim slots = new(4);

    public static string? Store(byte[]? bytes)
    {
        if (bytes == null || bytes.Length < 100) return null;
        var key = Convert.ToHexString(SHA1.HashData(bytes))[..20];
        var f = Path.Combine(Dir, key);
        if (File.Exists(f)) return key;
        if (Decode(bytes, 32) == null) return null; // not a picture Windows can show
        lock (writing) // songs of one album are read in parallel and share a cover
        {
            if (File.Exists(f)) return key;
            Directory.CreateDirectory(Dir);
            var tmp = f + ".tmp"; File.WriteAllBytes(tmp, bytes); File.Move(tmp, f, true);
        }
        return key;
    }

    /// <summary>cover.jpg / folder.jpg next to the song.</summary>
    public static string? FromFolder(string dir) => folderArt.GetOrAdd(dir, d =>
    {
        try
        {
            foreach (var n in new[] { "cover", "folder", "front", "album", "albumart" })
                foreach (var e in new[] { ".jpg", ".jpeg", ".png", ".webp" })
                    if (new FileInfo(Path.Combine(d, n + e)) is { Exists: true, Length: < 30_000_000 } f) return Store(File.ReadAllBytes(f.FullName));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        return null;
    });
    public static void ForgetFolders() => folderArt.Clear();

    static BitmapSource? Decode(byte[] b, int size)
    {
        try
        {
            using var s = new MemoryStream(b);
            var i = new BitmapImage();
            i.BeginInit(); i.CacheOption = BitmapCacheOption.OnLoad; i.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
            i.DecodePixelWidth = size; i.StreamSource = s; i.EndInit(); i.Freeze();
            return i;
        }
        catch (Exception e) when (e is NotSupportedException or FileFormatException or ArgumentException or IOException or OverflowException or System.Runtime.InteropServices.COMException) { return null; }
    }

    public static BitmapSource? Cached(string key, int size) => cache.TryGetValue((key, size), out var w) && w.TryGetTarget(out var i) ? i : null;

    public static async Task<BitmapSource?> Get(string? key, int size)
    {
        if (key == null) return null;
        if (Cached(key, size) is { } hit) return hit;
        await slots.WaitAsync();
        try
        {
            var img = await Task.Run(() => { try { return Decode(File.ReadAllBytes(Path.Combine(Dir, key)), size); } catch (IOException) { return null; } });
            if (img != null) cache[(key, size)] = new(img);
            return img;
        }
        finally { slots.Release(); }
    }

    public static string? PathOf(string? key) => key != null && File.Exists(Path.Combine(Dir, key)) ? Path.Combine(Dir, key) : null;

    /// <summary>The colour a cover is remembered by: hue (degrees) and how colourful it is.</summary>
    public static (double hue, double chroma) Dominant(BitmapSource img)
    {
        var c = new FormatConvertedBitmap(new TransformedBitmap(img, new ScaleTransform(40.0 / img.PixelWidth, 40.0 / img.PixelHeight)), PixelFormats.Bgra32, null, 0);
        int w = c.PixelWidth, h = c.PixelHeight; var px = new byte[w * h * 4]; c.CopyPixels(px, w * 4, 0);
        var bins = new double[36]; var chroma = new double[36]; double all = 0;
        for (int i = 0; i < px.Length; i += 4)
        {
            var (L, C, H) = Oklch.From(px[i + 2], px[i + 1], px[i]);
            double weight = C * C * (L is > 0.25 and < 0.95 ? 1 : 0.25); all += C;
            int b = (int)(H / 10) % 36; bins[b] += weight; chroma[b] += C * weight;
        }
        int best = Enumerable.Range(0, 36).MaxBy(i => bins[i] + 0.6 * (bins[(i + 1) % 36] + bins[(i + 35) % 36]));
        double sw = 0, off = 0, ch = 0;
        for (int d = -1; d <= 1; d++) { int k = (best + d + 36) % 36; sw += bins[k]; off += bins[k] * d * 10; ch += chroma[k]; }
        if (sw <= 0 || all / (w * h) < 0.012) return (0, 0);
        return ((best * 10 + 5 + off / sw + 360) % 360, ch / sw);
    }
}

public static class Oklch
{
    public static (double L, double C, double H) From(byte r8, byte g8, byte b8)
    {
        static double Lin(byte v) { double c = v / 255.0; return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4); }
        double r = Lin(r8), g = Lin(g8), b = Lin(b8);
        double l = Math.Cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b), m = Math.Cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b), s = Math.Cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b);
        double A = 1.9779984951 * l - 2.4285922050 * m + 0.4505937099 * s, B = 0.0259040371 * l + 0.7827717662 * m - 0.8086757660 * s;
        double h = Math.Atan2(B, A) * 180 / Math.PI;
        return (0.2104542553 * l + 0.7936177850 * m - 0.0040720468 * s, Math.Sqrt(A * A + B * B), h < 0 ? h + 360 : h);
    }

    /// <summary>Converts to sRGB, lowering chroma until the colour exists on screen.</summary>
    public static Color To(double L, double C, double H, double alpha = 1)
    {
        for (; ; C *= 0.94)
        {
            double a = C * Math.Cos(H * Math.PI / 180), b = C * Math.Sin(H * Math.PI / 180);
            double l = Math.Pow(L + 0.3963377774 * a + 0.2158037573 * b, 3), m = Math.Pow(L - 0.1055613458 * a - 0.0638541728 * b, 3), s = Math.Pow(L - 0.0894841775 * a - 1.2914855480 * b, 3);
            double r = 4.0767416621 * l - 3.3077115913 * m + 0.2309699292 * s, g = -1.2684380046 * l + 2.6097574011 * m - 0.3413193965 * s, bl = -0.0041960863 * l - 0.7034186147 * m + 1.7076147010 * s;
            if (C < 0.002 || (r is >= -0.001 and <= 1.001 && g is >= -0.001 and <= 1.001 && bl is >= -0.001 and <= 1.001))
                return Color.FromArgb((byte)(alpha * 255), Enc(r), Enc(g), Enc(bl));
        }
        static byte Enc(double c) { c = Math.Clamp(c, 0, 1); return (byte)Math.Round(255 * (c <= 0.0031308 ? 12.92 * c : 1.055 * Math.Pow(c, 1 / 2.4) - 0.055)); }
    }
}
