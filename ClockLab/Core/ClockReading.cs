using System.Globalization;

namespace ClockLab.Core;

// Стрелки и цифровая строка строятся по одному и тому же снимку времени.
public readonly record struct ClockReading(int Hour, int Minute, int Second)
{
    public static ClockReading From(DateTime local) =>
        new(local.Hour, local.Minute, local.Second);

    public double SecondAngle => Second * 6;
    public double MinuteAngle => (Minute + Second / 60.0) * 6;
    public double HourAngle => (Hour % 12 + Minute / 60.0 + Second / 3600.0) * 30;

    public string Digits => string.Create(CultureInfo.InvariantCulture,
        $"{Hour:00}:{Minute:00}:{Second:00}");
}
