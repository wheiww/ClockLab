namespace ClockLab.Drawing;

// Короткие подписи тоже рисуются отрезками. Каждая пара цифр — точка (x,y)
// на сетке 6 × 8. Пробел в описании буквы начинает новую ломаную.
public static class Lettering
{
    private static readonly Dictionary<char, string> Glyphs = new()
    {
        ['А'] = "083068 1555",
        ['Б'] = "6000085847645303",
        ['В'] = "08005061635404 5465675808",
        ['Д'] = "08076768 17205057",
        ['Е'] = "60000868 0454",
        ['Ж'] = "003460 083468 3038",
        ['З'] = "01105061635434 546567581807",
        ['И'] = "00086068",
        ['К'] = "0008 600468",
        ['Л'] = "0817206068",
        ['М'] = "0800346068",
        ['Н'] = "0008 6068 0464",
        ['О'] = "105061675818070110",
        ['П'] = "08006068",
        ['Р'] = "08005061635404",
        ['С'] = "6150100107185867",
        ['Т'] = "0060 3038",
        ['У'] = "0035 602818",
        ['Ь'] = "00085867655404",
        ['Я'] = "68601001031464 3408"
    };

    public static void Draw(IPen pen, string caption, double centerX, double centerY,
                            double height, string color, double spacing = 4)
    {
        double s = height / 8;
        double advance = (6 + spacing) * s;
        double x = centerX - (caption.Length * advance - spacing * s) / 2;
        double y = centerY - height / 2;
        foreach (char letter in caption)
        {
            if (letter != ' ')
            {
                foreach (string stroke in Glyphs[letter].Split(' '))
                {
                    for (int i = 2; i < stroke.Length; i += 2)
                    {
                        pen.Line(x + (stroke[i - 2] - '0') * s, y + (stroke[i - 1] - '0') * s,
                                 x + (stroke[i] - '0') * s, y + (stroke[i + 1] - '0') * s,
                                 1.17 * s, color);
                    }
                }
            }
            x += advance;
        }
    }
}
