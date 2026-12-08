using AlFarida.BLL.Services;
using AlFarida.BLL.Validators;
using AlFarida.Core.Models;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;

namespace AlFarida.UI.Forms.Products
{
    public partial class AddProductForm : Form
    {
        private readonly ProductService _svc = new();
        private readonly int _editId;
        private Product? _product;

        private TextBox _txtBarcode = new();
        private TextBox _txtName = new();
        private TextBox _txtCost = new();
        private TextBox _txtPrice = new();
        private TextBox _txtStock = new();
        private TextBox _txtMinStock = new();
        private TextBox _txtUnit = new();
        private ComboBox _cmbCategory = new();
        private ComboBox _cmbSupplier = new();

        public AddProductForm(int editId = 0)
        {
            _editId = editId;
            InitializeComponent();
            Text = editId == 0 ? "إضافة منتج جديد" : "تعديل بيانات المنتج";
            Size = new Size(560, 820);
            MinimumSize = new Size(560, 720);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            BuildUI();
            _ = LoadCategoriesAsync();
            if (editId > 0) _ = LoadExistingAsync();
        }

        private void BuildUI()
        {
            const int headerHeight = 70;
            // Position the header and body explicitly. Nested docking was allowing
            // the first input row to remain underneath the title band.
            var header = new Panel
            {
                Left = 0,
                Top = 0,
                Width = ClientSize.Width,
                Height = headerHeight,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Margin = Padding.Empty,
                BackColor = AppTheme.Primary
            };
            header.Controls.Add(new Label
            {
                Text = _editId == 0 ? "📦  إضافة منتج جديد" : "✏  تعديل بيانات المنتج",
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
                Margin = Padding.Empty,
                Padding = new Padding(AppTheme.DefaultPadding),
                AutoScroll = true
            };
            int y = 24;

            void Row(string label, TextBox txt, string placeholder = "", bool numeric = false)
            {
                body.Controls.Add(new Label
                {
                    Text = label,
                    Left = 24, Top = y, Width = 460, Height = 22,
                    TextAlign = ContentAlignment.MiddleRight,
                    RightToLeft = RightToLeft.Yes,
                    Font = AppTheme.FontBody,
                    ForeColor = AppTheme.TextSecondary,
                    BackColor = Color.Transparent
                });
                txt.Left = 24;
                txt.Top = y + 24;
                txt.Width = 460;
                txt.Height = AppTheme.InputHeight;
                txt.Font = AppTheme.FontBody;
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.BackColor = AppTheme.Surface;
                txt.ForeColor = AppTheme.TextPrimary;
                txt.RightToLeft = RightToLeft.Yes;
                if (numeric) txt.TextAlign = HorizontalAlignment.Right;
                if (!string.IsNullOrEmpty(placeholder)) txt.PlaceholderText = placeholder;
                body.Controls.Add(txt);
                y += 66;
            }
            void ComboRow(string label, ComboBox cmb)
            {
                body.Controls.Add(new Label
                {
                    Text = label,
                    Left = 24, Top = y, Width = 460, Height = 22,
                    TextAlign = ContentAlignment.MiddleRight,
                    RightToLeft = RightToLeft.Yes,
                    Font = AppTheme.FontBody,
                    ForeColor = AppTheme.TextSecondary,
                    BackColor = Color.Transparent
                });
                cmb.Left = 24;
                cmb.Top = y + 24;
                cmb.Width = 460;
                cmb.Height = AppTheme.InputHeight;
                cmb.Font = AppTheme.FontBody;
                cmb.BackColor = AppTheme.Surface;
                cmb.ForeColor = AppTheme.TextPrimary;
                cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                cmb.FlatStyle = FlatStyle.Flat;
                body.Controls.Add(cmb);
                y += 66;
            }

            Row("الباركود", _txtBarcode, "مثال: 6223001234567");
            Row("اسم المنتج", _txtName, "اسم المنتج بالعربي");
            ComboRow("التصنيف", _cmbCategory);
            ComboRow("المورّد", _cmbSupplier);
            Row("سعر التكلفة (جنيه)", _txtCost, "0.00", numeric: true);
            Row("سعر البيع (جنيه)", _txtPrice, "0.00", numeric: true);
            Row("الكمية الحالية", _txtStock, "0", numeric: true);
            Row("الحد الأدنى للمخزون", _txtMinStock, "5", numeric: true);
            Row("الوحدة", _txtUnit, "مثال: قطعة / كيلو");

            // Spacer
            y += 8;

            var btnSave = new Button
            {
                Text = _editId == 0 ? "＋  إضافة المنتج" : "✓  حفظ التعديلات",
                Left = 24, Top = y, Width = 220, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnSave, true);
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text = "إلغاء",
                Left = 258, Top = y, Width = 226, Height = 44,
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

        private async System.Threading.Tasks.Task LoadCategoriesAsync()
        {
            try
            {
                using var ctx = new AlFarida.DAL.Context.AlFaridaDbContext();
                var cats = await ctx.Categories.ToListAsync();
                _cmbCategory.Items.Clear();
                _cmbCategory.Items.Add("— بدون تصنيف —");
                foreach (var c in cats)
                    _cmbCategory.Items.Add(new ComboItem(c.CategoryID, c.NameAr));
                if (_cmbCategory.Items.Count > 0) _cmbCategory.SelectedIndex = 0;

                var sups = await ctx.Suppliers.ToListAsync();
                _cmbSupplier.Items.Clear();
                _cmbSupplier.Items.Add("— بدون مورّد —");
                foreach (var s in sups)
                    _cmbSupplier.Items.Add(new ComboItem(s.SupplierID, s.NameAr));
                if (_cmbSupplier.Items.Count > 0) _cmbSupplier.SelectedIndex = 0;
            }
            catch { /* DB unreachable */ }
        }

        private async System.Threading.Tasks.Task LoadExistingAsync()
        {
            var list = await _svc.GetAllProductsAsync();
            _product = list.Find(p => p.ProductID == _editId);
            if (_product == null) return;
            _txtBarcode.Text = _product.Barcode;
            _txtName.Text = _product.NameAr;
            _txtCost.Text = _product.CostPrice.ToString("N2");
            _txtPrice.Text = _product.SalePrice.ToString("N2");
            _txtStock.Text = _product.CurrentStock.ToString();
            _txtMinStock.Text = _product.MinStockLevel.ToString();
            _txtUnit.Text = _product.Unit ?? "";
            if (_product.CategoryID.HasValue)
            {
                for (int i = 1; i < _cmbCategory.Items.Count; i++)
                    if (_cmbCategory.Items[i] is ComboItem ci && ci.ID == _product.CategoryID.Value)
                    { _cmbCategory.SelectedIndex = i; break; }
            }
            if (_product.SupplierID.HasValue)
            {
                for (int i = 1; i < _cmbSupplier.Items.Count; i++)
                    if (_cmbSupplier.Items[i] is ComboItem ci && ci.ID == _product.SupplierID.Value)
                    { _cmbSupplier.SelectedIndex = i; break; }
            }
        }

        private async void BtnSave_Click(object? s, EventArgs e)
        {
            var p = _product ?? new Product();
            p.Barcode = _txtBarcode.Text.Trim();
            p.NameAr = _txtName.Text.Trim();
            p.Unit = _txtUnit.Text.Trim();
            decimal.TryParse(_txtCost.Text, out decimal cost); p.CostPrice = cost;
            decimal.TryParse(_txtPrice.Text, out decimal price); p.SalePrice = price;
            int.TryParse(_txtStock.Text, out int stock); p.CurrentStock = stock;
            int.TryParse(_txtMinStock.Text, out int minStock); p.MinStockLevel = minStock;

            if (_cmbCategory.SelectedIndex > 0 && _cmbCategory.SelectedItem is ComboItem cat)
                p.CategoryID = cat.ID;
            if (_cmbSupplier.SelectedIndex > 0 && _cmbSupplier.SelectedItem is ComboItem sup)
                p.SupplierID = sup.ID;

            var (ok, msg) = ProductValidator.Validate(p);
            if (!ok) { MessageBox.Show(msg, "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                if (_editId == 0) await _svc.AddProductAsync(p);
                else await _svc.UpdateProductAsync(p);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class ComboItem
        {
            public int ID { get; }
            public string Name { get; }
            public ComboItem(int id, string name) { ID = id; Name = name; }
            public override string ToString() => Name;
        }
    }
}
