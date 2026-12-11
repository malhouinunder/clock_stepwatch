namespace ClockApp.Views.Components;

public partial class ClockView : ContentView
{
    private readonly ClockDrawable _drawable;
    public static readonly BindableProperty CurrentTimeProperty =
            BindableProperty.Create(
                nameof(CurrentTime),
                typeof(DateTime),
                typeof(ClockView),
                default(DateTime),
                propertyChanged: OnCurrentTimeChanged
            );

    public DateTime CurrentTime
    {
        get => (DateTime)GetValue(CurrentTimeProperty);
        set => SetValue(CurrentTimeProperty, value);
    }
    public ClockView()
	{
		InitializeComponent();

        _drawable = new ClockDrawable();

        ClockGraphics.Drawable = _drawable;
    }

    private static void OnCurrentTimeChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var control = (ClockView)bindable;

        control._drawable.CurrentTime = (DateTime)newValue;

        control.ClockGraphics.Invalidate();
    }
}