using System;
using System.Drawing;
using System.Windows.Forms;
using AlFarida.BLL.Services;
using AlFarida.BLL.Validators;
using AlFarida.Core.Models;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Customers
{
    /// <summary>
    /// Customer Add/Edit dialog. id == 0 means "new", otherwise edit.
    /// </summary>
    public partial class CustomerProfileForm : Form
    {
        private readonly CustomerService _svc = new();
        private readonly int _editId;

        private TextBox _txtName = new();
        private TextBox _txtPhone = new();
        private TextBox _txtAddress = new();
        private TextBox _txtDebt = new();
        private Customer? _customer;

        public CustomerProfileForm(int id)
        {
            _editId = id;
            InitializeComponent();
            Text = id == 0 ? "إضافة عميل جديد" : "تعديل بيانات العميل";
            Size = new Size(520, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            BuildUI();
            if (id > 0) _ = LoadExistingAsync();
        }

        private void BuildUI()
        {
            const int headerHeight = 70;
            // Use explicit bounds so the fill area cannot slide underneath
            // the fixed title band and clip the first customer field.
            var header = new Panel
            {
                Left = 0,
                Top = 0,
                Width = ClientSize.Width,
                Height = headerHeight,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.Primary
            };
            header.Controls.Add(new Label
            {
                Text = _editId == 0 ? "👤  إضافة عميل جديد" : "✏  تعديل بيانات العميل",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontHeading,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes,
                Padding = new Padding(AppTheme.LargePadding, 0, AppTheme.LargePadding, 0)
            });
            // ── Body card ─────────────────────────────────────────────
            var body = new CardPanel
            {
                Left = 0,
                Top = headerHeight,
                Width = ClientSize.Width,
                Height = ClientSize.Height - headerHeight,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Padding = new Padding(AppTheme.LargePadding),
                AutoScroll = true
            };
            int y = 24;

            void Row(string label, TextBox txt, string placeholder = "", bool numeric = false)
            {
                body.Controls.Add(new Label
                {
                    Text = label,
                    Left = 24, Top = y, Width = 440, Height = 22,
                    TextAlign = ContentAlignment.MiddleRight,
                    RightToLeft = RightToLeft.Yes,
                    Font = AppTheme.FontBody,
                    ForeColor = AppTheme.TextSecondary,
                    BackColor = Color.Transparent
                });
                txt.Left = 24;
                txt.Top = y + 24;
                txt.Width = 440;
                txt.Height = AppTheme.InputHeight;
                txt.Font = AppTheme.FontBody;
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.BackColor = AppTheme.Surface;
                txt.ForeColor = AppTheme.TextPrimary;
                txt.RightToLeft = RightToLeft.Yes;
                if (numeric)
                {
                    txt.TextAlign = HorizontalAlignment.Right;
                }
                if (!string.IsNullOrEmpty(placeholder)) txt.PlaceholderText = placeholder;
                body.Controls.Add(txt);
                y += 70;
            }

            Row("الاسم الكامل", _txtName, "اسم العميل بالعربي");
            Row("رقم الهاتف", _txtPhone, "01XXXXXXXXX");
            Row("العنوان", _txtAddress, "العنوان (اختياري)");
            Row("الدين الافتتاحي", _txtDebt, "0.00", numeric: true);
            if (_editId > 0) _txtDebt.Enabled = false;

            var btnSave = new Button
            {
                Text = _editId == 0 ? "＋  إضافة العميل" : "✓  حفظ التعديلات",
                Left = 24, Top = y,
                Width = 220, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnSave, true);
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text = "إلغاء",
                Left = 258, Top = y,
                Width = 206, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleSecondaryButton(btnCancel, AppTheme.TextSecondary);
            btnCancel.Click += (s, e) => Close();

            body.Controls.Add(btnSave);
            body.Controls.Add(btnCancel);

            Controls.Add(body);
            Controls.Add(header);
            header.BringToFront();
            ClientSizeChanged += (_, _) =>
            {
                header.SetBounds(0, 0, ClientSize.Width, headerHeight);
                body.SetBounds(0, headerHeight, ClientSize.Width, Math.Max(0, ClientSize.Height - headerHeight));
            };
        }

        private async System.Threading.Tasks.Task LoadExistingAsync()
        {
            _customer = await _svc.GetByIdAsync(_editId);
            if (_customer == null) return;
            _txtName.Text = _customer.FullNameAr;
            _txtPhone.Text = _customer.PhoneNumber;
            _txtAddress.Text = _customer.Address ?? "";
            _txtDebt.Text = _customer.TotalDebt.ToString("N2");
        }

        private async void BtnSave_Click(object? s, EventArgs e)
        {
            var c = _customer ?? new Customer();
            c.FullNameAr = _txtName.Text.Trim();
            c.PhoneNumber = _txtPhone.Text.Trim();
            c.Address = _txtAddress.Text.Trim();
            if (_editId == 0)
            {
                decimal.TryParse(_txtDebt.Text, out decimal debt);
                c.TotalDebt = debt;
            }

            var (ok, msg) = CustomerValidator.Validate(c);
            if (!ok)
            {
                MessageBox.Show(msg, "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_editId == 0) await _svc.AddAsync(c);
                else await _svc.UpdateAsync(c);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
