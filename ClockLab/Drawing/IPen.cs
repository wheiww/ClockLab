namespace ClockLab.Drawing;

// Весь рисунок строится из трёх примитивов. Координаты заданы
// в условных единицах, масштаб при выводе выбирает компонент.
public interface IPen
{
    void Line(double x1, double y1, double x2, double y2, double width, string color);
    void Dot(double x, double y, double radius, string color);
    void Ring(double x, double y, double radius, double width, string color);
}

public static class Palette
{
    public const string Pine = "#103C35";
    public const string Paper = "#F8F6EF";
    public const string Mint = "#B9EDCB";
    public const string Orange = "#FF794F";
    public const string Rust = "#C5441F";
    public const string Green = "#146052";
    public const string Faint = "#BCD0C3";
}
