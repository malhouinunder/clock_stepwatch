
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ClockApp.Services;
using System.Windows.Input;

namespace ClockApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ClockService _clockService;
    private readonly StopwatchService _stopwatchService;

    private readonly IDispatcherTimer _stopwatchTimer;

    private DateTime _currentTime;
    private TimeSpan _stopwatchTime;

    public ICommand StartStopwatchCommand { get; }
    public ICommand PauseStopwatchCommand { get; }
    public ICommand ResetStopwatchCommand { get; }

    public DateTime CurrentTime
    {
        get => _currentTime;
        private set
        {
            if (_currentTime != value)
            {
                _currentTime = value;
                OnPropertyChanged();
            }
        }
    }

    public TimeSpan StopwatchTime
    {
        get => _stopwatchTime;
        private set
        {
            if (_stopwatchTime != value)
            {
                _stopwatchTime = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsStopwatchRunning => _stopwatchService.IsRunning;

    public MainViewModel(
        ClockService clockService,
        StopwatchService stopwatchService)
    {
        _clockService = clockService;
        _stopwatchService = stopwatchService;

        CurrentTime = _clockService.CurrentTime;

        _clockService.TimeChanged += OnTimeChanged;

        StartStopwatchCommand = new Command(StartStopwatch);
        PauseStopwatchCommand = new Command(PauseStopwatch);
        ResetStopwatchCommand = new Command(ResetStopwatch);

        _stopwatchTimer = Application.Current!.Dispatcher.CreateTimer();
        _stopwatchTimer.Interval = TimeSpan.FromSeconds(1);

        _stopwatchTimer.Tick += (sender, args) =>
        {
            StopwatchTime = _stopwatchService.Elapsed;
        };
    }

    private void OnTimeChanged(DateTime time)
    {
        CurrentTime = time;
    }

    public void StartStopwatch()
    {
        _stopwatchService.Start();
        _stopwatchTimer.Start();
        OnPropertyChanged(nameof(IsStopwatchRunning));
    }

    public void PauseStopwatch()
    {
        _stopwatchService.Pause();
        _stopwatchTimer.Stop();
        StopwatchTime = _stopwatchService.Elapsed;
        OnPropertyChanged(nameof(IsStopwatchRunning));
    }

    public void ResetStopwatch()
    {
        _stopwatchService.Reset();
        _stopwatchTimer.Stop();

        StopwatchTime = TimeSpan.Zero;
        OnPropertyChanged(nameof(IsStopwatchRunning));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName)
        );
    }
}
