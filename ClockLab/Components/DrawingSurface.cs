using ClockLab.Drawing;
using Microsoft.Maui.Graphics;

namespace ClockLab.Components;

internal sealed class DrawingSurface : GraphicsView, IDrawable
{
    private readonly Action<IPen> paint;
    private readonly double width;
    private readonly double height;

    public DrawingSurface(Action<IPen> paint, double width = Faces.Width, double height = Faces.Height)
    {
        this.paint = paint;
        this.width = width;
        this.height = height;
        Drawable = this;
        InputTransparent = true;
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Width <= 0 || Height <= 0) return;
        canvas.SaveState();
        try
        {
            canvas.Antialias = true;
            canvas.StrokeLineCap = LineCap.Round;
            double scale = Math.Min(Width / width, Height / height);
            paint(new CanvasPen(canvas, (Width - width * scale) / 2,
                                 (Height - height * scale) / 2, scale));
        }
        finally
        {
            canvas.RestoreState();
        }
    }

    private sealed class CanvasPen(ICanvas canvas, double left, double top, double scale) : IPen
    {
        private static readonly Dictionary<string, Color> Colors = new();

        private static Color Ink(string hex)
        {
            if (!Colors.TryGetValue(hex, out var color))
                Colors[hex] = color = Color.FromArgb(hex);
            return color;
        }

        private float X(double x) => (float)(left + x * scale);
        private float Y(double y) => (float)(top + y * scale);
        private float Size(double size) => (float)(size * scale);

        public void Line(double x1, double y1, double x2, double y2, double width, string color)
        {
            canvas.StrokeColor = Ink(color);
            canvas.StrokeSize = Size(width);
            canvas.DrawLine(X(x1), Y(y1), X(x2), Y(y2));
        }

        public void Dot(double x, double y, double radius, string color)
        {
            canvas.FillColor = Ink(color);
            canvas.FillEllipse(X(x - radius), Y(y - radius), Size(2 * radius), Size(2 * radius));
        }

        public void Ring(double x, double y, double radius, double width, string color)
        {
            canvas.StrokeColor = Ink(color);
            canvas.StrokeSize = Size(width);
            canvas.DrawEllipse(X(x - radius), Y(y - radius), Size(2 * radius), Size(2 * radius));
        }
    }
}
