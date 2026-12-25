using ClockLab.Core;
using ClockLab.Drawing;
using Microsoft.Maui.Dispatching;

namespace ClockLab.Components;

// Самостоятельный компонент местного времени. Его можно поместить
// в любую страницу без передачи таймера или данных секундомера.
public sealed class ClockView : ContentView
{
    private readonly DrawingSurface surface;
    private readonly IDispatcherTimer timer;
    private ClockReading current = ClockReading.From(DateTime.Now);

    public ClockView()
    {
        BackgroundColor = Color.FromArgb(Palette.Pine);
        Content = surface = new DrawingSurface(p => Faces.Clock(p, current));
        timer = Dispatcher.CreateTimer();
        timer.Tick += (_, _) => RefreshTime();
        Loaded += (_, _) => { RefreshTime(); timer.Start(); };
        Unloaded += (_, _) => timer.Stop();
    }

    private void RefreshTime()
    {
        var now = DateTime.Now;
        current = ClockReading.From(now);
        // Привязка следующего кадра к границе секунды устраняет накопление ошибки.
        timer.Interval = TimeSpan.FromMilliseconds(1000 - now.Millisecond);
        surface.Invalidate();
    }
}
