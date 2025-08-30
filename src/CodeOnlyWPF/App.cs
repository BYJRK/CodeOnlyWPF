using System.Windows;
using CodeOnlyWPF.ViewModels;
using CodeOnlyWPF.Views;

namespace CodeOnlyWPF;

public class App : Application
{
    public App()
    {
        Resources.MergedDictionaries.Add(
            new ResourceDictionary
            {
                Source = new Uri(
                    "pack://application:,,,/PresentationFramework.Fluent;component/Themes/Fluent.xaml"
                ),
            }
        );
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var window = new MainWindow { DataContext = new MainViewModel() };
        this.MainWindow = window;
        this.ShutdownMode = ShutdownMode.OnMainWindowClose;
        window.Show();
    }

    [STAThread]
    public static void Main()
    {
        var app = new App();
        app.Run();
    }
}
