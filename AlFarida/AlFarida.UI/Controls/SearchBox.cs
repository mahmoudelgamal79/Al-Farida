using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Forms;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Controls
{
    /// <summary>Reusable search box with embedded 🔍 icon and placeholder text.</summary>
    public partial class SearchBox : UserControl
    {
        private TextBox _txt = new();
        private Panel _iconPanel = new();
        public new event EventHandler? TextChanged;

        public string Placeholder
        {
            get => _txt.PlaceholderText;
            set => _txt.PlaceholderText = value;
        }

        [AllowNull]
        public override string Text
        {
            get => _txt.Text;
            set => _txt.Text = value;
        }

        public SearchBox()
        {
            InitializeComponent();
            Width = 320;
            Height = AppTheme.InputHeight;
            BackColor = AppTheme.Surface;
            DoubleBuffered = true;
            RightToLeft = RightToLeft.Yes;
            SetStyle(ControlStyles.AllPaintingInWmPaint
                  | ControlStyles.OptimizedDoubleBuffer
                  | ControlStyles.ResizeRedraw
                  | ControlStyles.UserPaint
                  | ControlStyles.SupportsTransparentBackColor, true);

            // Icon panel on the right (RTL)
            _iconPanel = new Panel
            {
                Width = 36,
                Dock = DockStyle.Right,
                BackColor = Color.Transparent
            };
            _iconPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var f = new Font("Segoe UI", 11f, FontStyle.Bold);
                using var b = new SolidBrush(AppTheme.TextMuted);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("🔍", f, b, new RectangleF(0, 0, _iconPanel.Width, _iconPanel.Height), sf);
            };

            _txt = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.None,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                RightToLeft = RightToLeft.Yes,
                Margin = new Padding(8, 0, 8, 0)
            };
            _txt.TextChanged += (s, e) => TextChanged?.Invoke(this, e);

            Controls.Add(_txt);
            Controls.Add(_iconPanel);

            // Rounded border on the whole control
            Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var r = new Rectangle(0, 0, Width - 1, Height - 1);
                using var path = AppTheme.GetRoundedPath(r, AppTheme.InputRadius);
                using var pen = new Pen(AppTheme.Border);
                g.DrawPath(pen, path);
            };
        }
    }
}
