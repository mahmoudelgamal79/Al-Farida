using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Services;
using AlFarida.BLL.Validators;
using AlFarida.Core.Models;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Customers
{
    public partial class CustomersForm : UserControl
    {
        private readonly CustomerService _svc = new();
        private DataGridView _dgv = new();
        private TextBox _txtSearch = new();
        private Label _lblTotal = new(), _lblDebt = new();
        private Label _lblSummary = new();

        public CustomersForm()
        {
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            DoubleBuffered = true;
            BuildUI();
            _ = LoadAsync();
        }

        private void BuildUI()
        {
            // ── Page header ─────────────────────────────────────────────
            var header = AppTheme.CreatePageHeader("◆  إدارة العملاء", "إدارة بيانات العملاء وسداد الديون");

            // ── Summary bar ─────────────────────────────────────────────
            var summaryBar = new Panel
            {
                Height = 48,
                Dock = DockStyle.Top,
                BackColor = AppTheme.SurfaceAlt,
                Padding = new Padding(AppTheme.LargePadding, 0, AppTheme.LargePadding, 0)
            };
            _lblTotal = new Label
            {
                Text = "إجمالي العملاء: 0",
                Dock = DockStyle.Right,
                Width = 180,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = AppTheme.FontBodyBold,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            };
            _lblDebt = new Label
            {
                Text = "إجمالي الديون: 0.00 ج",
                Dock = DockStyle.Right,
                Width = 220,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = AppTheme.FontSubhead,
                ForeColor = AppTheme.Danger,
                BackColor = Color.Transparent
            };
            summaryBar.Controls.AddRange(new Control[] { _lblDebt, _lblTotal });

            // ── Toolbar ──────────────────────────────────────────────────
            var toolbar = AppTheme.CreateToolbar();

            var btnAdd = new Button
            {
                Text = "＋  عميل جديد",
                Width = 170,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(3, 1, 3, 1)
            };
            AppTheme.StyleButton(btnAdd, true);
            btnAdd.Click += (s, e) =>
            {
                using var f = new CustomerProfileForm(0);
                f.ShowDialog();
                _ = LoadAsync();
            };

            var btnDebt = new Button
            {
                Text = "⚠  الديون فقط",
                Width = 140,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(3, 1, 3, 1)
            };
            AppTheme.StyleSecondaryButton(btnDebt, AppTheme.Warning);
            btnDebt.Width = 140;
            btnDebt.Height = 38;
            btnDebt.Click += async (s, e) =>
            {
                var list = await _svc.GetWithDebtAsync();
                PopulateGrid(list);
            };

            var btnAll = new Button
            {
                Text = "الكل",
                Width = 76,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(3, 1, 3, 1)
            };
            AppTheme.StyleSecondaryButton(btnAll, AppTheme.TextSecondary);
            btnAll.Width = 76;
            btnAll.Height = 38;
            btnAll.Click += async (s, e) =>
            {
                var list = await _svc.GetAllAsync();
                PopulateGrid(list);
            };

            var lblSearch = new Label
            {
                Text = "🔍",
                Width = 30,
                Height = 38,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11f),
                ForeColor = AppTheme.TextMuted,
                BackColor = Color.Transparent,
                Margin = new Padding(3, 1, 3, 1)
            };
            _txtSearch = new TextBox
            {
                Width = 280,
                Height = AppTheme.InputHeight,
                AutoSize = false,
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                PlaceholderText = "بحث بالاسم أو الهاتف...",
                Margin = new Padding(3, 1, 3, 1)
            };
            _txtSearch.TextChanged += (s, e) => Filter(_txtSearch.Text);

            var searchGroup = AppTheme.CreateToolbarGroup(326, DockStyle.Right);
            searchGroup.Controls.AddRange(new Control[] { lblSearch, _txtSearch });
            var actionGroup = AppTheme.CreateToolbarGroup(420, DockStyle.Left);
            actionGroup.Controls.AddRange(new Control[] { btnAdd, btnDebt, btnAll });
            toolbar.Controls.Add(actionGroup);
            toolbar.Controls.Add(searchGroup);

            // ── Grid card ──────────────────────────────────────────────
            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "ID",    Visible = false },
                new DataGridViewTextBoxColumn { Name = "Name",  HeaderText = "الاسم",          FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Phone", HeaderText = "الهاتف",         Width = 140 },
                new DataGridViewTextBoxColumn { Name = "Addr",  HeaderText = "العنوان",         FillWeight = 180 },
                new DataGridViewTextBoxColumn { Name = "Debt",  HeaderText = "الدين",          Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Since", HeaderText = "تاريخ التسجيل",  Width = 130 },
                new DataGridViewButtonColumn  { Name = "Pay",   HeaderText = "سداد", Width = 80,  Text = "💳", UseColumnTextForButtonValue = true },
                new DataGridViewButtonColumn  { Name = "Edit",  HeaderText = "",     Width = 60,  Text = "✏",  UseColumnTextForButtonValue = true },
                new DataGridViewButtonColumn  { Name = "Del",   HeaderText = "",     Width = 60,  Text = "🗑", UseColumnTextForButtonValue = true },
            });
            _dgv.CellFormatting += (s, e) =>
            {
                if (_dgv.Columns[e.ColumnIndex].Name == "Debt" && e.RowIndex >= 0)
                {
                    if (decimal.TryParse(e.Value?.ToString()?.Replace(" ج", "").Replace(",", ""), out decimal d) && d > 0)
                        AppTheme.SetCellForeColor(e, AppTheme.Danger);
                }
            };
            _dgv.CellClick += Dgv_CellClick;

            _lblSummary = new Label
            {
                Height = AppTheme.StatusBarHeight,
                Dock = DockStyle.Bottom,
                BackColor = AppTheme.Primary,
                ForeColor = AppTheme.AccentMuted,
                Font = AppTheme.FontSmall,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(AppTheme.LargePadding, 0, AppTheme.LargePadding, 0),
                Text = "انقر على عميل لعرض تفاصيله  |  اضغط 💳 لتسجيل دفعة"
            };
            gridCard.Controls.Add(_dgv);
            gridCard.Controls.Add(_lblSummary);

            Controls.Add(gridCard);
            Controls.Add(toolbar);
            Controls.Add(summaryBar);
            Controls.Add(header);
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            try
            {
                var list = await _svc.GetAllAsync();
                PopulateGrid(list);
                _lblTotal.Text = $"إجمالي العملاء: {list.Count}";
                decimal totalDebt = list.Sum(c => c.TotalDebt);
                _lblDebt.Text = $"إجمالي الديون: {totalDebt:N2} ج";
            }
            catch { }
        }

        private void PopulateGrid(System.Collections.Generic.List<Customer> list)
        {
            _dgv.Rows.Clear();
            foreach (var c in list)
                _dgv.Rows.Add(c.CustomerID, c.FullNameAr, c.PhoneNumber,
                    c.Address ?? "—",
                    c.TotalDebt > 0 ? c.TotalDebt.ToString("N2") + " ج" : "—",
                    c.CreatedAt.ToString("yyyy/MM/dd"),
                    "💳", "✏", "🗑");
        }

        private void Filter(string q)
        {
            foreach (DataGridViewRow r in _dgv.Rows)
                r.Visible = string.IsNullOrEmpty(q) ||
                    (r.Cells["Name"].Value?.ToString() ?? "").Contains(q) ||
                    (r.Cells["Phone"].Value?.ToString() ?? "").Contains(q);
        }

        private async void Dgv_CellClick(object? s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = (int)(_dgv.Rows[e.RowIndex].Cells["ID"].Value ?? 0);
            string name = _dgv.Rows[e.RowIndex].Cells["Name"].Value?.ToString() ?? "";
            if (e.ColumnIndex == _dgv.Columns["Pay"].Index)
            {
                using var f = new CustomerPaymentsForm(id, name);
                f.ShowDialog();
                _ = LoadAsync();
            }
            else if (e.ColumnIndex == _dgv.Columns["Edit"].Index)
            {
                using var f = new CustomerProfileForm(id);
                f.ShowDialog();
                _ = LoadAsync();
            }
            else if (e.ColumnIndex == _dgv.Columns["Del"].Index)
            {
                if (MessageBox.Show($"حذف العميل: {name}؟", "تأكيد",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        await _svc.DeleteAsync(id);
                        _ = LoadAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }

    /// <summary>Customer Payments (Sada) Dialog — modal form.</summary>
    public class CustomerPaymentsForm : Form
    {
        private readonly CustomerService _svc;
        private readonly int _customerId;
        private readonly string _customerName;
        private TextBox _txtAmount = new();

        public CustomerPaymentsForm(int customerId, string name)
        {
            _svc = new CustomerService();
            _customerId = customerId;
            _customerName = name;

            Text = $"تسجيل دفعة  –  {name}";
            Size = new Size(440, 360);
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
                Text = "💳  تسجيل سداد دين",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontSubhead,
                ForeColor = Color.White,
                BackColor = Color.Transparent
            });

            var body = new CardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(AppTheme.CardPadding)
            };
            int y = 14;
            body.Controls.Add(new Label
            {
                Text = $"تسجيل سداد دين للعميل:\n{name}",
                Left = 20, Top = y, Width = 380, Height = 48,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                Font = AppTheme.FontSubhead,
                ForeColor = AppTheme.TextPrimary,
                BackColor = Color.Transparent
            });
            y += 60;
            body.Controls.Add(new Label
            {
                Text = "المبلغ المدفوع (جنيه)",
                Left = 20, Top = y, Width = 380, Height = 22,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            });
            y += 26;
            _txtAmount = new TextBox
            {
                Left = 20, Top = y, Width = 380, Height = AppTheme.InputHeight,
                Text = "0",
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                RightToLeft = RightToLeft.Yes,
                TextAlign = HorizontalAlignment.Right
            };
            AppTheme.StyleTextBox(_txtAmount);
            body.Controls.Add(_txtAmount);
            y += 56;

            var btnSave = new Button
            {
                Text = "✓  تسجيل الدفعة",
                Left = 20, Top = y, Width = 200, Height = 44,
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Success,
                ForeColor = Color.White,
                Font = AppTheme.FontSubhead,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            AppTheme.StyleButton(btnSave, true);
            btnSave.BackColor = AppTheme.Success;
            btnSave.Click += async (s, e) =>
            {
                if (!decimal.TryParse(_txtAmount.Text, out decimal amt) || amt <= 0)
                {
                    MessageBox.Show("أدخل مبلغاً صحيحاً", "تحقق",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    await _svc.RecordPaymentAsync(_customerId, amt);
                    MessageBox.Show("✓  تم تسجيل الدفعة بنجاح", "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            var btnCancel = new Button
            {
                Text = "إلغاء",
                Left = 240, Top = y, Width = 160, Height = 44,
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.SurfaceAlt,
                ForeColor = AppTheme.TextPrimary,
                Font = AppTheme.FontBody,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderColor = AppTheme.Border;
            btnCancel.Click += (s, e) => Close();

            body.Controls.Add(btnSave);
            body.Controls.Add(btnCancel);

            Controls.Add(body);
            Controls.Add(header);
        }
    }
}
