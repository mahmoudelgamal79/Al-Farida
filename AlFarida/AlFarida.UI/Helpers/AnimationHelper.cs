using System;
using System.Drawing;
using System.Windows.Forms;

namespace AlFarida.UI.Helpers
{
    /// <summary>
    /// Small animation helpers: fade-in/out for panels and simple slide.
    /// </summary>
    internal class AnimationHelper
    {
        /// <summary>
        /// Fade a control from transparent (alpha 0) to fully opaque.
        /// </summary>
        public static void FadeIn(Control ctrl, int step = 15, int intervalMs = 15)
        {
            var orig = ctrl.BackColor;
            ctrl.Visible = true;
            var t = new Timer { Interval = intervalMs };
            int alpha = 0;
            t.Tick += (s, e) =>
            {
                if (alpha >= 255)
                {
                    t.Dispose();
                    ctrl.BackColor = orig;
                    return;
                }
                alpha += step;
                ctrl.BackColor = Color.FromArgb(Math.Min(255, alpha), orig);
            };
            t.Start();
        }
    }
}
