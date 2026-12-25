using ClockLab.Core;
using ClockLab.Drawing;

int passed = 0;
void Check(bool ok, string description)
{
    if (!ok) throw new InvalidOperationException(description);
    Console.WriteLine($"OK  {description}");
    passed++;
}

var midnight = new DateTime(2026, 12, 31, 23, 59, 59);
Check(ClockReading.From(midnight).Digits == "23:59:59" &&
      ClockReading.From(midnight.AddSeconds(1)).Digits == "00:00:00", "Смена суток");
var morning = new ClockReading(3, 0, 0);
Check(morning.HourAngle == 90 && morning.MinuteAngle == 0 &&
      morning.SecondAngle == 0, "Положение стрелок в 03:00:00");
var afternoon = new ClockReading(15, 30, 30);
Check(afternoon.SecondAngle == 180 && afternoon.MinuteAngle == 183 &&
      Math.Abs(afternoon.HourAngle - 105.25) < 1e-8, "Смещение часовой и минутной стрелок");
Check(new ClockReading(12, 0, 0).HourAngle == 0, "Полдень");
Check(new ClockReading(0, 8, 1).Digits == "00:08:01", "Ведущие нули");

var time = new ManualTime();
var watch = new StopwatchModel(time);
Check(watch.State == StopwatchState.Ready && watch.Elapsed == TimeSpan.Zero, "Начальное состояние");
watch.Toggle();
time.Advance(1239);
Check(watch.State == StopwatchState.Running && StopwatchModel.Format(watch.Elapsed) == "00:00:01.23",
      "Старт и вывод сотых без округления вверх");
watch.Toggle();
time.Advance(5000);
Check(watch.State == StopwatchState.Paused && watch.Elapsed.TotalMilliseconds == 1239,
      "Время на паузе не увеличивается");
watch.Toggle();
time.Advance(58761);
Check(StopwatchModel.Format(watch.Elapsed) == "00:01:00.00", "Продолжение и переход через минуту");
time.Advance(3540000);
Check(StopwatchModel.Format(watch.Elapsed) == "01:00:00.00", "Переход через час без перерисовок");
watch.Reset();
time.Advance(900);
Check(watch.State == StopwatchState.Ready && watch.Elapsed == TimeSpan.Zero, "Сброс во время отсчёта");
watch.Toggle();
time.Advance(420);
watch.Toggle();
watch.Reset();
Check(watch.State == StopwatchState.Ready && watch.Elapsed == TimeSpan.Zero, "Сброс на паузе");
Check(StopwatchModel.Format(TimeSpan.FromHours(123)) == "123:00:00.00", "Суммарные часы без обнуления");

var counts = new[] { 6, 2, 5, 5, 4, 5, 6, 3, 7, 6 };
for (int digit = 0; digit < 10; digit++)
{
    var pen = new TestPen();
    Segments.Draw(pen, digit.ToString(), 100, 100, 36, Palette.Pine, Palette.Green);
    Check(pen.Lines == counts[digit], $"Число сегментов цифры {digit}");
}

var clockPen = new TestPen();
for (int i = 0; i < 86400; i += 29)
    Faces.Clock(clockPen, ClockReading.From(midnight.AddSeconds(i)));
Check(clockPen.InBounds, "Стрелки и цифры в границах панели в течение суток");
var watchPen = new TestPen();
foreach (var state in Enum.GetValues<StopwatchState>())
    Faces.Stopwatch(watchPen, new TimeSpan(5, 13, 27, 16, 580), state);
foreach (var s in new[] { "СТАРТ", "СБРОС", "ПАУЗА", "ПРОДОЛЖИТЬ" })
    Lettering.Draw(watchPen, s, 100, 27, 11, Palette.Pine, 3);
Check(watchPen.InBounds, "Отрисовка секундомера во всех состояниях");
Console.WriteLine($"Проверок пройдено: {passed}");

sealed class ManualTime : TimeProvider
{
    private long milliseconds;
    public override long TimestampFrequency => 1000;
    public override long GetTimestamp() => milliseconds;
    public void Advance(long value) => milliseconds += value;
}

sealed class TestPen : IPen
{
    public int Lines { get; private set; }
    public bool InBounds { get; private set; } = true;
    private void Point(double x, double y, double radius) =>
        InBounds &= radius > 0 && x >= radius && y >= radius &&
                    x <= Faces.Width - radius && y <= Faces.Height - radius;

    public void Line(double x1, double y1, double x2, double y2, double width, string color)
    {
        Lines++;
        Point(x1, y1, width / 2);
        Point(x2, y2, width / 2);
    }
    public void Ring(double x, double y, double radius, double width, string color) =>
        Point(x, y, radius + width / 2);
    public void Dot(double x, double y, double radius, string color) => Point(x, y, radius);
}
