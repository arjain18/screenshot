using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;
using ClipShot.Core.Models;
using ClipShot.Core.Services;

namespace ClipShot.Windows;

public partial class HelpWindow : Window
{
    public HelpWindow(AppSettings settings)
    {
        InitializeComponent();
        var h = settings.Hotkeys;
        HotkeyText.Text =
            $"{h.CaptureScreen} — Capture screen\n" +
            $"{h.CaptureRegion} — Capture region\n" +
            $"{h.SaveClipboardNotes} — Save clipboard to notes\n" +
            $"{h.ShowHelp} — Help\n" +
            $"{h.CloseApp} — Exit";

        var svc = new SettingsService();
        SettingsPathText.Text = svc.SettingsPath +
            "\nPlace portable.marker next to ClipShot.exe to store settings beside the app.";
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        e.Handled = true;
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
