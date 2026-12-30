using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using KanTuNext.Desktop.ViewModels;

namespace KanTuNext.Desktop.Views;

public partial class UpdateWindow : Window
{
    private const double ProgressWidth = 448;
    private const double ProgressHeight = 176;
    private const double ProgressEditorHeight = 300;
    private const double PromptWidth = 624;
    private const double PromptHeight = 456;
    private const double PromptEditorHeight = 576;

    private static UpdateWindow? _current;
    private static bool _preparingInBackground;
    private static UpdateViewModel? _backgroundModel;
    private bool _lastRounded;

    public UpdateWindow()
    {
        InitializeComponent();
        PromptDownloadSource.EditingChanged += OnMirrorEditingChanged;
        ProgressDownloadSource.EditingChanged += OnMirrorEditingChanged;
        PropertyChanged += OnWindowPropertyChanged;
    }

    private UpdateWindow(UpdateViewModel model) : this()
    {
        DataContext = model;
        ApplyWindowSize(recenter: false);
        model.PropertyChanged += OnViewModelPropertyChanged;
        model.CloseRequested += Close;
        Closing += (_, e) => e.Cancel = !model.CanCancel;
        // Closing the window (Esc, close button) abandons whatever is in flight
        Closed += (_, _) =>
        {
            PropertyChanged -= OnWindowPropertyChanged;
            PromptDownloadSource.EditingChanged -= OnMirrorEditingChanged;
            ProgressDownloadSource.EditingChanged -= OnMirrorEditingChanged;
            model.PropertyChanged -= OnViewModelPropertyChanged;
            model.Cancel();
            if (ReferenceEquals(_current, this)) _current = null;
        };
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(UpdateViewModel.IsPrompt))
            ApplyWindowSize(recenter: true);
    }

    private void OnMirrorEditingChanged(object? sender, bool isEditing)
    {
        ApplyWindowSize(recenter: false);
    }

    private void OnWindowPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != ActualTransparencyLevelProperty && e.Property != WindowStateProperty)
            return;

        bool rounded = Classes.Contains("linuxRounded");
        if (rounded != _lastRounded)
            ApplyWindowSize(recenter: true);
    }

    private void ApplyWindowSize(bool recenter)
    {
        bool isPrompt = Model?.IsPrompt == true;
        bool isEditing = isPrompt ? PromptDownloadSource.IsEditing : ProgressDownloadSource.IsEditing;
        bool rounded = Classes.Contains("linuxRounded");
        _lastRounded = rounded;

        double inset = rounded ? 24 : 0;
        double targetWidth = (isPrompt ? PromptWidth : ProgressWidth) + inset;
        double targetHeight = (isPrompt
            ? (isEditing ? PromptEditorHeight : PromptHeight)
            : (isEditing ? ProgressEditorHeight : ProgressHeight)) + inset;

        if (recenter && IsVisible && Width > 0 && Height > 0)
        {
            var scale = RenderScaling > 0 ? RenderScaling : 1.0;
            var dx = (int)Math.Round((targetWidth - Width) * scale / 2.0);
            var dy = (int)Math.Round((targetHeight - Height) * scale / 2.0);
            Position = new PixelPoint(Position.X - dx, Position.Y - dy);
        }

        if (Math.Abs(Width - targetWidth) > 0.5) Width = targetWidth;
        if (Math.Abs(Height - targetHeight) > 0.5) Height = targetHeight;
    }

    private UpdateViewModel? Model => DataContext as UpdateViewModel;

    /// <summary>「检查更新…」: one window, showing the check right away; asking again brings it forward.</summary>
    public static void CheckInteractively(MainViewModel main, Window owner)
    {
        if (BringForward()) return;
        if (_backgroundModel is { } background)
        {
            Show(background, owner);
            return;
        }
        var model = main.CreateUpdate();
        Show(model, owner);
        _ = model.CheckAsync();
    }

    /// <summary>
    /// The check a few seconds after launch: silent unless a newer, non-skipped release exists. With automatic
    /// installs on it downloads and unpacks in the background and only surfaces 「重新启动」.
    /// </summary>
    public static async Task CheckAutomaticallyAsync(MainViewModel main, Window owner)
    {
        if (_current is not null || _preparingInBackground) return;
        var model = main.CreateUpdate();
        var release = await model.FindNewerQuietlyAsync();
        if (release is null || string.Equals(release.TagName, main.SkippedVersion, StringComparison.OrdinalIgnoreCase)) return;

        if (_current is not null) return;
        if (model is { InstallAutomatically: true, CanInstall: true })
        {
            _preparingInBackground = true;
            _backgroundModel = model;
            try
            {
                if (!await model.DownloadAndPrepareAsync(release)) return;
            }
            finally
            {
                _preparingInBackground = false;
                _backgroundModel = null;
            }
        }
        else model.ShowAvailable(release);
        // The user may have opened the window by hand meanwhile
        if (_current is null) Show(model, owner);
    }

    private static bool BringForward()
    {
        if (_current is not { } window) return false;
        if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
        window.Activate();
        return true;
    }

    private static void Show(UpdateViewModel model, Window owner)
    {
        _current = new UpdateWindow(model);
        // Not modal: the app stays usable while an update downloads
        if (owner.IsVisible) _current.Show(owner);
        else
        {
            _current.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            _current.Show();
        }
    }

    private void OnSkip(object? sender, RoutedEventArgs e) => Model?.Skip();
    private void OnLater(object? sender, RoutedEventArgs e) => Close();
    private void OnInstall(object? sender, RoutedEventArgs e) => _ = Model?.InstallAsync();
    private void OnReleasePage(object? sender, RoutedEventArgs e)
    {
        Model?.OpenReleasePage();
        Close();
    }
    private void OnCancel(object? sender, RoutedEventArgs e) => Close();
    private void OnRestart(object? sender, RoutedEventArgs e) => Model?.Restart();
}
