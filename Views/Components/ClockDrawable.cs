using Microsoft.Maui.Graphics;

namespace ClockApp.Views.Components;

public class ClockDrawable : IDrawable
{
    public DateTime CurrentTime { get; set; }
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Colors.Black;
        canvas.FillRectangle(dirtyRect);

        canvas.FillColor = Colors.Cyan;

        float digitWidth = 35;
        float digitHeight = 70;
        float thickness = 7;
        float spacing = 8;

        string time = CurrentTime.ToString("HH:mm:ss");

        float totalWidth = time.Length * (digitWidth + spacing);
        float startX = dirtyRect.X + (dirtyRect.Width - totalWidth) / 2;
        float y = dirtyRect.Y + (dirtyRect.Height - digitHeight) / 2;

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
            else if (symbol == ':')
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

    public void DrawDigit(ICanvas canvas, float x, float y, float width, float height, float thickness, int digit)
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
            _ => new[] { false, false, false, false, false, false, false }
        };

        // Сегмент a — верхний горизонтальный
        if (segments[0])
            canvas.FillRectangle(
                x + thickness, y,
                width - 2 * thickness, thickness);

        // Сегмент b — верхний правый
        if (segments[1])
            canvas.FillRectangle(
                x + width - thickness, y + thickness,
                thickness, height / 2 - thickness);

        // Сегмент c — нижний правый
        if (segments[2])
            canvas.FillRectangle(
                x + width - thickness, y + height / 2,
                thickness, height / 2 - thickness);

        // Сегмент d — нижний горизонтальный
        if (segments[3])
            canvas.FillRectangle(
                x + thickness, y + height - thickness,
                width - 2 * thickness, thickness);

        // Сегмент e — нижний левый
        if (segments[4])
            canvas.FillRectangle(
                x, y + height / 2,
                thickness, height / 2 - thickness);

        // Сегмент f — верхний левый
        if (segments[5])
            canvas.FillRectangle(
                x, y + thickness,
                thickness, height / 2 - thickness);

        // Сегмент g — центральный горизонтальный
        if (segments[6])
            canvas.FillRectangle(
                x + thickness, y + height / 2 - thickness / 2,
                width - 2 * thickness, thickness);
    }
}

