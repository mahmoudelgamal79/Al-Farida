using System.Drawing;

namespace AlFarida.UI.Themes
{
    /// <summary>
    /// Dark theme palette. Applied when ThemeManager.IsDark == true.
    /// </summary>
    internal class DarkTheme
    {
        public static Color Background => ColorTranslator.FromHtml("#0E1B14");
        public static Color Surface => ColorTranslator.FromHtml("#152D1F");
        public static Color SurfaceAlt => ColorTranslator.FromHtml("#1B3A2A");
        public static Color Border => ColorTranslator.FromHtml("#2F5D44");
        public static Color TextPrimary => Color.White;
        public static Color TextSecondary => ColorTranslator.FromHtml("#B7C8BC");
        public static Color TextMuted => ColorTranslator.FromHtml("#6E8877");
        public static Color Sidebar => ColorTranslator.FromHtml("#0B2418");
    }
}
