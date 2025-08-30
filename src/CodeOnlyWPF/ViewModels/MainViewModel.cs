using System.Windows.Input;

namespace CodeOnlyWPF.ViewModels;

public class MainViewModel : ViewModelBase
{
    private string _title = "Code-Only WPF Application";
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    private string _message = "Hello, WPF!";
    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public ICommand ClickCommand { get; }

    public MainViewModel()
    {
        ClickCommand = new RelayCommand(OnClick);
    }

    private void OnClick(object? parameter)
    {
        Message = "Button clicked!";
    }
}
