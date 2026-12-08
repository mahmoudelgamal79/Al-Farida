using System;
using System.Drawing;
using System.Windows.Forms;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Auth
{
    /// <summary>Brief splash screen shown on startup while DB initializes.</summary>
    public partial class SplashScreen : Form
    {
        private readonly Timer _timer = new() { Interval = 1500 };

        public SplashScreen()
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(540, 320);
            BackColor = AppTheme.Primary;
            DoubleBuffered = true;
            RightToLeft = RightToLeft.Yes;

            Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                // Decorative circles
                using var deco = new SolidBrush(Color.FromArgb(15, Color.White));
                g.FillEllipse(deco, -80, -80, 240, 240);
                g.FillEllipse(deco, Width - 140, Height - 140, 260, 260);
                // Brand mark
                float x = (Width - 72) / 2f, y = 60, sz = 72;
                using var markPath = AppTheme.GetRoundedPath(new Rectangle((int)x, (int)y, (int)sz, (int)sz), 16);
                using var markBrush = new SolidBrush(AppTheme.PrimaryLight);
                g.FillPath(markBrush, markPath);
                using var monoFont = new Font("Tahoma", 28f, FontStyle.Bold);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("ف", monoFont, Brushes.White, new RectangleF(x, y - 2, sz, sz), sf);

                using var nameFont = new Font("Tahoma", 24f, FontStyle.Bold);
                g.DrawString("الفريدة", nameFont, Brushes.White,
                    new RectangleF(0, 150, Width, 40), sf);
                using var subFont = new Font("Segoe UI", 10f);
                g.DrawString("نظام إدارة المبيعات والمخزون", subFont,
                    new SolidBrush(AppTheme.AccentMuted), new RectangleF(0, 196, Width, 24), sf);
                using var loadFont = new Font("Segoe UI", 9f);
                g.DrawString("جاري التحميل...", loadFont,
                    new SolidBrush(AppTheme.AccentMuted), new RectangleF(0, 232, Width, 24), sf);
            };
            _timer.Tick += (s, e) => Close();
            _timer.Start();
        }
    }
}
