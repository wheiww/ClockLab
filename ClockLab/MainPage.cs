using ClockLab.Components;

namespace ClockLab;

public sealed class MainPage : ContentPage
{
    public MainPage()
    {
        var panels = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Star }
            },
            ColumnSpacing = 0
        };
        panels.Add(new ClockView(), 0, 0);
        panels.Add(new StopwatchView(), 1, 0);
        Content = panels;
    }
}
