
using Microsoft.Maui.Graphics;

namespace ClockApp.Views.Components;

public class StopwatchDrawable : IDrawable
{
    public TimeSpan ElapsedTime { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Colors.Black;
        canvas.FillRectangle(dirtyRect);

        canvas.FillColor = Colors.Cyan;

        string time = ElapsedTime.ToString(@"hh\:mm\:ss");

        float digitWidth = 35;
        float digitHeight = 70;
        float thickness = 7;
        float spacing = 8;

        float totalWidth = time.Length * (digitWidth + spacing);

        float startX = dirtyRect.X +
            (dirtyRect.Width - totalWidth) / 2;

        float y = dirtyRect.Y +
            (dirtyRect.Height - digitHeight) / 2;

        for (int i = 0; i < time.Length; i++)
        {
            char symbol = time[i];

            float x = startX + i * (digitWidth + spacing);

            if (char.IsDigit(symbol))
            {
                int digit = int.Parse(symbol.ToString());

                DrawDigit(
                    canvas, x, y,
                    digitWidth, digitHeight,
                    thickness, digit
                );
            }
            else if (symbol == ':' || symbol == '.')
            {
                canvas.FillCircle(
                    x + digitWidth / 2,
                    y + digitHeight / 3,
                    thickness / 2
                );

                canvas.FillCircle(
                    x + digitWidth / 2,
                    y + 2 * digitHeight / 3,
                    thickness / 2
                );
            }
        }
    }

    private void DrawDigit(
        ICanvas canvas,
        float x,
        float y,
        float width,
        float height,
        float thickness,
        int digit)
    {
        bool[] segments = digit switch
        {
            0 => new[] { true, true, true, true, true, true, false },
            1 => new[] { false, true, true, false, false, false, false },
            2 => new[] { true, true, false, true, true, false, true },
            3 => new[] { true, true, true, true, false, false, true },
            4 => new[] { false, true, true, false, false, true, true },
            5 => new[] { true, false, true, true, false, true, true },
            6 => new[] { true, false, true, true, true, true, true },
            7 => new[] { true, true, true, false, false, false, false },
            8 => new[] { true, true, true, true, true, true, true },
            9 => new[] { true, true, true, true, false, true, true },
            _ => new bool[7]
        };

        float halfHeight = height / 2;

        RectF[] positions =
        {
            new(x + thickness, y, width - 2 * thickness, thickness),
            new(x + width - thickness, y + thickness, thickness, halfHeight - thickness),
            new(x + width - thickness, y + halfHeight, thickness, halfHeight - thickness),
            new(x + thickness, y + height - thickness, width - 2 * thickness, thickness),
            new(x, y + halfHeight, thickness, halfHeight - thickness),
            new(x, y + thickness, thickness, halfHeight - thickness),
            new(x + thickness, y + halfHeight - thickness / 2, width - 2 * thickness, thickness)
        };

        for (int i = 0; i < segments.Length; i++)
        {
            if (segments[i])
                canvas.FillRectangle(positions[i]);
        }
    }
}
