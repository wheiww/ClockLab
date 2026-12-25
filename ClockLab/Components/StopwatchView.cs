using ClockLab.Core;
using ClockLab.Drawing;
using Microsoft.Maui.Dispatching;

namespace ClockLab.Components;

public sealed class StopwatchView : ContentView
{
    private readonly StopwatchModel model = new();
    private readonly IDispatcherTimer timer;
    private readonly DrawingSurface face;
    private readonly DrawingSurface actionCaption;
    private readonly Button action;
    private readonly Grid actionGroup;
    private readonly Grid resetGroup;

    public StopwatchView()
    {
        BackgroundColor = Color.FromArgb(Palette.Paper);
        face = new DrawingSurface(p => Faces.Stopwatch(p, model.Elapsed, model.State));

        // У кнопок только фон и обработчик. Подписи поверх них рисует тот же IPen.
        action = new Button { BackgroundColor = Color.FromArgb(Palette.Green), CornerRadius = 28 };
        var reset = new Button
        {
            BackgroundColor = Color.FromArgb("#E3EBE2"), CornerRadius = 28
        };
        action.Clicked += (_, _) => { model.Toggle(); UpdateControls(); };
        reset.Clicked += (_, _) => { model.Reset(); UpdateControls(); };
        SemanticProperties.SetDescription(reset, "Сброс");

        actionCaption = new DrawingSurface(p =>
            Lettering.Draw(p, ActionTitle, 100, 27, 11, Palette.Paper, 3), 200, 54);
        var resetCaption = new DrawingSurface(p =>
            Lettering.Draw(p, "СБРОС", 70, 27, 11, Palette.Pine, 3), 140, 54);
        actionGroup = new Grid { Children = { action, actionCaption } };
        resetGroup = new Grid { Children = { reset, resetCaption } };

        var layout = new AbsoluteLayout { Children = { face, actionGroup, resetGroup } };
        layout.SizeChanged += (_, _) => ArrangePanel(layout.Width, layout.Height);
        Content = layout;

        timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(16);
        timer.Tick += (_, _) => face.Invalidate();
        Loaded += (_, _) => UpdateControls();
        Unloaded += (_, _) => timer.Stop();
    }

    private string ActionTitle => model.State switch
    {
        StopwatchState.Running => "ПАУЗА",
        StopwatchState.Paused => "ПРОДОЛЖИТЬ",
        _ => "СТАРТ"
    };

    private void UpdateControls()
    {
        if (model.State == StopwatchState.Running)
            timer.Start();
        else
            timer.Stop();

        SemanticProperties.SetDescription(action, ActionTitle);
        action.BackgroundColor = Color.FromArgb(
            model.State == StopwatchState.Running ? Palette.Rust : Palette.Green);
        actionCaption.Invalidate();
        face.Invalidate();
    }

    private void ArrangePanel(double width, double height)
    {
        if (width <= 0 || height <= 0) return;
        double scale = Math.Min(width / Faces.Width, height / Faces.Height);
        double x = (width - Faces.Width * scale) / 2;
        double y = (height - Faces.Height * scale) / 2;
        AbsoluteLayout.SetLayoutBounds(face, new Rect(0, 0, width, height));
        AbsoluteLayout.SetLayoutBounds(actionGroup,
            new Rect(x + 32 * scale, y + 405 * scale, 200 * scale, 54 * scale));
        AbsoluteLayout.SetLayoutBounds(resetGroup,
            new Rect(x + 248 * scale, y + 405 * scale, 140 * scale, 54 * scale));
    }
}
