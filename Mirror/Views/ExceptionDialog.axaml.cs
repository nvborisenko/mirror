using System;
using System.Text;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;

namespace Mirror.Views;

public partial class ExceptionDialog : Window
{
    private readonly StringBuilder _fullText = new();
    private int _exceptionCount;

    public ExceptionDialog(Exception exception)
    {
        InitializeComponent();

        AddException(exception);
    }

    public void AddException(Exception exception)
    {
        if (_exceptionCount > 0)
        {
            _fullText.AppendLine().AppendLine().AppendLine(new string('-', 60)).AppendLine();
        }

        _fullText.Append(exception);
        _exceptionCount++;
        Title = _exceptionCount == 1 ? "Unhandled Exception" : $"Unhandled Exceptions ({_exceptionCount})";
        MessageText.Text = $"{exception.GetType().FullName}: {exception.Message}";
        StackTraceText.Text = _fullText.ToString();
        CopyButton.Content = "Copy to Clipboard";
    }

    private async void CopyButton_Click(object? sender, RoutedEventArgs e)
    {
        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
        if (clipboard is not null)
        {
            var exceptionCount = _exceptionCount;
            await clipboard.SetTextAsync(_fullText.ToString());
            if (exceptionCount == _exceptionCount)
            {
                CopyButton.Content = "Copied!";
            }
        }
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
