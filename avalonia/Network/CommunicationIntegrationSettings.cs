using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace ShareFileWatch;

// 旧統合版と通信マップ版は、翻訳・外部ノード設定の画面と検証を共用する。
internal sealed partial class CommunicationIntegrationSettings(AppState state, Action saveSettings)
{
    private static TextBlock IntegrationText(string text) => new() { Text = text, TextWrapping = TextWrapping.Wrap };
    private static Button Button(string text, Action action)
    {
        var button = new Button { Content = text, Padding = new Thickness(9, 4) };
        button.Click += (_, _) => action();
        return button;
    }

    private static WrapPanel Bar(params Control[] controls)
    {
        var panel = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 5) };
        foreach (var control in controls) { control.Margin = new Thickness(0, 0, 6, 3); panel.Children.Add(control); }
        return panel;
    }

    private static Control OptionGroup(string title, params Control[] controls)
    {
        var group = new StackPanel { Spacing = 2, Children = { new TextBlock { Text = title, FontWeight = FontWeight.SemiBold } } };
        foreach (var control in controls) group.Children.Add(control);
        return new Border { BorderThickness = new Thickness(1), BorderBrush = Brushes.Gray,
            CornerRadius = new CornerRadius(4), Padding = new Thickness(9, 6), Child = group };
    }
}
