using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AlFarida.Core.Models;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Controls
{
    /// <summary>Compact product tile showing name, barcode, price, and stock.</summary>
    public partial class ProductCard : UserControl
    {
        private Product? _product;
        public event EventHandler<int>? ProductSelected;

        public ProductCard()
        {
            InitializeComponent();
            Width = 200;
            Height = 130;
            BackColor = Color.Transparent;
            DoubleBuffered = true;
            RightToLeft = RightToLeft.Yes;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint
                  | ControlStyles.OptimizedDoubleBuffer
                  | ControlStyles.ResizeRedraw
                  | ControlStyles.UserPaint
                  | ControlStyles.SupportsTransparentBackColor, true);
            Paint += Card_Paint;
            Click += (s, e) => { if (_product != null) ProductSelected?.Invoke(this, _product.ProductID); };
        }

        public void SetProduct(Product p)
        {
            _product = p;
            Invalidate();
        }

        private void Card_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var bounds = ClientRectangle;
            // Soft shadow
            var shadowRect = new Rectangle(bounds.X, bounds.Y + 2, bounds.Width, bounds.Height);
            using (var shadowPath = AppTheme.GetRoundedPath(shadowRect, AppTheme.CardRadius))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(10, Color.Black)))
                g.FillPath(shadowBrush, shadowPath);
            // Body
            using (var cardPath = AppTheme.GetRoundedPath(bounds, AppTheme.CardRadius))
            using (var cardBrush = new SolidBrush(AppTheme.Surface))
                g.FillPath(cardBrush, cardPath);
            // Border
            var borderRect = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            using (var borderPath = AppTheme.GetRoundedPath(borderRect, AppTheme.CardRadius))
            using (var pen = new Pen(AppTheme.Border))
                g.DrawPath(pen, borderPath);

            if (_product == null) return;

            int pad = AppTheme.CardPadding;
            using var nameFont = AppTheme.FontBodyBold;
            using var priceFont = new Font("Segoe UI", 14f, FontStyle.Bold);
            using var stockFont = AppTheme.FontSmall;
            using var nameBrush = new SolidBrush(AppTheme.TextPrimary);
            using var priceBrush = new SolidBrush(AppTheme.Primary);
            using var stockBrush = new SolidBrush(_product.IsLowStock ? AppTheme.Danger : AppTheme.TextMuted);
            var sfRight = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Near,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };
            var sfLeft = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Near,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };
            // Name (top right)
            g.DrawString(Truncate(_product.NameAr, 26), nameFont, nameBrush,
                new RectangleF(pad, pad, bounds.Width - pad * 2, 30), sfRight);
            // Price (center)
            g.DrawString(_product.SalePrice.ToString("N2") + " ج", priceFont, priceBrush,
                new RectangleF(pad, pad + 32, bounds.Width - pad * 2, 30), sfLeft);
            // Stock
            g.DrawString($"المخزون: {_product.CurrentStock}", stockFont, stockBrush,
                new RectangleF(pad, bounds.Height - 24, bounds.Width - pad * 2, 18), sfLeft);
        }

        private static string Truncate(string s, int n) =>
            string.IsNullOrEmpty(s) ? s : (s.Length > n ? s.Substring(0, n - 1) + "…" : s);
    }
}
