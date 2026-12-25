namespace ClockLab.Drawing;

public static class Segments
{
    // Номера сегментов по часовой стрелке, начиная с верхнего.
    // 6 — средняя перекладина. Разрывы между линиями оставлены намеренно.
    private static readonly (double X1, double Y1, double X2, double Y2)[] Lines =
    [
        (4, 0, 20, 0), (24, 4, 24, 18), (24, 26, 24, 40),
        (20, 44, 4, 44), (0, 40, 0, 26), (0, 18, 0, 4), (4, 22, 20, 22)
    ];

    private static readonly string[] Digits =
    [
        "012345", "12", "01643", "01623", "5612",
        "05623", "056423", "012", "0123456", "012356"
    ];

    public static void Draw(IPen pen, string value, double centerX, double centerY,
                            double maxWidth, string color, string accent)
    {
        int point = value.IndexOf('.');
        double Size(int i) => point >= 0 && i > point ? 0.65 : 1;
        double Advance(int i) => char.IsAsciiDigit(value[i]) ? 36 * Size(i) : 14;

        double length = 0;
        for (int i = 0; i < value.Length; i++)
            length += Advance(i);

        double scale = maxWidth / length;
        double x = centerX - maxWidth / 2;
        double bottom = centerY + 22 * scale;

        for (int i = 0; i < value.Length; i++)
        {
            char ch = value[i];
            double s = scale * Size(i);
            double y = bottom - 44 * s;
            string ink = i >= (point >= 0 ? point : value.Length - 2) ? accent : color;

            if (ch == ':')
            {
                pen.Dot(x + 7 * s, y + 13 * s, 2.8 * s, ink);
                pen.Dot(x + 7 * s, y + 31 * s, 2.8 * s, ink);
            }
            else if (ch == '.')
                pen.Dot(x + 7 * s, bottom - s, 3 * s, ink);
            else
            {
                foreach (char index in Digits[ch - '0'])
                {
                    var line = Lines[index - '0'];
                    pen.Line(x + (6 + line.X1) * s, y + line.Y1 * s,
                             x + (6 + line.X2) * s, y + line.Y2 * s, 4.5 * s, ink);
                }
            }
            x += Advance(i) * scale;
        }
    }
}
