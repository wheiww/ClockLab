using ClockLab.Core;
using static ClockLab.Drawing.Palette;

namespace ClockLab.Drawing;

public static class Faces
{
    // Обе панели имеют общий размер 420 × 500.
    public const int Width = 420;
    public const int Height = 500;
    private const int X = Width / 2;

    // Нулевой угол указывает на 12 часов. Ось Y экрана направлена вниз.
    private static void Ray(IPen p, double y, double degrees, double from, double to,
                            double width, string color)
    {
        double radians = degrees * Math.PI / 180;
        double dx = Math.Sin(radians), dy = -Math.Cos(radians);
        p.Line(X + dx * from, y + dy * from, X + dx * to, y + dy * to, width, color);
    }

    public static void Clock(IPen p, ClockReading t)
    {
        Lettering.Draw(p, "МЕСТНОЕ ВРЕМЯ", X, 46, 11, Mint, 5);
        const int y = 225;
        p.Ring(X, y, 150, 1.2, "#427066");
        for (int i = 0; i < 60; i++)
        {
            bool hour = i % 5 == 0;
            Ray(p, y, i * 6, hour ? 119 : 130, 137, hour ? 4.6 : 1.7,
                hour ? Paper : "#85AC9F");
        }
        for (int i = 0; i < 4; i++)
            Ray(p, y, i * 90, 106, 107, 5, Mint);

        Ray(p, y, t.HourAngle, -5, 68, 10, Paper);
        Ray(p, y, t.MinuteAngle, -7, 103, 6, Mint);
        Ray(p, y, t.SecondAngle, -25, 117, 2.5, Orange);
        p.Dot(X, y, 8, Orange);
        p.Dot(X, y, 3, Pine);
        Segments.Draw(p, t.Digits, X, 432, 222, Paper, Mint);
    }

    public static void Stopwatch(IPen p, TimeSpan elapsed, StopwatchState state)
    {
        Lettering.Draw(p, "СЕКУНДОМЕР", X, 46, 11, Green, 5);
        const int y = 179;
        string ink = state == StopwatchState.Paused ? Rust : Green;
        p.Line(X, y - 79, X, y - 68, 5, ink);
        p.Line(X - 9, y - 81, X + 9, y - 81, 6, ink);
        Ray(p, y, 45, 70, 78, 7, ink);
        p.Ring(X, y, 67, 3.3, ink);
        for (int i = 0; i < 60; i++)
        {
            bool major = i % 5 == 0;
            Ray(p, y, i * 6, major ? 45 : 51, 54, major ? 2.4 : 1.4, major ? ink : Faint);
        }
        Ray(p, y, elapsed.TotalSeconds % 60 * 6, -8, 39, 3.2, Rust);
        p.Dot(X, y, 5, Rust);

        Segments.Draw(p, StopwatchModel.Format(elapsed), X, 317, 356, Pine, Rust);
    }
}
