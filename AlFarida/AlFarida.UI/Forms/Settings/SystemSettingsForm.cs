using System;
using System.Drawing;
using System.Windows.Forms;
using AlFarida.BLL.Services;
using AlFarida.Core.Enums;
using AlFarida.DAL.Context;
using AlFarida.Core.Models;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.UI.Forms.Settings
{
    public partial class SystemSettingsForm : UserControl
    {
        public SystemSettingsForm()
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            DoubleBuffered = true;
            BuildUI();
        }

        private void BuildUI()
        {
            var header = AppTheme.CreatePageHeader("⚙  الإعدادات", "بيانات المتجر والمستخدمون والنسخ الاحتياطي");
            var navigationBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = AppTheme.Surface
            };
            navigationBar.Paint += (s, e) =>
            {
                using var pen = new Pen(AppTheme.Border);
                e.Graphics.DrawLine(pen, 0, navigationBar.Height - 1, navigationBar.Width, navigationBar.Height - 1);
            };

            var navigation = new FlowLayoutPanel
            {
                Width = 728,
                Height = 52,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            var content = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Background };
            var pages = new[]
            {
                BuildGeneralTab(),
                BuildUsersTab(),
                BuildBackupTab(),
                BuildColorsTab()
            };
            var pageButtons = new Button[pages.Length];
            int activePage = -1;

            void SelectPage(int index)
            {
                if (activePage == index) return;
                activePage = index;
                for (int i = 0; i < pages.Length; i++)
                {
                    pages[i].Visible = i == index;
                    if (i == index) pages[i].BringToFront();

                    var button = pageButtons[i];
                    bool selected = i == index;
                    button.BackColor = selected ? AppTheme.Primary : AppTheme.Surface;
                    button.ForeColor = selected ? Color.White : AppTheme.TextSecondary;
                    button.Font = selected ? AppTheme.FontSubhead : AppTheme.FontBodyBold;
                    button.FlatAppearance.MouseOverBackColor = selected ? AppTheme.PrimaryLight : AppTheme.SurfaceAlt;
                }
            }

            string[] pageLabels = { "⚙  عام", "♙  المستخدمون", "▣  النسخ الاحتياطي", "✦  المظهر" };
            for (int i = 0; i < pages.Length; i++)
            {
                int pageIndex = i;
                pages[i].Dock = DockStyle.Fill;
                pages[i].Visible = false;
                content.Controls.Add(pages[i]);

                var button = new Button
                {
                    Text = pageLabels[i],
                    Width = 170,
                    Height = 42,
                    Margin = new Padding(6, 5, 6, 5),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                AppTheme.StyleSecondaryButton(button, AppTheme.TextSecondary);
                button.FlatAppearance.BorderSize = 0;
                button.Click += (s, e) => SelectPage(pageIndex);
                pageButtons[i] = button;
                navigation.Controls.Add(button);
            }

            void CenterNavigation()
            {
                navigation.Left = Math.Max(0, (navigationBar.ClientSize.Width - navigation.Width) / 2);
                navigation.Top = Math.Max(0, (navigationBar.ClientSize.Height - navigation.Height) / 2);
            }
            navigationBar.Controls.Add(navigation);
            navigationBar.Resize += (s, e) => CenterNavigation();
            CenterNavigation();
            SelectPage(0);

            Controls.Add(content);
            Controls.Add(navigationBar);
            Controls.Add(header);
        }

        // ── General ──────────────────────────────────────────────
        private Panel BuildGeneralTab()
        {
            var tab = new Panel { BackColor = AppTheme.Background, RightToLeft = RightToLeft.Yes, Padding = new Padding(AppTheme.LargePadding), AutoScroll = true };
            const int contentLeft = 40;
            const int contentWidth = 640;
            var card = new CardPanel { Width = 760, Height = 570, Padding = new Padding(AppTheme.CardPadding) };
            int y = 16;
            void AddSection(string title)
            {
                card.Controls.Add(new Label
                {
                    Text = title,
                    Left = contentLeft, Top = y, Width = contentWidth, Height = 26,
                    Font = AppTheme.FontSubhead,
                    ForeColor = AppTheme.Primary,
                    TextAlign = ContentAlignment.MiddleRight,
                    BackColor = Color.Transparent
                });
                y += 30;
                var sep = new Panel
                {
                    Left = contentLeft, Top = y, Width = contentWidth, Height = 1, BackColor = AppTheme.Border
                };
                card.Controls.Add(sep);
                y += 12;
            }
            TextBox Row(string lbl, string val = "")
            {
                card.Controls.Add(new Label
                {
                    Text = lbl,
                    Left = contentLeft, Top = y, Width = contentWidth, Height = 22,
                    Font = AppTheme.FontBody,
                    ForeColor = AppTheme.TextSecondary,
                    TextAlign = ContentAlignment.MiddleRight,
                    BackColor = Color.Transparent
                });
                var txt = new TextBox
                {
                    Left = contentLeft, Top = y + 24, Width = contentWidth, Height = AppTheme.InputHeight,
                    Text = val,
                    Font = AppTheme.FontBody,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = AppTheme.Surface,
                    ForeColor = AppTheme.TextPrimary,
                    RightToLeft = RightToLeft.Yes
                };
                card.Controls.Add(txt);
                y += 64;
                return txt;
            }

            AddSection("بيانات المتجر");
            var txtStore = Row("اسم المتجر", "الفريدة للأدوات المنزلية");
            var txtPhone = Row("رقم الهاتف");
            var txtAddr = Row("العنوان");
            AddSection("إعدادات الفواتير");
            var txtMsg = Row("رسالة أسفل الفاتورة", "شكراً لتعاملكم معنا ◆ الفريدة");

            var invoicePreview = new Panel
            {
                Left = contentLeft,
                Top = y,
                Width = contentWidth,
                Height = 58,
                BackColor = AppTheme.SurfaceAlt,
                Padding = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle
            };
            var previewText = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextPrimary,
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.Transparent,
                AutoEllipsis = true
            };
            invoicePreview.Controls.Add(previewText);
            card.Controls.Add(invoicePreview);
            y += 70;

            var lblDbStatus = new Label
            {
                Left = contentLeft,
                Top = y,
                Width = 390,
                Height = 40,
                Text = "حالة قاعدة البيانات: لم يتم الاختبار بعد",
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextMuted,
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.Transparent
            };
            var btnTestDb = new Button
            {
                Text = "اختبار الاتصال",
                Left = contentLeft + 410,
                Top = y,
                Width = 230,
                Height = 40,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleSecondaryButton(btnTestDb, AppTheme.Primary);
            btnTestDb.Click += async (s, e) =>
            {
                btnTestDb.Enabled = false;
                lblDbStatus.Text = "حالة قاعدة البيانات: جارٍ الاختبار...";
                lblDbStatus.ForeColor = AppTheme.TextMuted;
                try
                {
                    using var db = new AlFaridaDbContext();
                    bool connected = await db.Database.CanConnectAsync();
                    lblDbStatus.Text = connected
                        ? "حالة قاعدة البيانات: متصل"
                        : "حالة قاعدة البيانات: تعذّر الاتصال";
                    lblDbStatus.ForeColor = connected ? AppTheme.Success : AppTheme.Danger;
                }
                catch (Exception ex)
                {
                    lblDbStatus.Text = "حالة قاعدة البيانات: تعذّر الاتصال";
                    lblDbStatus.ForeColor = AppTheme.Danger;
                    MessageBox.Show($"تعذّر الاتصال بقاعدة البيانات:\n{ex.Message}", "اختبار الاتصال",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnTestDb.Enabled = true;
                }
            };
            card.Controls.Add(lblDbStatus);
            card.Controls.Add(btnTestDb);
            y += 54;

            var btnSave = new Button
            {
                Text = "✓  حفظ الإعدادات",
                Left = contentLeft, Top = y, Width = 220, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnSave, true);
            btnSave.Click += (s, e) =>
            {
                try
                {
                    var settings = new StoreSettings
                    {
                        StoreName = txtStore.Text,
                        Phone = txtPhone.Text,
                        Address = txtAddr.Text,
                        InvoiceMessage = txtMsg.Text
                    };
                    StoreSettings.Save(settings);
                    MessageBox.Show("✓  تم حفظ الإعدادات", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            card.Controls.Add(btnSave);
            // Load existing settings
            var existing = StoreSettings.Load();
            txtStore.Text = existing.StoreName;
            txtPhone.Text = existing.Phone;
            txtAddr.Text = existing.Address;
            txtMsg.Text = existing.InvoiceMessage;
            void RefreshPreview() => previewText.Text = string.IsNullOrWhiteSpace(txtMsg.Text)
                ? "(لا توجد رسالة أسفل الفاتورة)"
                : txtMsg.Text.Trim();
            txtMsg.TextChanged += (s, e) => RefreshPreview();
            RefreshPreview();

            AddCenteredCard(tab, card);
            return tab;
        }

        // ── Users ─────────────────────────────────────────────────
        private Panel BuildUsersTab()
        {
            var tab = new Panel { BackColor = AppTheme.Background, RightToLeft = RightToLeft.Yes, Padding = new Padding(AppTheme.LargePadding) };
            var content = new Panel { BackColor = Color.Transparent };
            AddCenteredContent(tab, content, 1120);
            var toolbar = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(0, 8, 0, 8) };
            var btnAdd = new Button
            {
                Text = "＋  مستخدم جديد",
                Width = 160, Height = AppTheme.ButtonHeight,
                Dock = DockStyle.Right, Margin = new Padding(0, 3, 8, 3)
            };
            AppTheme.StyleButton(btnAdd, true);
            var dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(dgv);
            dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "ID",     Visible = false },
                new DataGridViewTextBoxColumn { Name = "Name",   HeaderText = "الاسم",          FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "User",   HeaderText = "اسم المستخدم", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Role",   HeaderText = "الدور",         Width = 110 },
                new DataGridViewTextBoxColumn { Name = "Active", HeaderText = "نشط",            Width = 70 },
                new DataGridViewButtonColumn  { Name = "Edit",   HeaderText = "",              Width = 60, Text = "✏",  UseColumnTextForButtonValue = true },
                new DataGridViewButtonColumn  { Name = "Del",    HeaderText = "",              Width = 60, Text = "🗑", UseColumnTextForButtonValue = true }
            });
            btnAdd.Click += (s, e) =>
            {
                using var dlg = new AddUserDialog();
                dlg.ShowDialog();
                LoadUsers(dgv);
            };
            dgv.CellClick += async (s, e) =>
            {
                if (e.RowIndex < 0) return;
                int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["ID"].Value);
                if (e.ColumnIndex == dgv.Columns["Edit"].Index)
                {
                    using var dlg = new AddUserDialog(id);
                    dlg.ShowDialog();
                    LoadUsers(dgv);
                }
                else if (e.ColumnIndex == dgv.Columns["Del"].Index)
                {
                    if (MessageBox.Show("تأكيد حذف المستخدم؟", "تأكيد",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                    try
                    {
                        using var ctx = new AlFaridaDbContext();
                        var emp = await ctx.Employees.FindAsync(id);
                        if (emp != null)
                        {
                            ctx.Employees.Remove(emp);
                            await ctx.SaveChangesAsync();
                        }
                        LoadUsers(dgv);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };
            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            gridCard.Controls.Add(dgv);
            toolbar.Controls.Add(btnAdd);
            content.Controls.Add(gridCard);
            content.Controls.Add(toolbar);
            LoadUsers(dgv);
            return tab;
        }

        private static async void LoadUsers(DataGridView dgv)
        {
            try
            {
                using var ctx = new AlFaridaDbContext();
                var list = await ctx.Employees.ToListAsync();
                dgv.Rows.Clear();
                foreach (var e in list)
                {
                    string role = e.Role switch
                    { UserRole.Admin => "مدير عام", UserRole.Manager => "مدير", UserRole.Cashier => "كاشير", _ => "موظف" };
                    dgv.Rows.Add(e.EmployeeID, e.FullNameAr, e.Username, role,
                        e.IsActive ? "✓" : "—", "✏", "🗑");
                }
            }
            catch { }
        }

        // ── Backup ────────────────────────────────────────────────
        private Panel BuildBackupTab()
        {
            var tab = new Panel { BackColor = AppTheme.Background, RightToLeft = RightToLeft.Yes, Padding = new Padding(AppTheme.LargePadding) };
            var card = new CardPanel { Width = 720, Height = 240, Padding = new Padding(AppTheme.CardPadding) };
            var svc = new BackupService();
            card.Controls.Add(new Label
            {
                Text = "حفظ نسخة احتياطية من قاعدة البيانات",
                Left = 40, Top = 16, Width = 640, Height = 28,
                Font = AppTheme.FontSubhead,
                ForeColor = AppTheme.Primary,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            });
            card.Controls.Add(new Label
            {
                Text = "مجلد الحفظ",
                Left = 40, Top = 60, Width = 640, Height = 22,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            });
            var txtFolder = new TextBox
            {
                Left = 60, Top = 84, Width = 460, Height = AppTheme.InputHeight,
                Text = @"C:\Backups\AlFarida",
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary
            };
            var btnBrowse = new Button
            {
                Text = "تصفح",
                Left = 534, Top = 84, Width = 126, Height = AppTheme.InputHeight,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleSecondaryButton(btnBrowse, AppTheme.Primary);
            btnBrowse.Click += (s, e) =>
            {
                using var dlg = new FolderBrowserDialog();
                if (dlg.ShowDialog() == DialogResult.OK) txtFolder.Text = dlg.SelectedPath;
            };
            var btnBackup = new Button
            {
                Text = "◆  إنشاء نسخة احتياطية الآن",
                Left = 60, Top = 140, Width = 300, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnBackup, true);
            btnBackup.Click += async (s, e) =>
            {
                btnBackup.Enabled = false;
                btnBackup.Text = "جاري النسخ...";
                try
                {
                    string f = await svc.BackupAsync(txtFolder.Text);
                    MessageBox.Show($"✓  تم الحفظ:\n{f}", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnBackup.Enabled = true;
                    btnBackup.Text = "◆  إنشاء نسخة احتياطية الآن";
                }
            };
            card.Controls.Add(new Label
            {
                Text = "تُحفظ النسخة بصيغة .bak في المجلد المحدد بالتاريخ والوقت",
                Left = 40, Top = 196, Width = 640, Height = 22,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            });
            card.Controls.Add(txtFolder);
            card.Controls.Add(btnBrowse);
            card.Controls.Add(btnBackup);
            AddCenteredCard(tab, card);
            return tab;
        }

        // ── Colors ────────────────────────────────────────────────
        private Panel BuildColorsTab()
        {
            var tab = new Panel { BackColor = AppTheme.Background, RightToLeft = RightToLeft.Yes, Padding = new Padding(AppTheme.LargePadding) };
            var card = new CardPanel { Width = 720, Height = 260, Padding = new Padding(AppTheme.CardPadding) };
            card.Controls.Add(new Label
            {
                Text = "نظام الألوان المستوحى من شعار الفريدة",
                Left = 40, Top = 16, Width = 640, Height = 28,
                Font = AppTheme.FontSubhead,
                ForeColor = AppTheme.Primary,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            });
            var swatches = new[]
            {
                ("اللون الرئيسي",   AppTheme.Primary),
                ("الداكن",          AppTheme.PrimaryDark),
                ("الفاتح",          AppTheme.PrimaryLight),
                ("النجاح",          AppTheme.Success),
                ("التحذير",         AppTheme.Warning),
                ("الخطر",           AppTheme.Danger),
                ("المعلومات",       AppTheme.Info),
            };
            int x = 76;
            foreach (var (name, color) in swatches)
            {
                var sw = new Panel
                {
                    BackColor = color,
                    Left = x, Top = 60, Width = 76, Height = 64
                };
                var swPath = AppTheme.GetRoundedPath(sw.ClientRectangle, 8);
                sw.Region = new Region(swPath);
                sw.Paint += (s, e) =>
                {
                    e.Graphics.DrawString(name, new Font("Segoe UI", 7.5f),
                        Brushes.White, new RectangleF(2, 40, 72, 20));
                };
                card.Controls.Add(sw);
                x += 82;
            }
            card.Controls.Add(new Label
            {
                Text = "الألوان مستوحاة مباشرة من شعار الفريدة ◆  ولا يمكن تغييرها",
                Left = 40, Top = 144, Width = 640, Height = 22,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            });
            AddCenteredCard(tab, card);
            return tab;
        }

        private static void AddCenteredCard(Panel tab, Control card)
        {
            tab.Controls.Add(card);
            void PositionCard()
            {
                card.Left = Math.Max(0, (tab.ClientSize.Width - card.Width) / 2);
                card.Top = Math.Max(AppTheme.DefaultPadding, (tab.ClientSize.Height - card.Height) / 2);
            }
            tab.Resize += (s, e) => PositionCard();
            PositionCard();
        }

        private static void AddCenteredContent(Panel tab, Panel content, int maxWidth)
        {
            tab.Controls.Add(content);
            void PositionContent()
            {
                content.Width = Math.Min(maxWidth, Math.Max(0, tab.ClientSize.Width - AppTheme.LargePadding * 2));
                content.Height = Math.Max(0, tab.ClientSize.Height - AppTheme.LargePadding * 2);
                content.Left = Math.Max(0, (tab.ClientSize.Width - content.Width) / 2);
                content.Top = AppTheme.LargePadding;
            }
            tab.Resize += (s, e) => PositionContent();
            PositionContent();
        }
    }

    // ── Add User Dialog (shared with UsersForm) ──────────────
    public class AddUserDialog : Form
    {
        private readonly int _editId;
        private TextBox _txtName = new(), _txtUser = new(), _txtPass = new();
        private ComboBox _cmbRole = new();
        private CheckBox _chkActive = new();

        public AddUserDialog(int editId = 0)
        {
            _editId = editId;
            Text = editId == 0 ? "إضافة مستخدم" : "تعديل مستخدم";
            Size = new Size(460, 410);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            var header = new Panel
            {
                Height = 56,
                Dock = DockStyle.Top,
                BackColor = AppTheme.Primary
            };
            header.Controls.Add(new Label
            {
                Text = editId == 0 ? "＋  إضافة مستخدم" : "✏  تعديل مستخدم",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontSubhead,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            });

            var body = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(AppTheme.CardPadding) };
            int y = 16;
            void Row(string lbl, Control ctrl)
            {
                body.Controls.Add(new Label
                {
                    Text = lbl,
                    Left = 20, Top = y, Width = 400, Height = 22,
                    Font = AppTheme.FontBody,
                    ForeColor = AppTheme.TextSecondary,
                    TextAlign = ContentAlignment.MiddleRight,
                    BackColor = Color.Transparent
                });
                ctrl.Left = 20; ctrl.Top = y + 24; ctrl.Width = 400;
                if (ctrl is TextBox t)
                {
                    t.Height = AppTheme.InputHeight;
                    t.Font = AppTheme.FontBody;
                    t.BorderStyle = BorderStyle.FixedSingle;
                    t.BackColor = AppTheme.Surface;
                    t.ForeColor = AppTheme.TextPrimary;
                    t.RightToLeft = RightToLeft.Yes;
                }
                body.Controls.Add(ctrl);
                y += 68;
            }
            Row("الاسم الكامل", _txtName);
            Row("اسم المستخدم", _txtUser);
            _txtPass.UseSystemPasswordChar = true;
            Row("كلمة المرور" + (editId > 0 ? " (اتركها فارغة للإبقاء)" : ""), _txtPass);
            _cmbRole.Items.AddRange(new[] { "مدير عام", "مدير", "كاشير", "موظف" });
            _cmbRole.SelectedIndex = 2; _cmbRole.Font = AppTheme.FontBody;
            _cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbRole.FlatStyle = FlatStyle.Flat;
            _cmbRole.Height = AppTheme.InputHeight;
            Row("الدور", _cmbRole);
            _chkActive = new CheckBox
            {
                Text = "حساب نشط",
                Left = 20, Top = y, AutoSize = true,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextPrimary,
                Checked = true
            };
            body.Controls.Add(_chkActive);
            y += 36;
            if (editId > 0) _ = LoadAsync();
            var btnSave = new Button
            {
                Text = "✓  حفظ",
                Left = 20, Top = y, Width = 200, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnSave, true);
            btnSave.Click += BtnSave_Click;
            var btnCancel = new Button
            {
                Text = "إلغاء",
                Left = 240, Top = y, Width = 180, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleSecondaryButton(btnCancel, AppTheme.TextSecondary);
            btnCancel.Click += (s, e) => Close();
            body.Controls.Add(btnSave);
            body.Controls.Add(btnCancel);

            Controls.Add(body);
            Controls.Add(header);
            Size = new Size(460, y + 150);
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            using var ctx = new AlFaridaDbContext();
            var emp = await ctx.Employees.FindAsync(_editId);
            if (emp == null) return;
            _txtName.Text = emp.FullNameAr;
            _txtUser.Text = emp.Username;
            _cmbRole.SelectedIndex = (int)emp.Role;
            _chkActive.Checked = emp.IsActive;
        }

        private async void BtnSave_Click(object? s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text) || string.IsNullOrWhiteSpace(_txtUser.Text))
            {
                MessageBox.Show("الاسم واسم المستخدم مطلوبان", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var ctx = new AlFaridaDbContext();
            Employee emp;
            if (_editId == 0)
            {
                if (await ctx.Employees.AnyAsync(x => x.Username == _txtUser.Text.Trim()))
                {
                    MessageBox.Show("اسم المستخدم مستخدم بالفعل", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                emp = new Employee();
                ctx.Employees.Add(emp);
            }
            else
            {
                emp = await ctx.Employees.FindAsync(_editId) ?? new Employee();
                ctx.Employees.Update(emp);
            }
            emp.FullNameAr = _txtName.Text.Trim();
            emp.Username = _txtUser.Text.Trim();
            emp.Role = (UserRole)_cmbRole.SelectedIndex;
            emp.IsActive = _chkActive.Checked;
            if (!string.IsNullOrEmpty(_txtPass.Text))
                emp.PasswordHash = BCrypt.Net.BCrypt.HashPassword(_txtPass.Text);
            await ctx.SaveChangesAsync();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
