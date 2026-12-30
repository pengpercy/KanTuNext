using System;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

namespace KanTuNext.Desktop.Views;

/// <summary>Formats the headings, lists and inline emphasis commonly used in GitHub release notes.</summary>
public sealed class ReleaseNotesView : ContentControl
{
    public static readonly StyledProperty<string?> NotesProperty =
        AvaloniaProperty.Register<ReleaseNotesView, string?>(nameof(Notes));

    public string? Notes
    {
        get => GetValue(NotesProperty);
        set => SetValue(NotesProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == NotesProperty) RenderNotes();
    }

    private void RenderNotes()
    {
        var panel = new StackPanel { Spacing = 5 };
        foreach (var source in (Notes ?? string.Empty).Replace("\r", "").Split('\n'))
        {
            var line = source.Trim();
            if (line.Length == 0 || line == "---") continue;

            var heading = Regex.Match(line, @"^#{1,6}\s+(.+)$");
            var bullet = Regex.Match(line, @"^[-*+]\s+(.+)$");
            var text = new SelectableTextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 13, LineHeight = 19 };
            if (heading.Success)
            {
                line = heading.Groups[1].Value;
                text.FontWeight = FontWeight.SemiBold;
                text.FontSize = 15;
                text.Margin = new Thickness(0, panel.Children.Count == 0 ? 0 : 7, 0, 1);
            }
            else if (bullet.Success)
            {
                line = "• " + bullet.Groups[1].Value;
                text.Margin = new Thickness(8, 0, 0, 0);
            }

            foreach (var part in Regex.Split(line, @"(\*\*.+?\*\*|__.+?__|`[^`]+`)"))
            {
                if (part.Length == 0) continue;
                var bold = part.StartsWith("**", StringComparison.Ordinal) || part.StartsWith("__", StringComparison.Ordinal);
                var code = part.StartsWith("`", StringComparison.Ordinal) && part.EndsWith("`", StringComparison.Ordinal);
                var run = new Run(bold ? part[2..^2] : code ? part[1..^1] : part);
                if (bold) run.FontWeight = FontWeight.SemiBold;
                text.Inlines!.Add(run);
            }
            panel.Children.Add(text);
        }
        Content = panel;
    }
}
