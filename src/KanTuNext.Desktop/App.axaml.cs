using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using KanTuNext.Desktop.Services;
using KanTuNext.Desktop.ViewModels;
using KanTuNext.Desktop.Views;

namespace KanTuNext.Desktop;

public class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        WindowChrome.Install();

        if (WindowChrome.UsesLinuxDrawnDecorations && WindowChrome.LinuxButtonSide is { } side)
        {
            WindowChrome.AttachLinuxWindowChrome();
            Styles.Add((Styles)this.FindResource("LinuxWindowChromeStyles")!);
            var key = side == CaptionButtonSide.Left ? "LinuxCaptionOnLeft" : "LinuxCaptionOnRight";
            Styles.Add(new Style(selector => selector.Is<Window>())
            {
                Setters = { new Setter(Window.WindowDecorationsThemeProperty, this.FindResource(key)) }
            });
        }
    }

    /// <summary>The single-instance guard taken in Program.Main (null if another copy didn't answer).</summary>
    internal static SingleInstance? Instance { get; set; }

    private MainWindow? Main => (ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow as MainWindow;

    // macOS app menu
    private void OnSettingsMenu(object? sender, EventArgs e) => Main?.ShowSettings();
    private void OnCheckUpdatesMenu(object? sender, EventArgs e) => Main?.CheckForUpdates();
    private void OnHideMenu(object? sender, EventArgs e) => MacApplication.Hide();
    private void OnHideOthersMenu(object? sender, EventArgs e) => MacApplication.HideOthers();
    private void OnShowAllMenu(object? sender, EventArgs e) => MacApplication.ShowAll();
    // Through the windows' Closing, so the main window still saves its size
    private void OnQuitMenu(object? sender, EventArgs e) => (ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.TryShutdown();

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var vm = new MainViewModel();
            SettingsViewModel.Apply(vm.Theme);
            var window = new MainWindow { DataContext = vm };
            window.RestorePlacement(vm.Placement);
            desktop.MainWindow = window;
            Instance?.Listen(window.BringToFront);
            // The update check waits until the window is up and the first folder is loading
            window.Opened += async (_, _) =>
            {
                if (!vm.CheckUpdatesAutomatically) return;
                await Task.Delay(TimeSpan.FromSeconds(5));
                await UpdateWindow.CheckAutomaticallyAsync(vm, window);
            };
        }
        base.OnFrameworkInitializationCompleted();
    }
}
