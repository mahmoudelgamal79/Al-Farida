using System;
using System.Drawing;
using System.Windows.Forms;

namespace AlFarida.UI.Helpers
{
    /// <summary>
    /// Miscellaneous UI helpers used across the UI project.
    /// </summary>
    internal static class UIHelper
    {
        /// <summary>
        /// Returns a Font scaled by the given factor, with the same family/style as the source.
        /// </summary>
        public static Font ScaledFont(Font source, float factor) =>
            new Font(source.FontFamily, Math.Max(6f, source.Size * factor), source.Style);

        /// <summary>
        /// Returns a new Color with the given alpha applied to <paramref name="base"/>.
        /// </summary>
        public static Color WithAlpha(Color @base, int alpha) =>
            Color.FromArgb(Math.Clamp(alpha, 0, 255), @base.R, @base.G, @base.B);

        /// <summary>
        /// Centers one form within another parent form.
        /// </summary>
        public static void CenterToParent(Form child, Form parent)
        {
            if (parent == null) { child.StartPosition = FormStartPosition.CenterScreen; return; }
            child.StartPosition = FormStartPosition.Manual;
            child.Location = new Point(
                parent.Left + (parent.Width - child.Width) / 2,
                parent.Top + (parent.Height - child.Height) / 2);
        }

        /// <summary>
        /// Apply RTL to a control tree rooted at <paramref name="root"/>.
        /// </summary>
        public static void ApplyRtl(Control root)
        {
            root.RightToLeft = RightToLeft.Yes;
            foreach (Control c in root.Controls) ApplyRtl(c);
        }
    }
}
