using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Managers;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;
using AlFarida.UI.Forms.Auth;
using AlFarida.UI.Forms.Dashboard;
using AlFarida.UI.Forms.Sales;
using AlFarida.UI.Forms.Products;
using AlFarida.UI.Forms.Customers;
using AlFarida.UI.Forms.Inventory;
using AlFarida.UI.Forms.Reports;
using AlFarida.UI.Forms.Settings;
using AlFarida.UI.Helpers;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.UI.Forms
{
    public partial class MainShell : Form
    {
        private SidebarControl _sidebar = new();
        private Panel _topbar = new();
        private Panel _content = new();
        private Label _lblDate = new();
        private Label _lblTime = new();
        private Button _btnNotif = new();
        private int _notifCount = 0;
        private Image? _brandLogo;
        private ContextMenuStrip? _quickNavMenu;

        public MainShell()
        {
            AppLogger.Log("MainShell.ctor: start");
            Text = "الفريدة – نظام نقطة البيع";
            Size = new Size(1400, 860);
            MinimumSize = new Size(1180, 720);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            BackColor = AppTheme.Background;
            DoubleBuffered = true;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            AppLogger.Log("MainShell.ctor: calling BuildUI()");
            BuildUI();
            AppLogger.Log("MainShell.ctor: BuildUI done");
            AppLogger.Log("MainShell.ctor: calling NavigateTo('Dashboard')");
            NavigateTo("Dashboard");
            AppLogger.Log("MainShell.ctor: NavigateTo done");

            // Live clock
            var timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += (s, e) => UpdateClock();
            timer.Start();
            UpdateClock();
            AppLogger.Log("MainShell.ctor: end");
        }

        private void BuildUI()
        {
            try
            {
                string logoPath = System.IO.Path.Combine(AppContext.BaseDirectory, "Resources", "logo.jpg");
                if (System.IO.File.Exists(logoPath))
                    _brandLogo = Image.FromFile(logoPath);
            }
            catch (Exception ex)
            {
                AppLogger.Log(ex, "MainShell.LoadBrandLogo");
            }

            // ── Topbar ───────────────────────────────────────────────────
            _topbar = new Panel
            {
                Height = AppTheme.TopbarHeight,
                Dock = DockStyle.Top,
                BackColor = AppTheme.Topbar,
                Padding = new Padding(0, 0, 0, 6)
            };
            _topbar.Paint += (s, e) =>
            {
                using var pen = new Pen(AppTheme.TopbarBorder);
                e.Graphics.DrawLine(pen, 0, _topbar.Height - 1, _topbar.Width, _topbar.Height - 1);
            };

            // Right-side: brand block (logo placeholder + name)
            var brandPanel = new Panel
            {
                Width = 280,
                Dock = DockStyle.Right,
                BackColor = Color.Transparent,
                Padding = new Padding(8, 0, 10, 0)
            };
            brandPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                // Brand mark
                float x = brandPanel.Width - 122, y = (brandPanel.Height - 54) / 2f, sz = 110, markHeight = 54;
                using var markPath = AppTheme.GetRoundedPath(new Rectangle((int)x, (int)y, (int)sz, (int)markHeight), 10);
                using var markBrush = new SolidBrush(AppTheme.Primary);
                g.FillPath(markBrush, markPath);
                if (_brandLogo != null)
                {
                    // Crop the new square logo artwork to its complete wordmark.
                    var source = new RectangleF(_brandLogo.Width * .04f, _brandLogo.Height * .30f,
                        _brandLogo.Width * .92f, _brandLogo.Height * .35f);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    var logoBounds = new RectangleF(x + 4, y + 8, sz - 8, 38);
                    g.DrawImage(_brandLogo, logoBounds, source, GraphicsUnit.Pixel);
                }
                else
                {
                    using var monoFont = new Font("Tahoma", 24f, FontStyle.Bold);
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("ف", monoFont, Brushes.White, new RectangleF(x, y - 1, sz, markHeight), sf);
                }
                // Name
                using var nameFont = new Font("Tahoma", 14f, FontStyle.Bold);
                g.DrawString("الفريدة", nameFont,
                    new SolidBrush(AppTheme.TextPrimary),
                    new RectangleF(10, y + 5, brandPanel.Width - 148, 25), new StringFormat
                    { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center });
                using var subFont = new Font("Segoe UI", 8f);
                g.DrawString("AL-FARIDA  ◆  POS", subFont,
                    new SolidBrush(AppTheme.TextMuted),
                    new RectangleF(10, y + 29, brandPanel.Width - 148, 20), new StringFormat
                    { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center });
            };

            // Center: date/time block
            var clockPanel = new Panel
            {
                Width = 280,
                Dock = DockStyle.Right,
                BackColor = Color.Transparent,
                Padding = new Padding(4, 5, 12, 5)
            };
            _lblDate = new Label
            {
                Text = "",
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontBodyBold,
                ForeColor = AppTheme.TextPrimary,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            _lblTime = new Label
            {
                Text = "",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            clockPanel.Controls.Add(_lblTime);
            clockPanel.Controls.Add(_lblDate);

            // Notification bell
            _btnNotif = new Button
            {
                Width = 40,
                Height = 42,
                Dock = DockStyle.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextSecondary,
                Cursor = Cursors.Hand,
                Text = "",
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 11, 10, 11)
            };
            _btnNotif.FlatAppearance.BorderSize = 0;
            _btnNotif.FlatAppearance.MouseOverBackColor = AppTheme.SurfaceAlt;
            _btnNotif.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                // Draw a small bell in vectors so it renders on Windows
                // installations without emoji fonts.
                using var bellPen = new Pen(AppTheme.TextSecondary, 1.8f)
                { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                float cx = _btnNotif.ClientSize.Width / 2f;
                float cy = _btnNotif.ClientSize.Height / 2f - 2;
                g.DrawArc(bellPen, cx - 6, cy - 7, 12, 14, 180, 180);
                g.DrawLine(bellPen, cx - 6, cy + 1, cx - 6, cy + 4);
                g.DrawLine(bellPen, cx + 6, cy + 1, cx + 6, cy + 4);
                g.DrawLine(bellPen, cx - 6, cy + 4, cx + 6, cy + 4);
                g.DrawArc(bellPen, cx - 2.5f, cy + 2, 5, 4, 0, 180);
                using var bellDotBrush = new SolidBrush(AppTheme.TextSecondary);
                g.FillEllipse(bellDotBrush, cx - 1, cy - 11, 2, 2);
                // Red badge with count
                if (_notifCount > 0)
                {
                    var badgeRect = new Rectangle(_btnNotif.Width - 19, 3, 16, 16);
                    using var badgePath = AppTheme.GetRoundedPath(badgeRect, 8);
                    using var badgeBrush = new SolidBrush(AppTheme.Danger);
                    g.FillPath(badgeBrush, badgePath);
                    using var badgeFont = new Font("Segoe UI", 7.5f, FontStyle.Bold);
                    var bsf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(_notifCount > 9 ? "9+" : _notifCount.ToString(),
                        badgeFont, Brushes.White, badgeRect, bsf);
                }
            };
            _btnNotif.Click += (s, e) =>
            {
                try
                {
                    using var db = new AlFarida.DAL.Context.AlFaridaDbContext();
                    int low = db.Products.Count(p => p.CurrentStock <= p.MinStockLevel && p.IsActive);
                    _notifCount = low;
                    _btnNotif.Invalidate();
                    MessageBox.Show(low == 0
                        ? "✓ لا توجد إشعارات حالياً."
                        : $"⚠ لديك {low} منتج تحت الحد الأدنى من المخزون.",
                        "الإشعارات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"تعذّر تحميل الإشعارات: {ex.Message}",
                        "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // Quick jump menu for common pages, available from the top bar.
            var quickNavButton = new Button
            {
                Width = 42,
                Height = 42,
                Dock = DockStyle.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Surface,
                Cursor = Cursors.Hand,
                AccessibleName = "انتقال سريع",
                Margin = new Padding(0, 11, 6, 11)
            };
            quickNavButton.FlatAppearance.BorderSize = 0;
            quickNavButton.FlatAppearance.MouseOverBackColor = AppTheme.SurfaceAlt;
            quickNavButton.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(AppTheme.TextSecondary, 1.8f)
                { StartCap = LineCap.Round, EndCap = LineCap.Round };
                float cx = quickNavButton.ClientSize.Width / 2f - 2;
                float cy = quickNavButton.ClientSize.Height / 2f - 5;
                g.DrawEllipse(pen, cx - 5, cy - 5, 10, 10);
                g.DrawLine(pen, cx + 3, cy + 3, cx + 8, cy + 8);
            };
            var quickNavTip = new ToolTip();
            quickNavTip.SetToolTip(quickNavButton, "انتقال سريع إلى صفحة");
            quickNavButton.Click += (s, e) =>
            {
                if (_quickNavMenu == null || _quickNavMenu.IsDisposed)
                {
                    _quickNavMenu = new ContextMenuStrip { RightToLeft = RightToLeft.Yes };
                    (string Label, string Page)[] shortcuts =
                    {
                        ("نقطة البيع", "NewSale"),
                        ("الفواتير", "InvoiceHistory"),
                        ("المنتجات", "Products"),
                        ("العملاء", "Customers"),
                        ("المخزون", "Inventory"),
                        ("تحليلات لوحة التحكم", "DashboardAnalytics"),
                        ("لوحة التحكم", "Dashboard")
                    };
                    foreach (var shortcut in shortcuts)
                    {
                        var page = shortcut.Page;
                        _quickNavMenu.Items.Add(shortcut.Label, null, (_, _) => NavigateTo(page));
                    }
                }
                _quickNavMenu.Show(quickNavButton, new Point(0, quickNavButton.Height));
            };
            Disposed += (_, _) =>
            {
                _quickNavMenu?.Dispose();
                _quickNavMenu = null;
            };

            // User profile block (far left in RTL)
            var userPanel = new Panel
            {
                Width = 280,
                Dock = DockStyle.Left,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Padding = new Padding(10, 0, 8, 0)
            };
            userPanel.Click += (s, e) =>
            {
                var user = SessionManager.CurrentUser;
                if (user == null) return;
                string role = user.Role.ToString() switch
                { "Admin" => "المدير العام", "Manager" => "مدير", "Cashier" => "كاشير", _ => "موظف" };
                MessageBox.Show(
                    $"الاسم: {user.FullNameAr}\nاسم المستخدم: {user.Username}\nالدور: {role}",
                    "بيانات الحساب", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            var profileTip = new ToolTip();
            profileTip.SetToolTip(userPanel, "عرض بيانات الحساب");
            userPanel.Paint += (s, e) =>
            {
                if (s is not Panel p) return;
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                // Avatar circle (right side of the panel)
                int sz = 38, ax = p.Width - sz - 12, ay = (p.Height - sz) / 2;
                using var avatarBrush = new SolidBrush(AppTheme.PrimaryLight);
                g.FillEllipse(avatarBrush, ax, ay, sz, sz);
                string initial = "م";
                if (!string.IsNullOrEmpty(SessionManager.CurrentUser?.FullNameAr))
                    initial = SessionManager.CurrentUser.FullNameAr.Substring(0, 1);
                using var avatarFont = new Font("Tahoma", 13f, FontStyle.Bold);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(initial, avatarFont, Brushes.White, new RectangleF(ax, ay, sz, sz), sf);
                // Name + role (left of avatar)
                using var nameFont = new Font("Segoe UI", 10f, FontStyle.Bold);
                g.DrawString(SessionManager.CurrentUser?.FullNameAr ?? "المستخدم",
                    nameFont, new SolidBrush(AppTheme.TextPrimary),
                    new RectangleF(4, ay + 1, p.Width - sz - 24, 20),
                    new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center });
                string role = SessionManager.CurrentUser?.Role.ToString() switch
                { "Admin" => "المدير العام", "Manager" => "مدير", "Cashier" => "كاشير", _ => "موظف" };
                using var roleFont = new Font("Segoe UI", 9f);
                g.DrawString(role, roleFont, new SolidBrush(AppTheme.TextMuted),
                    new RectangleF(4, ay + 19, p.Width - sz - 24, 21),
                    new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center });
            };

            _topbar.Controls.Add(userPanel);
            _topbar.Controls.Add(_btnNotif);
            _topbar.Controls.Add(quickNavButton);
            _topbar.Controls.Add(clockPanel);
            _topbar.Controls.Add(brandPanel);

            // ── Sidebar ──────────────────────────────────────────────────
            _sidebar = new SidebarControl();
            _sidebar.PageSelected += NavigateTo;
            _sidebar.LogoutRequested += (s, e) =>
            {
                if (MessageBox.Show("تأكيد تسجيل الخروج؟", "تأكيد",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                SessionManager.Logout();
                var login = new LoginForm();
                login.Show();
                Close();
                Application.DoEvents();
            };

            // ── Content ──────────────────────────────────────────────────
            _content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Background,
                Padding = new Padding(0)
            };

            Controls.Add(_content);
            Controls.Add(_sidebar);
            Controls.Add(_topbar);

            // Load notification count from DB
            try
            {
                using var db = new AlFarida.DAL.Context.AlFaridaDbContext();
                _notifCount = db.Products.Count(p => p.CurrentStock <= p.MinStockLevel && p.IsActive);
                _btnNotif.Invalidate();
            }
            catch { /* DB unavailable */ }
        }

        private void UpdateClock()
        {
            try
            {
                string day = DateTime.Now.ToString("dddd", new System.Globalization.CultureInfo("ar-EG"));
                string date = DateTime.Now.ToString("dd MMMM yyyy", new System.Globalization.CultureInfo("ar-EG"));
                _lblDate.Text = $"{day}  |  {date}";
                _lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
            }
            catch
            {
                _lblDate.Text = DateTime.Now.ToString("yyyy/MM/dd");
                _lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
            }
        }

        private void NavigateTo(string page)
        {
            AppLogger.Log($"NavigateTo: page='{page}'");
            _sidebar.SetActivePage(page);
            // Dispose the previous page before replacing it. Clearing the
            // collection alone leaves its controls (and any timers/resources)
            // alive for the lifetime of the shell.
            while (_content.Controls.Count > 0)
            {
                var oldView = _content.Controls[0];
                _content.Controls.RemoveAt(0);
                oldView.Dispose();
            }
            Control? view;
            try
            {
                view = page switch
                {
                    "Dashboard" => new DashboardForm(),
                    "DashboardAnalytics" => new DashboardAnalyticsForm(),
                    "NewSale" => new NewSaleForm(),
                    "InvoiceHistory" => new InvoiceHistoryForm(),
                    "ReturnInvoice" => new ReturnInvoiceForm(),
                    "HoldInvoices" => new HoldInvoicesForm(),
                    "Products" => new ProductsForm(),
                    "Categories" => new CategoriesForm(),
                    "Suppliers" => new SuppliersForm(),
                    "Customers" => new CustomersForm(),
                    "Inventory" => new InventoryForm(),
                    "LowStock" => new LowStockForm(),
                    "StockMovement" => new StockMovementForm(),
                    "PurchaseOrders" => new PurchaseOrdersForm(),
                    "CustomerDebtReport" => new CustomerDebtReportForm(),
                    "SalesReport" => new SalesReportForm(),
                    "ProfitReport" => new ProfitReportForm(),
                    "InventoryReport" => new InventoryReportForm(),
                    "Users" => new UsersForm(),
                    "Permissions" => new PermissionsForm(),
                    "Settings" => new SystemSettingsForm(),
                    _ => null
                };
                AppLogger.Log($"NavigateTo: created view of type {view?.GetType().Name ?? "null"}");
            }
            catch (Exception ex)
            {
                AppLogger.Log(ex, $"NavigateTo('{page}') constructor");
                MessageBox.Show(
                    "تعذّر فتح الصفحة: " + page + "\n\n" +
                    "السبب: " + ex.Message + "\n\n" +
                    "راجع ملف السجل: AlFarida.log",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Fallback: show a friendly error panel instead of crashing
                view = MakeErrorView(page, ex);
            }
            if (view != null)
            {
                // Some screens are implemented as Forms while others are
                // UserControls. A Form must be made non-top-level before it
                // can be hosted inside the shell's content panel.
                if (view is Form childForm)
                {
                    childForm.TopLevel = false;
                    childForm.FormBorderStyle = FormBorderStyle.None;
                    childForm.ShowInTaskbar = false;
                }
                view.Dock = DockStyle.Fill;
                _content.Controls.Add(view);
                view.Show();
            }
        }

        /// <summary>
        /// Builds a non-crashing fallback view that shows the page name and
        /// the exception message instead of letting the app die. Lets the
        /// user click another sidebar item to recover.
        /// </summary>
        private static Control MakeErrorView(string page, Exception ex)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Background,
                Padding = new Padding(AppTheme.LargePadding),
                RightToLeft = RightToLeft.Yes
            };
            panel.Controls.Add(new Label
            {
                Text = "⚠ تعذّر تحميل صفحة: " + page,
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontHeading,
                ForeColor = AppTheme.Danger,
                BackColor = Color.Transparent
            });
            panel.Controls.Add(new Label
            {
                Text = "السبب: " + ex.Message + "\n\nاختر صفحة أخرى من الشريط الجانبي للمتابعة.\nراجع ملف السجل AlFarida.log للتفاصيل التقنية.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopRight,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            });
            return panel;
        }
    }
}
