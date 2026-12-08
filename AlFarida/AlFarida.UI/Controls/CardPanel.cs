using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Controls
{
    /// <summary>
    /// A reusable rounded white card with a soft drop shadow. Mimics the
    /// "card" pattern shown in the Al-Farida design mockup: 16px radius,
    /// 1px border, 20px inner padding, subtle shadow.
    ///
    /// Use as a container for any block of UI (KPI tile, chart panel,
    /// table panel, dialog body, etc.). Children should dock to Fill.
    /// </summary>
    public partial class CardPanel : UserControl
    {
        private int _radius = AppTheme.CardRadius;
        private bool _showShadow = true;
        private Color _fillColor = AppTheme.Surface;

        public CardPanel()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Padding = new Padding(AppTheme.CardPadding);
            SetStyle(ControlStyles.AllPaintingInWmPaint
                  | ControlStyles.OptimizedDoubleBuffer
                  | ControlStyles.ResizeRedraw
                  | ControlStyles.UserPaint
                  | ControlStyles.SupportsTransparentBackColor, true);
        }

        /// <summary>Corner radius in px (default 16).</summary>
        [Category("Appearance")]
        [DefaultValue(16)]
        public int Radius
        {
            get => _radius;
            set { _radius = value; Invalidate(); }
        }

        /// <summary>Whether to draw the soft drop shadow.</summary>
        [Category("Appearance")]
        [DefaultValue(true)]
        public bool ShowShadow
        {
            get => _showShadow;
            set { _showShadow = value; Invalidate(); }
        }

        /// <summary>Card fill color (default white).</summary>
        [Category("Appearance")]
        public Color FillColor
        {
            get => _fillColor;
            set { _fillColor = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var bounds = ClientRectangle;

            // Soft shadow (offset 0,2; 8% black; rounded)
            if (_showShadow)
            {
                var shadowRect = new Rectangle(bounds.X, bounds.Y + 2, bounds.Width, bounds.Height - 1);
                using var shadowPath = AppTheme.GetRoundedPath(shadowRect, _radius);
                using var shadowBrush = new SolidBrush(Color.FromArgb(10, Color.Black));
                g.FillPath(shadowBrush, shadowPath);
            }

            // Card body
            var cardRect = bounds;
            using var cardPath = AppTheme.GetRoundedPath(cardRect, _radius);
            using var cardBrush = new SolidBrush(_fillColor);
            g.FillPath(cardBrush, cardPath);

            // Border
            var borderRect = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            using var borderPath = AppTheme.GetRoundedPath(borderRect, _radius);
            using var pen = new Pen(AppTheme.Border);
            g.DrawPath(pen, borderPath);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            // WinForms may resize the control through 0x0 during initialization.
            // Do not ask GDI+ to build a rounded region until it has real bounds.
            if (ClientSize.Width > 0 && ClientSize.Height > 0)
                Region = AppTheme.GetRoundedRegion(ClientRectangle, _radius);
        }
    }
}
