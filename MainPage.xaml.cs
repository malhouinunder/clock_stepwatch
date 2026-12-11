using ClockApp.Services;
using ClockApp.ViewModels;

namespace ClockApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        var clockService = new ClockService();
        var stopwatchService = new StopwatchService();


        BindingContext = new MainViewModel(clockService, stopwatchService);
    }
}