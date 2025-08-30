using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace CodeOnlyWPF.Views;

public class MainWindow : Window
{
    public MainWindow()
    {
        Title = "Code-Only WPF Application";
        Width = 800;
        Height = 600;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
    }

    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        var titleBinding = new Binding("Title") { Mode = BindingMode.OneWay };
        SetBinding(Window.TitleProperty, titleBinding);

        var tb = new TextBlock { FontSize = 32, HorizontalAlignment = HorizontalAlignment.Center };

        var messageBinding = new Binding("Message") { Mode = BindingMode.OneWay };
        tb.SetBinding(TextBlock.TextProperty, messageBinding);

        var btn = new Button
        {
            Content = "Click Me",
            HorizontalAlignment = HorizontalAlignment.Center,
            FontSize = 20,
            Margin = new Thickness(0, 20, 0, 0),
        };

        var commandBinding = new Binding("ClickCommand") { Mode = BindingMode.OneWay };
        btn.SetBinding(Button.CommandProperty, commandBinding);

        var panel = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        panel.Children.Add(tb);
        panel.Children.Add(btn);
        Content = panel;
    }
}
