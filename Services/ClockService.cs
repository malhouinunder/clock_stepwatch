using System;
using System.Collections.Generic;
using System.Text;

namespace ClockApp.Services;

public class ClockService
{
    private readonly IDispatcherTimer _timer;

    public DateTime CurrentTime { get; private set; }

    public event Action<DateTime>? TimeChanged;

    public ClockService()
    {
        CurrentTime = DateTime.Now;

        _timer = Application.Current!.Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);

        _timer.Tick += (sender, args) =>
        {
            CurrentTime = DateTime.Now;

            TimeChanged?.Invoke(CurrentTime);
        };

        _timer.Start();
    }
}
