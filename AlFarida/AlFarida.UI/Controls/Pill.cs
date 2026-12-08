using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Controls
{
    /// <summary>
    /// Small rounded status badge ("pill"). Auto-picks color from a kind string:
    /// success / warning / danger / info / neutral. Ideal for status cells.
    /// </summary>
    public partial class Pill : UserControl
    {
        private string _kind = "neutral";
        private string _text = "";

        public Pill()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            SetStyle(ControlStyles.AllPaintingInWmPaint
                  | ControlStyles.OptimizedDoubleBuffer
                  | ControlStyles.ResizeRedraw
                  | ControlStyles.UserPaint
                  | ControlStyles.SupportsTransparentBackColor, true);
            Height = 22;
            Width = 80;
        }

        public string Kind
        {
            get => _kind;
            set { _kind = value; Invalidate(); }
        }

        [AllowNull]
        public override string Text
        {
            get => _text;
            set { _text = value ?? string.Empty; Invalidate(); ResizeToFit(); }
        }

        private void ResizeToFit()
        {
            if (string.IsNullOrEmpty(_text)) return;
            using var g = CreateGraphics();
            var size = g.MeasureString(_text, AppTheme.FontBadge);
            Width = (int)size.Width + 16;
            Height = (int)Math.Max(22, size.Height + 8);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color bg, fg;
            switch (_kind.ToLowerInvariant())
            {
                case "success":   bg = AppTheme.SuccessLight; fg = AppTheme.Success; break;
                case "warning":   bg = AppTheme.WarningLight; fg = AppTheme.Warning; break;
                case "danger":
                case "error":     bg = AppTheme.DangerLight;  fg = AppTheme.Danger;  break;
                case "info":      bg = AppTheme.InfoLight;    fg = AppTheme.Info;    break;
                default:          bg = AppTheme.SurfaceAlt;   fg = AppTheme.TextSecondary; break;
            }
            var r = ClientRectangle;
            var radius = AppTheme.BadgeRadius;
            using var path = AppTheme.GetRoundedPath(r, radius);
            using var bgBrush = new SolidBrush(bg);
            g.FillPath(bgBrush, path);
            using var pen = new Pen(Color.FromArgb(40, fg));
            g.DrawPath(pen, path);
            using var fBrush = new SolidBrush(fg);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(_text, AppTheme.FontBadge, fBrush, r, sf);
        }
    }
}
