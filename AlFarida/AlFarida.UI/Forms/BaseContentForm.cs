using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms
{
    /// <summary>
    /// Base class for every inner page rendered inside MainShell's content area.
    /// Provides a consistent RTL layout: page header (title + optional subtitle +
    /// 1px bottom border) on top, a scrollable content area below. Includes
    /// reusable helpers for card panels, labeled fields, and buttons that match
    /// the Al-Farida design system.
    /// </summary>
    public partial class BaseContentForm : UserControl
    {
        protected Panel _headerPanel = new();
        protected Panel _headerContent = new();
        protected Label _titleLabel = new();
        protected Label _subtitleLabel = new();
        protected Panel _contentArea = new();
        protected Panel _rightButtonsPanel = new();

        protected string PageTitle { get; set; } = string.Empty;
        protected string PageSubtitle { get; set; } = string.Empty;

        public BaseContentForm()
        {
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            DoubleBuffered = true;
            BuildBase();
        }

        private void BuildBase()
        {
            // ── Page header (white surface, 1px bottom border, 64px tall) ──
            _headerPanel = new Panel
            {
                Height = AppTheme.PageHeaderHeight,
                Dock = DockStyle.Top,
                BackColor = AppTheme.Surface,
                Padding = new Padding(AppTheme.LargePadding, 0, AppTheme.LargePadding, 0)
            };
            _headerPanel.Paint += (s, e) =>
            {
                using var pen = new Pen(AppTheme.Border);
                e.Graphics.DrawLine(pen, 0, _headerPanel.Height - 1,
                    _headerPanel.Width, _headerPanel.Height - 1);
            };

            // Title (right-aligned in RTL)
            _titleLabel = new Label
            {
                Text = "",
                Dock = DockStyle.Top,
                Height = 34,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = AppTheme.TextPrimary,
                Font = AppTheme.FontHeading,
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.Transparent
            };

            // Subtitle (below title, smaller + muted)
            _subtitleLabel = new Label
            {
                Text = "",
                Dock = DockStyle.Bottom,
                Height = 26,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = AppTheme.TextMuted,
                Font = AppTheme.FontSmall,
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.Transparent,
                Visible = false
            };

            // Keep the action buttons anchored at the left edge without
            // shrinking the title area, so centered headers stay centered.
            _rightButtonsPanel = new Panel
            {
                Width = 360,
                Height = AppTheme.PageHeaderHeight,
                Location = Point.Empty,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 10)
            };

            _headerPanel.Controls.Add(_titleLabel);
            _headerPanel.Controls.Add(_subtitleLabel);
            _headerPanel.Controls.Add(_rightButtonsPanel);

            // ── Content scroll area ─────────────────────────────────
            _contentArea = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Background,
                AutoScroll = true,
                Padding = new Padding(AppTheme.LargePadding)
            };

            Controls.Add(_contentArea);
            Controls.Add(_headerPanel);
        }

        protected void SetTitle(string title)
        {
            PageTitle = title;
            _titleLabel.Text = title;
        }

        protected void SetSubtitle(string subtitle)
        {
            PageSubtitle = subtitle;
            _subtitleLabel.Text = subtitle;
            _subtitleLabel.Visible = !string.IsNullOrEmpty(subtitle);
        }

        /// <summary>
        /// Add a button to the header's left side (becomes the right side in RTL,
        /// i.e. next to the title).
        /// </summary>
        protected Button AddHeaderButton(string text, bool primary = true, int width = 140)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(8, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btn, primary);
            _rightButtonsPanel.Controls.Add(btn);
            // Re-dock: keep first-added at the far left so newest appears next to title
            btn.Dock = DockStyle.Left;
            return btn;
        }

        /// <summary>
        /// Creates a section CardPanel with optional title row.
        /// </summary>
        protected CardPanel MakeSection(string? sectionTitle = null)
        {
            var card = new CardPanel
            {
                Dock = DockStyle.Top,
                Margin = new Padding(0, 0, 0, AppTheme.SectionGap),
                AutoSize = false,
                Padding = new Padding(AppTheme.CardPadding)
            };
            if (!string.IsNullOrEmpty(sectionTitle))
            {
                var lbl = new Label
                {
                    Text = sectionTitle,
                    AutoSize = false,
                    Height = 28,
                    Dock = DockStyle.Top,
                    TextAlign = ContentAlignment.MiddleRight,
                    RightToLeft = RightToLeft.Yes,
                    ForeColor = AppTheme.TextPrimary,
                    Font = AppTheme.FontSubhead,
                    BackColor = Color.Transparent,
                    Padding = new Padding(0, 0, 0, 8)
                };
                lbl.Paint += (s, e) =>
                {
                    using var pen = new Pen(AppTheme.Border);
                    e.Graphics.DrawLine(pen, 0, lbl.Height - 1, lbl.Width, lbl.Height - 1);
                };
                card.Controls.Add(lbl);
            }
            return card;
        }

        /// <summary>Helper: creates labeled field row (RTL).</summary>
        protected (Label lbl, TextBox txt) MakeLabeledField(
            string label, string placeholder = "", bool isPassword = false)
        {
            var lbl = new Label
            {
                Text = label,
                AutoSize = false,
                Height = 22,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                ForeColor = AppTheme.TextSecondary,
                Font = AppTheme.FontBody,
                BackColor = Color.Transparent
            };
            var txt = new TextBox
            {
                Text = "",
                Height = AppTheme.InputHeight,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                Font = AppTheme.FontBody,
                RightToLeft = RightToLeft.Yes,
                UseSystemPasswordChar = isPassword
            };
            AppTheme.StyleTextBox(txt);
            if (!string.IsNullOrEmpty(placeholder)) txt.PlaceholderText = placeholder;
            return (lbl, txt);
        }

        /// <summary>Helper: makes a standard action button.</summary>
        protected Button MakeButton(string text, bool primary = true, int width = 140)
        {
            var btn = new Button { Text = text, Width = width };
            AppTheme.StyleButton(btn, primary);
            return btn;
        }

        /// <summary>Helper: makes a secondary button with an accent color.</summary>
        protected Button MakeSecondaryButton(string text, Color accent, int width = 140)
        {
            var btn = new Button { Text = text, Width = width };
            AppTheme.StyleSecondaryButton(btn, accent);
            return btn;
        }
    }
}
