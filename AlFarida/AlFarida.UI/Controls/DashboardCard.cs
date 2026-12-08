using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Controls
{
    /// <summary>
    /// KPI card matching the Al-Farida design mockup:
    ///   • White background, 16px rounded corners, soft drop shadow
    ///   • Top: small muted title (right-aligned in RTL)
    ///   • Center: large bold KPI value
    ///   • Bottom: trend / sub-text in success/warning color
    ///   • Right edge: colored icon in a soft tinted circle
    /// </summary>
    public partial class DashboardCard : UserControl
    {
        public string CardTitle { get; set; } = "العنوان";
        public string KPIValue { get; set; } = "0";
        public string SubText { get; set; } = "";
        public Color AccentColor { get; set; } = AppTheme.Primary;
        public string Icon { get; set; } = "◈";

        public DashboardCard()
        {
            Size = new Size(260, 130);
            BackColor = Color.Transparent;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint
                  | ControlStyles.OptimizedDoubleBuffer
                  | ControlStyles.ResizeRedraw
                  | ControlStyles.UserPaint
                  | ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var bounds = ClientRectangle;

            // Soft shadow
            var shadowRect = new Rectangle(bounds.X, bounds.Y + 2, bounds.Width, bounds.Height);
            using (var shadowPath = AppTheme.GetRoundedPath(shadowRect, AppTheme.CardRadius))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(10, Color.Black)))
                g.FillPath(shadowBrush, shadowPath);

            // Card body (white)
            var cardRect = bounds;
            using (var cardPath = AppTheme.GetRoundedPath(cardRect, AppTheme.CardRadius))
            using (var cardBrush = new SolidBrush(AppTheme.Surface))
                g.FillPath(cardBrush, cardPath);

            // 1px border
            var borderRect = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            using (var borderPath = AppTheme.GetRoundedPath(borderRect, AppTheme.CardRadius))
            using (var pen = new Pen(AppTheme.Border))
                g.DrawPath(pen, borderPath);

            int pad = 18;

            // Top-right: title (small muted)
            using var titleFont = new Font("Tahoma", 9.5f, FontStyle.Bold);
            using var titleBrush = new SolidBrush(AppTheme.TextSecondary);
            var titleRect = new RectangleF(pad, pad, bounds.Width - pad * 2 - 50, 24);
            var sfRight = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Near,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };
            g.DrawString(CardTitle, titleFont, titleBrush, titleRect, sfRight);

            // Right side: icon circle (soft tinted)
            int iconSize = 40;
            var iconRect = new Rectangle(bounds.Width - pad - iconSize, pad + 4, iconSize, iconSize);
            using (var iconBgBrush = new SolidBrush(Color.FromArgb(28, AccentColor)))
            using (var iconPath = AppTheme.GetRoundedPath(iconRect, iconSize / 2))
                g.FillPath(iconBgBrush, iconPath);
            DrawIcon(g, iconRect, AccentColor, Icon);

            // Center-left: large KPI value
            float valueFontSize = bounds.Width < 210 ? 18f : bounds.Width < 250 ? 20f : 24f;
            if (KPIValue.Length > 12) valueFontSize = Math.Max(16f, valueFontSize - 2f);
            using var valueFont = new Font("Segoe UI", valueFontSize, FontStyle.Bold);
            using var valueBrush = new SolidBrush(AppTheme.TextPrimary);
            var valueRect = new RectangleF(pad, pad + 28, bounds.Width - pad * 2 - iconSize, 48);
            var sfLeft = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };
            g.DrawString(KPIValue, valueFont, valueBrush, valueRect, sfLeft);

            // Bottom-left: trend / sub text
            if (!string.IsNullOrWhiteSpace(SubText))
            {
                using var subFont = AppTheme.FontKPISub;
                Color subColor = SubText.TrimStart().StartsWith("+") || SubText.TrimStart().StartsWith("▲")
                    ? AppTheme.Success
                    : (SubText.TrimStart().StartsWith("-") || SubText.TrimStart().StartsWith("▼")
                        ? AppTheme.Danger
                        : AppTheme.TextMuted);
                using var subBrush = new SolidBrush(subColor);
                var subRect = new RectangleF(pad, bounds.Height - 26, bounds.Width - pad * 2 - iconSize, 18);
                g.DrawString(SubText, subFont, subBrush, subRect, sfLeft);
            }
        }

        private static void DrawIcon(Graphics g, Rectangle r, Color color, string kind)
        {
            using var pen = new Pen(color, 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            float x = r.X + 11, y = r.Y + 11, w = r.Width - 22, h = r.Height - 22;
            switch (kind)
            {
                case "sales":
                    g.DrawEllipse(pen, x + 1, y + 1, w - 2, h - 2);
                    g.DrawLine(pen, x + w / 2, y + 4, x + w / 2, y + h - 4);
                    g.DrawArc(pen, x + 5, y + 4, w - 10, h / 2 - 2, 190, 160);
                    g.DrawArc(pen, x + 5, y + h / 2, w - 10, h / 2 - 2, 10, 160);
                    break;
                case "profit":
                    g.DrawLine(pen, x + 1, y + h - 2, x + 1, y + 1);
                    g.DrawLine(pen, x + 1, y + h - 2, x + w - 1, y + h - 2);
                    g.DrawLines(pen, new[]
                    {
                        new PointF(x + 4, y + h - 7), new PointF(x + 9, y + h - 12),
                        new PointF(x + 13, y + h - 9), new PointF(x + w - 3, y + 4)
                    });
                    break;
                case "invoice":
                    g.DrawRectangle(pen, x + 3, y + 1, w - 6, h - 2);
                    g.DrawLine(pen, x + 7, y + 7, x + w - 7, y + 7);
                    g.DrawLine(pen, x + 7, y + 12, x + w - 7, y + 12);
                    g.DrawLine(pen, x + 7, y + 17, x + w - 10, y + 17);
                    break;
                case "stock":
                    g.DrawPolygon(pen, new[]
                    {
                        new PointF(x + w / 2, y + 1), new PointF(x + w - 1, y + h - 2),
                        new PointF(x + 1, y + h - 2)
                    });
                    g.DrawLine(pen, x + w / 2, y + 7, x + w / 2, y + 13);
                    using (var dotBrush = new SolidBrush(color))
                        g.FillEllipse(dotBrush, x + w / 2 - 1, y + 16, 2, 2);
                    break;
                case "debt":
                    g.DrawRoundedRectangle(pen, new Rectangle((int)x + 1, (int)y + 3, (int)w - 2, (int)h - 6), 3);
                    g.DrawLine(pen, x + 2, y + 9, x + w - 2, y + 9);
                    g.DrawLine(pen, x + 5, y + 15, x + 11, y + 15);
                    break;
                default:
                    g.DrawEllipse(pen, x + 2, y + 2, w - 4, h - 4);
                    break;
            }
        }

        protected override void OnResize(EventArgs e) { base.OnResize(e); Invalidate(); }
    }

    /// <summary>GraphicsPath extension for rounded rectangles.</summary>
    internal static class GraphicsExtensions
    {
        public static void DrawRoundedRectangle(this Graphics g, Pen pen, Rectangle r, int rad)
        {
            using var path = AppTheme.GetRoundedPath(r, rad);
            g.DrawPath(pen, path);
        }
    }
}
