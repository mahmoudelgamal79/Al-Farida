using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Controls
{
    /// <summary>
    /// Custom scrollable panel that hides the ugly native Windows scrollbar
    /// and exposes a thin, brand-colored custom scrollbar instead.
    /// Internally uses a Panel with manual item positioning (no FlowLayoutPanel).
    /// Scrolling is done via mouse wheel and the custom scrollbar thumb.
    /// </summary>
    internal class NoScrollbarPanel : Panel
    {
        private int _contentHeight;
        private int _scrollOffset;
        private bool _hovering;

        public NoScrollbarPanel()
        {
            DoubleBuffered = true;
            AutoScroll = false;
            BackColor = Color.Transparent;
            // Listen for mouse wheel
            MouseWheel += (s, e) =>
            {
                if (_contentHeight <= Height) return;
                int delta = e.Delta > 0 ? -46 : 46;
                int maxOff = _contentHeight - Height;
                _scrollOffset = Math.Max(0, Math.Min(maxOff, _scrollOffset + delta));
                LayoutItems();
                Invalidate();
            };
        }

        /// <summary>Total height of the inner content (set when items are added).</summary>
        public int ContentHeight
        {
            get => _contentHeight;
            set
            {
                _contentHeight = value;
                _scrollOffset = 0;
                LayoutItems();
                Invalidate();
            }
        }

        public List<Control> Items { get; } = new();

        public void AddItem(Control c)
        {
            Items.Add(c);
            c.Top = (Items.Count - 1) * (c.Height + c.Margin.Vertical);
            Controls.Add(c);
            _contentHeight = Items.Count * (c.Height + c.Margin.Vertical);
            LayoutItems();
        }

        public void ClearItems()
        {
            foreach (var c in Items) Controls.Remove(c);
            Items.Clear();
            _contentHeight = 0;
            _scrollOffset = 0;
            Invalidate();
        }

        private void LayoutItems()
        {
            for (int i = 0; i < Items.Count; i++)
            {
                var c = Items[i];
                c.Top = i * (c.Height + c.Margin.Vertical) - _scrollOffset;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Draw custom thin scrollbar on the left (inner side in RTL)
            if (_contentHeight > Height)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int trackX = 0;
                int trackY = 0;
                int trackW = 4;
                int trackH = Height;
                // Track background
                using var trackBrush = new SolidBrush(Color.FromArgb(15, Color.White));
                g.FillRectangle(trackBrush, trackX, trackY, trackW, trackH);
                // Thumb
                float ratio = (float)Height / _contentHeight;
                int thumbH = Math.Max(30, (int)(Height * ratio));
                int maxOff = _contentHeight - Height;
                int thumbY = maxOff > 0 ? (int)((float)_scrollOffset / maxOff * (Height - thumbH)) : 0;
                Color thumbColor = _hovering ? Color.FromArgb(180, Color.White) : Color.FromArgb(90, Color.White);
                using var thumbBrush = new SolidBrush(thumbColor);
                using var thumbPath = AppTheme.GetRoundedPath(
                    new Rectangle(trackX, thumbY, trackW, thumbH), 2);
                g.FillPath(thumbBrush, thumbPath);
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hovering = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hovering = false; Invalidate(); base.OnMouseLeave(e); }
    }

    public partial class SidebarControl : UserControl
    {
        public event Action<string>? PageSelected;
        public event EventHandler? LogoutRequested;
        private string _activeItem = "Dashboard";
        private NoScrollbarPanel _navPanel = new();

        private readonly (string Label, string Page)[] _items =
        {
            ("لوحة التحكم", "Dashboard"),
            ("نقطة البيع", "NewSale"),
            ("الفواتير", "InvoiceHistory"),
            ("المرتجعات", "ReturnInvoice"),
            ("الفواتير المعلّقة", "HoldInvoices"),
            ("المنتجات", "Products"),
            ("التصنيفات", "Categories"),
            ("المورّدون", "Suppliers"),
            ("العملاء", "Customers"),
            ("المخزون", "Inventory"),
            ("الحد الأدنى للمخزون", "LowStock"),
            ("حركات المخزون", "StockMovement"),
            ("أوامر الشراء", "PurchaseOrders"),
            ("تقارير المبيعات", "SalesReport"),
            ("تقارير الأرباح", "ProfitReport"),
            ("تقرير الديون", "CustomerDebtReport"),
            ("تقرير المخزون", "InventoryReport"),
            ("المستخدمون", "Users"),
            ("الصلاحيات", "Permissions"),
            ("الإعدادات", "Settings"),
        };

        public SidebarControl() { BuildUI(); }

        private void BuildUI()
        {
            Width = AppTheme.SidebarWidth;
            BackColor = AppTheme.Sidebar;
            Dock = DockStyle.Left;
            DoubleBuffered = true;

            // ── Nav panel (custom, no native scrollbar) ────────────────
            _navPanel = new NoScrollbarPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 4, 14, 4)  // reserve a slim rail for the custom scrollbar
            };
            // Subtle vertical gradient on the sidebar
            Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(
                    ClientRectangle,
                    AppTheme.Primary,
                    Color.FromArgb(unchecked((int)0xFF0A1E16)),
                    90f);
                e.Graphics.FillRectangle(brush, ClientRectangle);
            };

            foreach (var item in _items)
                _navPanel.AddItem(CreateNavItem(item.Label, item.Page));

            // ── Logout (bottom) ──────────────────────────────────────
            var btnLogout = new Panel
            {
                Height = 52,
                Dock = DockStyle.Bottom,
                BackColor = AppTheme.PrimaryDark,
                Cursor = Cursors.Hand
            };
            btnLogout.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var topPen = new Pen(Color.FromArgb(30, Color.White));
                g.DrawLine(topPen, 0, 0, btnLogout.Width, 0);
                using var arrowFont = new Font("Segoe UI", 13f);
                using var txtFont = new Font("Segoe UI", 10f, FontStyle.Bold);
                g.DrawString("⏻", arrowFont,
                    new SolidBrush(Color.FromArgb(180, AppTheme.Danger)),
                    new RectangleF(20, 14, 30, 30),
                    new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                g.DrawString("تسجيل الخروج", txtFont,
                    new SolidBrush(AppTheme.SidebarText),
                    new RectangleF(0, 0, btnLogout.Width - 16, btnLogout.Height),
                    new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center });
            };
            btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = Color.FromArgb(unchecked((int)0xFF2A1A1A));
            btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = AppTheme.PrimaryDark;
            btnLogout.Click += (s, e) => LogoutRequested?.Invoke(this, EventArgs.Empty);

            // ── Version footer ───────────────────────────────────────
            var footer = new Label
            {
                Text = "Al-Farida  ◆  v1.0  ◆  2026",
                Height = 28,
                Dock = DockStyle.Bottom,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(120, AppTheme.AccentMuted),
                Font = new Font("Segoe UI", 7.5f),
                BackColor = AppTheme.PrimaryDark
            };

            Controls.Add(_navPanel);
            Controls.Add(btnLogout);
            Controls.Add(footer);
        }

        private Panel CreateNavItem(string label, string page)
        {
            bool isActive = page == _activeItem;
            var row = new Panel
            {
                Width = AppTheme.SidebarWidth - 24,
                Height = AppTheme.SidebarItemHeight,
                Margin = Padding.Empty,
                Tag = page,
                Cursor = Cursors.Hand,
                BackColor = isActive ? AppTheme.SidebarActive : Color.Transparent
            };
            row.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var r = new Rectangle(0, 0, row.Width - 1, row.Height - 1);

                // Active: rounded fill + left accent bar
                if (page == _activeItem)
                {
                    using var fillPath = AppTheme.GetRoundedPath(r, 10);
                    using var fillBrush = new SolidBrush(AppTheme.SidebarActive);
                    g.FillPath(fillBrush, fillPath);
                    // Left accent bar (3px wide, ~55% height, vertically centered)
                    var barHeight = (int)(row.Height * 0.55);
                    var barY = (row.Height - barHeight) / 2;
                    using var barBrush = new SolidBrush(AppTheme.PrimaryAccent);
                    g.FillRectangle(barBrush, row.Width - 5, barY, 3, barHeight);
                }

                // Icon (white circle for active, dim for inactive)
                float iconSize = 22;
                float iconX = 12;
                float iconY = (row.Height - iconSize) / 2;
                if (isActive)
                {
                    using var iconBrush = new SolidBrush(Color.FromArgb(50, Color.White));
                    g.FillEllipse(iconBrush, iconX, iconY, iconSize, iconSize);
                }
                DrawNavIcon(g, page, new RectangleF(iconX + 3, iconY + 3, iconSize - 6, iconSize - 6),
                    isActive ? Color.White : AppTheme.SidebarText);

                // Label (Arabic, RTL)
                using var lblFont = isActive ? AppTheme.FontSidebarActive : AppTheme.FontSidebarItem;
                using var lblBrush = new SolidBrush(isActive ? Color.White : AppTheme.SidebarText);
                var lblRect = new RectangleF(44, 0, row.Width - 56, row.Height);
                var lblSf = new StringFormat
                {
                    Alignment = StringAlignment.Far,
                    LineAlignment = StringAlignment.Center,
                    FormatFlags = StringFormatFlags.DirectionRightToLeft
                };
                g.DrawString(label, lblFont, lblBrush, lblRect, lblSf);
            };

            EventHandler mouseEnter = (s, e) =>
            {
                if (page != _activeItem) row.BackColor = AppTheme.SidebarHover;
            };
            EventHandler mouseLeave = (s, e) =>
            {
                if (page != _activeItem) row.BackColor = Color.Transparent;
            };
            row.MouseEnter += mouseEnter;
            row.MouseLeave += mouseLeave;
            row.Click += (s, e) => OnNavClick(page);
            return row;
        }

        private static void DrawNavIcon(Graphics g, string page, RectangleF r, Color color)
        {
            using var pen = new Pen(color, 1.7f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            float x = r.X, y = r.Y, w = r.Width, h = r.Height;
            void Line(float x1, float y1, float x2, float y2) => g.DrawLine(pen, x1, y1, x2, y2);
            void Box(float bx, float by, float bw, float bh) => g.DrawRectangle(pen, bx, by, bw, bh);

            switch (page)
            {
                case "Dashboard":
                    Line(x, y + h * .45f, x + w * .5f, y); Line(x + w * .5f, y, x + w, y + h * .45f);
                    Line(x + w * .15f, y + h * .38f, x + w * .15f, y + h); Line(x + w * .85f, y + h * .38f, x + w * .85f, y + h);
                    Line(x + w * .15f, y + h, x + w * .85f, y + h); break;
                case "NewSale": case "PurchaseOrders":
                    Line(x, y, x + w * .2f, y); Line(x + w * .2f, y, x + w * .4f, y + h * .7f);
                    Line(x + w * .4f, y + h * .7f, x + w * .88f, y + h * .7f); Line(x + w * .88f, y + h * .7f, x + w, y + h * .2f);
                    Line(x + w * .25f, y + h * .3f, x + w * .95f, y + h * .3f); break;
                case "InvoiceHistory": case "CustomerDebtReport":
                    Box(x + w * .15f, y, w * .7f, h); Line(x + w * .3f, y + h * .3f, x + w * .7f, y + h * .3f);
                    Line(x + w * .3f, y + h * .52f, x + w * .7f, y + h * .52f); Line(x + w * .3f, y + h * .74f, x + w * .62f, y + h * .74f); break;
                case "HoldInvoices":
                    Box(x + w * .18f, y + h * .12f, w * .2f, h * .76f); Box(x + w * .62f, y + h * .12f, w * .2f, h * .76f); break;
                case "ReturnInvoice": case "StockMovement":
                    Line(x + w, y + h * .25f, x + w * .3f, y + h * .25f); Line(x + w * .3f, y + h * .25f, x + w * .08f, y + h * .5f);
                    Line(x + w * .08f, y + h * .5f, x + w * .3f, y + h * .75f); Line(x + w * .3f, y + h * .75f, x + w, y + h * .75f); break;
                case "Products": case "InventoryReport":
                    Box(x + w * .08f, y + h * .22f, w * .84f, h * .68f); Line(x + w * .08f, y + h * .22f, x + w * .5f, y);
                    Line(x + w * .5f, y, x + w * .92f, y + h * .22f); Line(x + w * .5f, y, x + w * .5f, y + h * .9f); break;
                case "Categories":
                    Line(x, y + h * .22f, x + w * .38f, y + h * .22f); Line(x + w * .38f, y + h * .22f, x + w * .52f, y + h * .4f);
                    Line(x + w * .52f, y + h * .4f, x + w, y + h * .4f); Box(x, y + h * .22f, w, h * .68f); break;
                case "Suppliers":
                    Line(x + w * .1f, y + h, x + w * .1f, y + h * .25f); Line(x + w * .1f, y + h * .25f, x + w * .9f, y + h * .25f);
                    Line(x + w * .9f, y + h * .25f, x + w * .9f, y + h); Line(x, y + h, x + w, y + h);
                    for (int i = 0; i < 3; i++) Line(x + w * (.28f + i * .22f), y + h * .3f, x + w * (.28f + i * .22f), y + h * .52f); break;
                case "Customers": case "Users":
                    g.DrawEllipse(pen, x + w * .35f, y, w * .3f, h * .38f); g.DrawArc(pen, x + w * .12f, y + h * .35f, w * .76f, h * .65f, 180, 180); break;
                case "Inventory": case "LowStock": case "SalesReport": case "ProfitReport":
                    Line(x, y + h, x, y); Line(x, y + h, x + w, y + h); Line(x + w * .18f, y + h * .75f, x + w * .18f, y + h * .5f);
                    Line(x + w * .48f, y + h * .75f, x + w * .48f, y + h * .28f); Line(x + w * .78f, y + h * .75f, x + w * .78f, y + h * .08f); break;
                case "Permissions":
                    g.DrawArc(pen, x + w * .2f, y, w * .6f, h * .7f, 180, 180); Box(x + w * .1f, y + h * .38f, w * .8f, h * .58f); break;
                case "Settings":
                    g.DrawEllipse(pen, x + w * .12f, y + h * .12f, w * .76f, h * .76f); g.DrawEllipse(pen, x + w * .38f, y + h * .38f, w * .24f, h * .24f);
                    for (int i = 0; i < 4; i++) { float a = i * (float)Math.PI / 2; Line(x + w * .5f + (float)Math.Cos(a) * w * .4f, y + h * .5f + (float)Math.Sin(a) * h * .4f, x + w * .5f + (float)Math.Cos(a) * w * .52f, y + h * .5f + (float)Math.Sin(a) * h * .52f); } break;
                default:
                    g.DrawEllipse(pen, x + w * .1f, y + h * .1f, w * .8f, h * .8f); break;
            }
        }

        private void OnNavClick(string page)
        {
            _activeItem = page;
            _navPanel.ClearItems();
            foreach (var item in _items)
                _navPanel.AddItem(CreateNavItem(item.Label, item.Page));
            PageSelected?.Invoke(page);
        }

        public void SetActivePage(string page)
        {
            _activeItem = page;
            _navPanel.ClearItems();
            foreach (var item in _items)
                _navPanel.AddItem(CreateNavItem(item.Label, item.Page));
        }
    }
}
