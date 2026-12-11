
using System.Diagnostics;

namespace ClockApp.Services;

public class StopwatchService
{
    private readonly Stopwatch _stopwatch = new();

    public TimeSpan Elapsed => _stopwatch.Elapsed;

    public bool IsRunning => _stopwatch.IsRunning;

    public void Start()
    {
        _stopwatch.Start();
    }

    public void Pause()
    {
        _stopwatch.Stop();
    }

    public void Reset()
    {
        _stopwatch.Reset();
    }
}
