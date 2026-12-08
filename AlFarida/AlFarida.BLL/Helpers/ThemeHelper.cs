using System.Drawing;

namespace AlFarida.BLL.Helpers;

public static class ThemeHelper
{
    public static Color Darken(Color c, float factor = 0.85f) =>
        Color.FromArgb(c.A,
            (int)(c.R * factor),
            (int)(c.G * factor),
            (int)(c.B * factor));

    public static Color Lighten(Color c, float factor = 1.15f) =>
        Color.FromArgb(c.A,
            Math.Min(255, (int)(c.R * factor)),
            Math.Min(255, (int)(c.G * factor)),
            Math.Min(255, (int)(c.B * factor)));
}