using System.Drawing;

namespace AlFarida.UI.Themes
{
    /// <summary>
    /// Light theme palette. Applied when ThemeManager.IsDark == false (default).
    /// Values mirror the AppTheme static colors for consistency.
    /// </summary>
    internal class LightTheme
    {
        public static Color Background => ColorTranslator.FromHtml("#F5F6FA");
        public static Color Surface => Color.White;
        public static Color SurfaceAlt => ColorTranslator.FromHtml("#F1F3F4");
        public static Color Border => ColorTranslator.FromHtml("#E6E8EA");
        public static Color TextPrimary => ColorTranslator.FromHtml("#152D1F");
        public static Color TextSecondary => ColorTranslator.FromHtml("#5A7A65");
        public static Color TextMuted => ColorTranslator.FromHtml("#8FAD98");
        public static Color Sidebar => ColorTranslator.FromHtml("#123524");
    }
}
