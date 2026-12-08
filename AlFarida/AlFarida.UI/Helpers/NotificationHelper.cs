using System;
using System.Drawing;
using System.Windows.Forms;

namespace AlFarida.UI.Helpers
{
    /// <summary>
    /// Lightweight toast/inline notification helper.
    /// Shows a brief color-coded message docked to the bottom of any form.
    /// </summary>
    internal class NotificationHelper
    {
        /// <summary>
        /// Show a brief toast at the bottom of the given form.
        /// kind: "success" (green) | "warning" (orange) | "error" (red) | "info" (blue).
        /// </summary>
        public static void Show(Form parent, string message, string kind = "info", int durationMs = 2000)
        {
            Color back = kind.ToLowerInvariant() switch
            {
                "success" => ColorTranslator.FromHtml("#27AE60"),
                "warning" => ColorTranslator.FromHtml("#D4A017"),
                "error"   => ColorTranslator.FromHtml("#C0392B"),
                _         => ColorTranslator.FromHtml("#2980B9")
            };

            var toast = new Panel
            {
                Height = 44,
                Dock = DockStyle.Bottom,
                BackColor = back
            };
            var lbl = new Label
            {
                Text = message,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };
            toast.Controls.Add(lbl);
            parent.Controls.Add(toast);
            toast.BringToFront();

            var timer = new Timer { Interval = durationMs };
            timer.Tick += (s, e) =>
            {
                timer.Dispose();
                parent.Controls.Remove(toast);
                toast.Dispose();
            };
            timer.Start();
        }
    }
}
