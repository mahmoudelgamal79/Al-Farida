using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlFarida.UI.Themes
{
    /// <summary>
    /// Central design system for the Al-Farida POS / inventory application.
    /// All colors, fonts, sizes, and reusable style helpers live here so that
    /// every Form / UserControl pulls from a single source of truth.
    ///
    /// Brand identity:
    ///   • Deep forest green sidebar / topbar (#0F241E)
    ///   • Light gray app background (#F4F6F8)
    ///   • Pure white cards with 16px radius and soft drop shadows
    ///   • Arabic-first RTL layout
    ///   • Modern Arabic-friendly font stack
    /// </summary>
    public static class AppTheme
    {
        // ── Brand palette ──────────────────────────────────────────────
        public static readonly Color Primary =
            ColorTranslator.FromHtml("#0F241E");            // deep forest green (sidebar/topbar)
        public static readonly Color PrimaryDark =
            ColorTranslator.FromHtml("#081813");            // even darker (logo panel, footer)
        public static readonly Color PrimaryMid =
            ColorTranslator.FromHtml("#1A2E2A");            // mid forest (active item bg)
        public static readonly Color PrimaryLight =
            ColorTranslator.FromHtml("#2D5A4A");            // accent green (charts, badges)
        public static readonly Color PrimaryAccent =
            ColorTranslator.FromHtml("#3D6B59");            // brighter accent (active indicator)

        public static readonly Color Accent =
            Color.White;
        public static readonly Color AccentMuted =
            ColorTranslator.FromHtml("#B7C8BC");            // dim text on dark surfaces

        // ── Sidebar / Topbar ──────────────────────────────────────────
        public static readonly Color Sidebar = Primary;
        public static readonly Color SidebarHover =
            ColorTranslator.FromHtml("#1B3A2A");
        public static readonly Color SidebarActive =
            ColorTranslator.FromHtml("#243B33");
        public static readonly Color SidebarText =
            ColorTranslator.FromHtml("#C8D8CE");
        public static readonly Color SidebarTextActive =
            Color.White;
        public static readonly Color Topbar = Color.White;
        public static readonly Color TopbarBorder =
            ColorTranslator.FromHtml("#E5E7EB");

        // ── Surface / Background ──────────────────────────────────────
        public static readonly Color Background =
            ColorTranslator.FromHtml("#F4F6F8");            // app background
        public static readonly Color Surface =
            Color.White;                                    // cards, panels
        public static readonly Color SurfaceAlt =
            ColorTranslator.FromHtml("#F9FAFB");            // table header, hover
        public static readonly Color SurfaceTinted =
            ColorTranslator.FromHtml("#F1F3F4");
        public static readonly Color Border =
            ColorTranslator.FromHtml("#E5E7EB");
        public static readonly Color BorderLight =
            ColorTranslator.FromHtml("#F3F4F6");
        public static readonly Color Shadow =
            Color.FromArgb(20, Color.Black);                // 8% alpha for soft shadows

        // ── Text ──────────────────────────────────────────────────────
        public static readonly Color TextPrimary =
            ColorTranslator.FromHtml("#1F2937");
        public static readonly Color TextSecondary =
            ColorTranslator.FromHtml("#6B7280");
        public static readonly Color TextMuted =
            ColorTranslator.FromHtml("#9CA3AF");
        public static readonly Color TextOnDark = Color.White;

        // ── Semantic colors ───────────────────────────────────────────
        public static readonly Color Success =
            ColorTranslator.FromHtml("#16A34A");
        public static readonly Color SuccessLight =
            ColorTranslator.FromHtml("#E8F5E9");
        public static readonly Color Warning =
            ColorTranslator.FromHtml("#D97706");
        public static readonly Color WarningLight =
            ColorTranslator.FromHtml("#FEF3C7");
        public static readonly Color Danger =
            ColorTranslator.FromHtml("#DC2626");
        public static readonly Color DangerLight =
            ColorTranslator.FromHtml("#FEE2E2");
        public static readonly Color Info =
            ColorTranslator.FromHtml("#0284C7");
        public static readonly Color InfoLight =
            ColorTranslator.FromHtml("#E0F2FE");

        // ── DataGrid ──────────────────────────────────────────────────
        public static readonly Color GridHeader =
            ColorTranslator.FromHtml("#F9FAFB");
        public static readonly Color GridHeaderText =
            ColorTranslator.FromHtml("#374151");
        public static readonly Color GridRowAlt =
            ColorTranslator.FromHtml("#FAFBFC");
        public static readonly Color GridHover =
            ColorTranslator.FromHtml("#F9FAFB");
        public static readonly Color GridSelection =
            ColorTranslator.FromHtml("#E8F5E9");
        public static readonly Color GridSelectionText =
            ColorTranslator.FromHtml("#0F241E");

        // ── Typography (modern Arabic-friendly stack) ─────────────────
        // We use "Segoe UI" as the primary Latin font; for Arabic text on
        // Windows, the system will fall back automatically. To enforce an
        // Arabic typeface on headings we use "Tahoma" which has solid
        // Arabic glyphs across all Windows versions.
        public static Font FontTitle =>
            new Font("Segoe UI", 20f, FontStyle.Bold);
        public static Font FontHeading =>
            new Font("Segoe UI", 14f, FontStyle.Bold);
        public static Font FontSubhead =>
            new Font("Segoe UI", 11f, FontStyle.Bold);
        public static Font FontBody =>
            new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static Font FontBodyBold =>
            new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static Font FontSmall =>
            new Font("Segoe UI", 8.5f, FontStyle.Regular);
        public static Font FontSmallBold =>
            new Font("Segoe UI", 8.5f, FontStyle.Bold);
        public static Font FontArabic =>
            new Font("Tahoma", 10f, FontStyle.Regular);
        public static Font FontArabicBold =>
            new Font("Tahoma", 11f, FontStyle.Bold);
        public static Font FontSidebarItem =>
            new Font("Segoe UI", 11.5f, FontStyle.Regular);
        public static Font FontSidebarActive =>
            new Font("Segoe UI", 11.5f, FontStyle.Bold);
        public static Font FontKPI =>
            new Font("Segoe UI", 26f, FontStyle.Bold);
        public static Font FontKPILabel =>
            new Font("Segoe UI", 9f, FontStyle.Regular);
        public static Font FontKPISub =>
            new Font("Segoe UI", 8.5f, FontStyle.Bold);
        public static Font FontBadge =>
            new Font("Segoe UI", 8f, FontStyle.Bold);

        // ── Sizes ─────────────────────────────────────────────────────
        public const int SidebarWidth = 280;
        public const int TopbarHeight = 64;
        public const int PageHeaderHeight = 60;
        public const int ToolbarHeight = 56;
        public const int StatusBarHeight = 36;

        public const int CardRadius = 16;
        public const int ButtonRadius = 8;
        public const int InputRadius = 8;
        public const int BadgeRadius = 6;

        public const int InputHeight = 38;
        public const int ButtonHeight = 38;
        public const int SidebarItemHeight = 44;
        public const int GridRowHeight = 44;
        public const int GridHeaderHeight = 44;

        public const int DefaultPadding = 16;
        public const int LargePadding = 24;
        public const int CardPadding = 20;
        public const int SectionGap = 20;       // vertical gap between rows
        public const int CardGap = 16;           // gap between adjacent cards

        // ── Helpers ────────────────────────────────────────────────────
        public static void StyleButton(Button btn, bool isPrimary = true)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = isPrimary ? Primary : Surface;
            btn.ForeColor = isPrimary ? TextOnDark : TextPrimary;
            btn.Font = FontSubhead;
            btn.Cursor = Cursors.Hand;
            btn.Height = ButtonHeight;
            // Keep enough room for localized captions and their icons even on
            // compact toolbar buttons.
            btn.Padding = new Padding(8, 0, 8, 0);
            btn.FlatAppearance.MouseOverBackColor = isPrimary ? PrimaryLight : SurfaceAlt;
            btn.FlatAppearance.MouseDownBackColor = isPrimary ? PrimaryMid : SurfaceTinted;
            btn.Region = GetRoundedRegion(btn.ClientRectangle, ButtonRadius);
            btn.Resize += (s, e) =>
            {
                if (s is Button b) b.Region = GetRoundedRegion(b.ClientRectangle, ButtonRadius);
            };
        }

        public static void StyleSecondaryButton(Button btn, Color accent)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Border;
            btn.BackColor = Surface;
            btn.ForeColor = accent;
            btn.Font = FontBodyBold;
            btn.Cursor = Cursors.Hand;
            btn.Height = ButtonHeight;
            btn.Padding = new Padding(8, 0, 8, 0);
            btn.FlatAppearance.MouseOverBackColor = SurfaceAlt;
            btn.Region = GetRoundedRegion(btn.ClientRectangle, ButtonRadius);
            btn.Resize += (s, e) =>
            {
                if (s is Button b) b.Region = GetRoundedRegion(b.ClientRectangle, ButtonRadius);
            };
        }

        public static void SetCellForeColor(DataGridViewCellFormattingEventArgs e, Color color)
        {
            if (e.CellStyle is { } style)
                style.ForeColor = color;
        }

        public static void StyleTextBox(TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Surface;
            txt.ForeColor = TextPrimary;
            txt.Font = FontBody;
            txt.Height = InputHeight;
            txt.Padding = new Padding(8, 0, 8, 0);
        }

        public static void StyleComboBox(ComboBox cmb)
        {
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.BackColor = Surface;
            cmb.ForeColor = TextPrimary;
            cmb.Font = FontBody;
            cmb.Height = InputHeight;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public static void StyleDataGrid(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Surface;
            dgv.GridColor = BorderLight;
            // Default cell style
            dgv.DefaultCellStyle.Font = FontBody;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.BackColor = Surface;
            dgv.DefaultCellStyle.SelectionBackColor = GridSelection;
            dgv.DefaultCellStyle.SelectionForeColor = GridSelectionText;
            dgv.DefaultCellStyle.Padding = new Padding(8, 8, 8, 8);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            // Alternating rows
            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridRowAlt;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = GridSelection;
            // Header
            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = GridHeaderText;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontSmallBold;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = GridHeaderHeight;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            // Rows
            dgv.RowTemplate.Height = GridRowHeight;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly = true;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        public static void PaintRoundedPanel(Graphics g, Rectangle bounds, Color fill, int radius)
        {
            using var path = GetRoundedPath(bounds, radius);
            using var brush = new SolidBrush(fill);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.FillPath(brush, path);
        }

        /// <summary>
        /// Paints a card: white fill, soft shadow, 16px radius, 1px border.
        /// Call from the Paint event of any container panel.
        /// </summary>
        public static void PaintCard(object? sender, PaintEventArgs e, int radius = CardRadius)
        {
            if (sender is not Control c) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var bounds = c.ClientRectangle;
            // Soft shadow (drawn first, slightly larger)
            var shadowRect = new Rectangle(bounds.X + 1, bounds.Y + 2, bounds.Width, bounds.Height);
            using (var shadowPath = GetRoundedPath(shadowRect, radius))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(8, Color.Black)))
                g.FillPath(shadowBrush, shadowPath);

            // Card body
            var cardRect = bounds;
            using (var cardPath = GetRoundedPath(cardRect, radius))
            using (var cardBrush = new SolidBrush(Surface))
                g.FillPath(cardBrush, cardPath);
            // Border
            using var pen = new Pen(Border);
            var borderRect = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            using var borderPath = GetRoundedPath(borderRect, radius);
            g.DrawPath(pen, borderPath);
        }

        public static GraphicsPath GetRoundedPath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            // Controls can briefly receive a zero-sized client rectangle while
            // WinForms is constructing or docking them. GDI+ rejects zero-size
            // arcs with "Parameter is not valid", which otherwise prevents a
            // page containing rounded cards from opening.
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return path;

            int d = Math.Min(Math.Max(2, radius * 2), Math.Min(bounds.Width, bounds.Height));
            radius = Math.Max(1, d / 2);
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Region GetRoundedRegion(Rectangle bounds, int radius)
        {
            using var path = GetRoundedPath(bounds, radius);
            return new Region(path);
        }

        /// <summary>
        /// Returns a standard "page header" panel: title on the right (RTL),
        /// 1px bottom border, 60px tall, white background.
        /// </summary>
        public static Panel CreatePageHeader(string title, string? subtitle = null)
        {
            var header = new Panel
            {
                Height = PageHeaderHeight,
                Dock = DockStyle.Top,
                BackColor = Surface,
                Padding = new Padding(LargePadding, 0, LargePadding, 0)
            };
            header.Paint += (s, e) =>
            {
                using var p = new Pen(Border);
                e.Graphics.DrawLine(p, 0, header.Height - 1, header.Width, header.Height - 1);
            };
            var lbl = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 34,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = FontHeading,
                ForeColor = TextPrimary,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            if (!string.IsNullOrEmpty(subtitle))
            {
                var sub = new Label
                {
                    Text = subtitle,
                    Dock = DockStyle.Bottom,
                    Height = 26,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = FontSmall,
                    ForeColor = TextMuted,
                    BackColor = Color.Transparent,
                    RightToLeft = RightToLeft.Yes
                };
                header.Controls.Add(sub);
            }
            header.Controls.Add(lbl);
            return header;
        }

        /// <summary>
        /// Standard toolbar: 56px tall, light background, holds buttons + search.
        /// </summary>
        public static Panel CreateToolbar()
        {
            return new Panel
            {
                Height = ToolbarHeight,
                Dock = DockStyle.Top,
                BackColor = Background,
                // A 38px action button needs to fit inside the toolbar client
                // area without its top or bottom being clipped.
                Padding = new Padding(LargePadding, 8, LargePadding, 8)
            };
        }

        public static FlowLayoutPanel CreateToolbarGroup(int width, DockStyle dock)
        {
            return new FlowLayoutPanel
            {
                Dock = dock,
                Width = width,
                Height = 40,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = false,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
        }

        /// <summary>
        /// Standard status bar: 36px tall, dark green, white text.
        /// </summary>
        public static Panel CreateStatusBar(string text = "")
        {
            var bar = new Panel
            {
                Height = StatusBarHeight,
                Dock = DockStyle.Bottom,
                BackColor = Primary,
                Padding = new Padding(LargePadding, 0, LargePadding, 0)
            };
            bar.Controls.Add(new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = FontSmall,
                ForeColor = AccentMuted,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            });
            return bar;
        }
    }
}
