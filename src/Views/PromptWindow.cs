using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Shell;

namespace Tonearm.Views;

/// <summary>Small question box: a name to type, or something to confirm.</summary>
public class PromptWindow : Window
{
    readonly TextBox? box;

    PromptWindow(Window owner, string title, string? text, string? value, string ok)
    {
        Owner = owner; Title = title; Width = 420; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; UseLayoutRounding = true;
        SetResourceReference(BackgroundProperty, "Bg"); SetResourceReference(ForegroundProperty, "Text"); SetResourceReference(FontFamilyProperty, "Ui"); FontSize = 14;
        WindowChrome.SetWindowChrome(this, new WindowChrome { CaptionHeight = 44, GlassFrameThickness = new Thickness(0, 0, 0, 1), ResizeBorderThickness = default, UseAeroCaptionButtons = false });
        var p = new StackPanel { Margin = new Thickness(26, 22, 26, 22) };
        p.Children.Add(new TextBlock { Text = title, Style = (Style)FindResource("H2"), TextWrapping = TextWrapping.Wrap });
        if (text != null) p.Children.Add(new TextBlock { Text = text, Style = (Style)FindResource("Dim"), FontSize = 14, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) });
        if (value != null) { box = new TextBox { Text = value, Margin = new Thickness(0, 14, 0, 0), Tag = "Name", MaxLength = 80 }; AutomationProperties.SetName(box, "Name"); p.Children.Add(box); }
        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 22, 0, 0) };
        var yes = new Button { Content = ok, Style = (Style)FindResource("Primary"), IsDefault = true }; yes.Click += (_, _) => { if (box == null || box.Text.Trim().Length > 0) DialogResult = true; };
        row.Children.Add(new Button { Content = "Cancel", Style = (Style)FindResource("Secondary"), IsCancel = true, Margin = new Thickness(0, 0, 10, 0) }); row.Children.Add(yes); p.Children.Add(row);
        Content = p; Loaded += (_, _) => { if (box != null) { box.Focus(); box.SelectAll(); } else yes.Focus(); };
    }

    public static string? Ask(Window owner, string title, string value, string ok) { var w = new PromptWindow(owner, title, null, value, ok); return w.ShowDialog() == true ? w.box!.Text.Trim() : null; }
    public static bool Confirm(Window owner, string title, string text, string ok) => new PromptWindow(owner, title, text, null, ok).ShowDialog() == true;
}
