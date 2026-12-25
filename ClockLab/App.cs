using Microsoft.Maui.ApplicationModel;

namespace ClockLab;

public sealed class App : Application
{
    public App() => UserAppTheme = AppTheme.Light;

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new MainPage())
        {
            Title = "ClockLab  ·  Часы и секундомер",
            Width = 1040,
            Height = 620,
            MinimumWidth = 710,
            MinimumHeight = 440
        };
}
