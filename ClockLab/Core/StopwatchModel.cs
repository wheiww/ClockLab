using System.Globalization;

namespace ClockLab.Core;

public enum StopwatchState { Ready, Running, Paused }

public sealed class StopwatchModel
{
    private readonly TimeProvider time;
    private long started;
    private TimeSpan accumulated;

    public StopwatchModel(TimeProvider? timeProvider = null) =>
        time = timeProvider ?? TimeProvider.System;

    public StopwatchState State { get; private set; }

    // GetElapsedTime использует монотонный счётчик. Перевод системных часов
    // не меняет длительность уже начатого измерения.
    public TimeSpan Elapsed => State == StopwatchState.Running
        ? accumulated + time.GetElapsedTime(started)
        : accumulated;

    public void Toggle()
    {
        if (State == StopwatchState.Running)
        {
            accumulated = Elapsed;
            State = StopwatchState.Paused;
        }
        else
        {
            started = time.GetTimestamp();
            State = StopwatchState.Running;
        }
    }

    public void Reset()
    {
        accumulated = TimeSpan.Zero;
        State = StopwatchState.Ready;
    }

    public static string Format(TimeSpan value) =>
        string.Create(CultureInfo.InvariantCulture,
            $"{(long)value.TotalHours:00}:{value.Minutes:00}:{value.Seconds:00}.{value.Milliseconds / 10:00}");
}
