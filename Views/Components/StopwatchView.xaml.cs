
namespace ClockApp.Views.Components;

public partial class StopwatchView : ContentView
{
    public static readonly BindableProperty ElapsedTimeProperty =
        BindableProperty.Create(
            nameof(ElapsedTime),
            typeof(TimeSpan),
            typeof(StopwatchView),
            TimeSpan.Zero,
            propertyChanged: OnElapsedTimeChanged
        );

    public TimeSpan ElapsedTime
    {
        get => (TimeSpan)GetValue(ElapsedTimeProperty);
        set => SetValue(ElapsedTimeProperty, value);
    }

    private readonly StopwatchDrawable _drawable;

    public StopwatchView()
    {
        InitializeComponent();

        _drawable = new StopwatchDrawable();
        StopwatchGraphics.Drawable = _drawable;
    }

    private static void OnElapsedTimeChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        var control = (StopwatchView)bindable;

        control._drawable.ElapsedTime = (TimeSpan)newValue;
        control.StopwatchGraphics.Invalidate();
    }
}
