using Avalonia.Controls;
using Avalonia.Interactivity;
using KanTuNext.Desktop.Services;
using KanTuNext.Desktop.ViewModels;

namespace KanTuNext.Desktop.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        if (WindowChrome.UsesLinuxDrawnDecorations)
        {
            ExtendClientAreaToDecorationsHint = true;
            ExtendClientAreaTitleBarHeightHint = 40;
            WindowDecorations = WindowDecorations.Full;
            LinuxTitleBar.IsVisible = true;
        }
    }

    private void OnCheckUpdates(object? sender, RoutedEventArgs e) => (Owner as MainWindow)?.CheckForUpdates();

    private void OnClearCache(object? sender, RoutedEventArgs e) => _ = (DataContext as SettingsViewModel)?.ClearCacheAsync();
}
