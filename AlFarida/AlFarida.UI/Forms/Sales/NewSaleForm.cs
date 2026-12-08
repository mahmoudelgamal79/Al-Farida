using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Managers;
using AlFarida.BLL.Helpers;
using AlFarida.BLL.Services;
using AlFarida.BLL.Validators;
using AlFarida.Core.Enums;
using AlFarida.Core.Models;
using AlFarida.UI.Controls;
using AlFarida.UI.Forms;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Sales
{
    public partial class NewSaleForm : BaseContentForm
    {
        private readonly ProductService _products = new();
        private readonly SalesService _sales = new();
        private readonly InvoiceService _invoices = new();
        private readonly CustomerService _customers = new();

        private readonly List<SaleItem> _cart = new();
        private List<Product> _productSuggestions = new();

        private TextBox _txtBarcode = new();
        private DataGridView _dgvCart = new();
        private Label _lblSubtotal = new();
        private Label _lblDiscount = new();
        private Label _lblTotal = new();
        private TextBox _txtDiscount = new();
        private TextBox _txtPaid = new();
        private Label _lblChange = new();
        private ComboBox _cmbPayment = new();
        private ComboBox _cmbCustomer = new();
        private Label _lblCartSummary = new();

        private decimal _discountAmount = 0;

        public NewSaleForm()
        {
            SetTitle("◆  نقطة البيع  –  فاتورة جديدة");
            SetSubtitle("أدخل الباركود أو اسم المنتج لإضافته إلى الفاتورة");
            BuildPOS();
            _ = LoadCustomersAsync();
            _ = LoadProductSuggestionsAsync();
        }

        private async System.Threading.Tasks.Task LoadProductSuggestionsAsync()
        {
            try
            {
                _productSuggestions = await _products.GetAllProductsAsync();
                var names = new AutoCompleteStringCollection();
                names.AddRange(_productSuggestions.Select(p => p.NameAr)
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Distinct(StringComparer.CurrentCultureIgnoreCase).ToArray());
                if (!_txtBarcode.IsDisposed)
                    _txtBarcode.AutoCompleteCustomSource = names;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Product suggestions failed: {ex.Message}");
            }
        }

        private void BuildPOS()
        {
            // ── Two-column layout ───────────────────────────────────
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

            // ── LEFT: barcode search + cart grid ─────────────────────
            var leftPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, AppTheme.CardGap / 2, 0),
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty
            };
            leftPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Search box (top, 56px tall)
            var barcodePanel = new CardPanel
            {
                Height = 72,
                Dock = DockStyle.Top,
                Padding = new Padding(AppTheme.CardPadding, 8, AppTheme.CardPadding, 8),
                Margin = new Padding(0, 0, 0, AppTheme.CardGap / 2)
            };
            _txtBarcode = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = AppTheme.FontSubhead,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                RightToLeft = RightToLeft.Yes,
                PlaceholderText = "🔍  أدخل الباركود أو اسم المنتج ثم اضغط Enter...",
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.CustomSource,
                AutoCompleteCustomSource = new AutoCompleteStringCollection()
            };
            _txtBarcode.KeyDown += TxtBarcode_KeyDown;
            barcodePanel.Controls.Add(_txtBarcode);

            // Cart grid card (fills the rest)
            var cartCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0)
            };
            _dgvCart = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgvCart);
            _dgvCart.AllowUserToDeleteRows = false;
            _dgvCart.AllowUserToAddRows = false;
            _dgvCart.EditMode = DataGridViewEditMode.EditOnEnter;
            SetupCartColumns();

            _lblCartSummary = new Label
            {
                Height = AppTheme.StatusBarHeight,
                Dock = DockStyle.Bottom,
                BackColor = AppTheme.Primary,
                ForeColor = AppTheme.AccentMuted,
                Font = AppTheme.FontSmall,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(AppTheme.LargePadding, 0, AppTheme.LargePadding, 0),
                Text = "الفاتورة فارغة  |  اضغط F2 للتفقيس  |  F3 منتج جديد  |  F4 إتمام الفاتورة"
            };

            cartCard.Controls.Add(_dgvCart);
            cartCard.Controls.Add(_lblCartSummary);
            leftPanel.Controls.Add(barcodePanel, 0, 0);
            leftPanel.Controls.Add(cartCard, 0, 1);

            // ── RIGHT: checkout card ─────────────────────────────────
            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(AppTheme.CardGap / 2, 0, 0, 0)
            };

            var checkoutCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(AppTheme.CardPadding)
            };
            var innerLayout = new Panel { Dock = DockStyle.Fill };
            int y = 8;

            void AddFieldLabel(string text)
            {
                innerLayout.Controls.Add(new Label
                {
                    Text = text,
                    Left = 0, Top = y, Width = Math.Max(0, innerLayout.Width - 16), Height = 22,
                    TextAlign = ContentAlignment.MiddleRight,
                    RightToLeft = RightToLeft.Yes,
                    Font = AppTheme.FontBody,
                    ForeColor = AppTheme.TextSecondary,
                    BackColor = Color.Transparent
                });
                y += 24;
            }
            void AddInput(TextBox txt, string placeholder = "")
            {
                txt.Left = 0;
                txt.Top = y;
                txt.Width = Math.Max(0, innerLayout.Width - 16);
                txt.Height = AppTheme.InputHeight;
                txt.Font = AppTheme.FontBody;
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.BackColor = AppTheme.Surface;
                txt.ForeColor = AppTheme.TextPrimary;
                txt.RightToLeft = RightToLeft.Yes;
                txt.TextAlign = HorizontalAlignment.Right;
                if (!string.IsNullOrEmpty(placeholder)) txt.PlaceholderText = placeholder;
                innerLayout.Controls.Add(txt);
                y += AppTheme.InputHeight + 6;
            }

            // Customer
            AddFieldLabel("العميل");
            _cmbCustomer = new ComboBox
            {
                Left = 0, Top = y, Width = Math.Max(0, innerLayout.Width - 16),
                Height = AppTheme.InputHeight,
                Font = AppTheme.FontBody,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                RightToLeft = RightToLeft.Yes,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            innerLayout.Controls.Add(_cmbCustomer);
            y += AppTheme.InputHeight + 12;

            // Payment method
            AddFieldLabel("طريقة الدفع");
            _cmbPayment = new ComboBox
            {
                Left = 0, Top = y, Width = Math.Max(0, innerLayout.Width - 16),
                Height = AppTheme.InputHeight,
                Font = AppTheme.FontBody,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                RightToLeft = RightToLeft.Yes,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            _cmbPayment.Items.AddRange(new[] { "كاش", "بطاقة", "تحويل بنكي", "فودافون كاش" });
            _cmbPayment.SelectedIndex = 0;
            innerLayout.Controls.Add(_cmbPayment);
            y += AppTheme.InputHeight + 12;

            // Discount
            AddFieldLabel("الخصم (جنيه)");
            AddInput(_txtDiscount, "0");
            _txtDiscount.Text = "0";
            _txtDiscount.TextChanged += RecalcTotals;

            // Separator
            var sep = new Panel
            {
                Left = 0, Top = y, Width = Math.Max(0, innerLayout.Width - 16), Height = 1,
                BackColor = AppTheme.Border
            };
            innerLayout.Controls.Add(sep);
            y += 16;

            // Totals
            _lblSubtotal = AddTotalRow(innerLayout, "الإجمالي قبل الخصم:", ref y);
            _lblDiscount = AddTotalRow(innerLayout, "الخصم:", ref y, AppTheme.Danger);
            _lblTotal = AddTotalRow(innerLayout, "الإجمالي:", ref y, AppTheme.Primary, true);

            // Second separator
            var sep2 = new Panel
            {
                Left = 0, Top = y, Width = Math.Max(0, innerLayout.Width - 16), Height = 1,
                BackColor = AppTheme.Border
            };
            innerLayout.Controls.Add(sep2);
            y += 16;

            // Paid
            AddFieldLabel("المبلغ المدفوع");
            AddInput(_txtPaid, "0");
            _txtPaid.Text = "0";
            _txtPaid.TextChanged += RecalcChange;

            // Change label
            _lblChange = new Label
            {
                Left = 0, Top = y, Width = Math.Max(0, innerLayout.Width - 16), Height = 28,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                Font = AppTheme.FontSubhead,
                ForeColor = AppTheme.Success,
                BackColor = Color.Transparent
            };
            innerLayout.Controls.Add(_lblChange);
            y += 36;

            // Checkout button
            var btnCheckout = new Button
            {
                Text = "◆  إتمام الفاتورة",
                Left = 0, Top = y,
                Width = Math.Max(0, innerLayout.Width - 16), Height = 48,
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Click += BtnCheckout_Click;
            innerLayout.Controls.Add(btnCheckout);
            y += 56;

            // Clear button
            var btnClear = new Button
            {
                Text = "مسح الفاتورة",
                Left = 0, Top = y,
                Width = Math.Max(0, innerLayout.Width - 16), Height = 36,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleSecondaryButton(btnClear, AppTheme.Danger);
            btnClear.Click += (s, e) => ClearCart();
            innerLayout.Controls.Add(btnClear);

            // Make innerLayout resize-aware
            innerLayout.Resize += (s, e) =>
            {
                int contentWidth = Math.Max(0, innerLayout.ClientSize.Width - 16);
                foreach (Control c in innerLayout.Controls)
                {
                    if (c.Tag as string == "TotalLabel")
                        c.Width = Math.Min(160, Math.Max(100, (int)(contentWidth * 0.55)));
                    else if (c.Tag as string == "TotalValue")
                    {
                        c.Left = Math.Min(168, Math.Max(108, (int)(contentWidth * 0.55)) + 8);
                        c.Width = Math.Max(0, contentWidth - c.Left);
                    }
                    else if (c is TextBox t && t != _txtBarcode) t.Width = contentWidth;
                    else if (c is ComboBox cb) cb.Width = contentWidth;
                    else if (c is Button b) b.Width = contentWidth;
                    else if (c is Label l) l.Width = contentWidth;
                    else if (c is Panel p) p.Width = contentWidth;
                }
            };

            checkoutCard.Controls.Add(innerLayout);
            rightPanel.Controls.Add(checkoutCard);

            layout.Controls.Add(leftPanel, 0, 0);
            layout.Controls.Add(rightPanel, 1, 0);
            _contentArea.Controls.Add(layout);
        }

        private void SetupCartColumns()
        {
            _dgvCart.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "ProductID", Visible = false },
                new DataGridViewTextBoxColumn { Name = "Barcode",   HeaderText = "باركود",   Width = 120 },
                new DataGridViewTextBoxColumn { Name = "NameAr",    HeaderText = "المنتج",   FillWeight = 220 },
                new DataGridViewTextBoxColumn { Name = "UnitPrice", HeaderText = "السعر",   Width = 90 },
                new DataGridViewTextBoxColumn { Name = "Quantity",  HeaderText = "الكمية",  Width = 80 },
                new DataGridViewTextBoxColumn { Name = "Total",    HeaderText = "الإجمالي", Width = 100 },
                new DataGridViewButtonColumn  { Name = "Remove",    HeaderText = "",         Width = 50,
                    Text = "✕", UseColumnTextForButtonValue = true }
            });

            _dgvCart.CellClick += (s, e) =>
            {
                if (e.ColumnIndex == _dgvCart.Columns["Remove"].Index && e.RowIndex >= 0)
                {
                    _cart.RemoveAt(e.RowIndex);
                    RefreshCartGrid();
                }
            };
            _dgvCart.CellEndEdit += (s, e) =>
            {
                if (e.ColumnIndex == _dgvCart.Columns["Quantity"].Index && e.RowIndex >= 0)
                {
                    if (int.TryParse(_dgvCart.Rows[e.RowIndex].Cells["Quantity"].Value?.ToString(),
                                     out int qty) && qty > 0)
                    {
                        _cart[e.RowIndex].Quantity = qty;
                        _dgvCart.Rows[e.RowIndex].Cells["Total"].Value =
                            _cart[e.RowIndex].TotalPrice.ToString("N2");
                        RecalcTotals(null, EventArgs.Empty);
                    }
                    else
                    {
                        RefreshCartGrid();
                    }
                }
            };
        }

        private async void TxtBarcode_KeyDown(object? s, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            string entered = _txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(entered)) return;
            e.SuppressKeyPress = true;

            try
            {
                var product = await _products.GetByBarcodeAsync(entered);
                if (product == null)
                {
                    if (_productSuggestions.Count == 0)
                        _productSuggestions = await _products.GetAllProductsAsync();

                    var matches = _productSuggestions
                        .Where(p => string.Equals(p.NameAr.Trim(), entered, StringComparison.CurrentCultureIgnoreCase))
                        .ToList();
                    if (matches.Count == 0)
                        matches = _productSuggestions
                            .Where(p => p.NameAr.Contains(entered, StringComparison.CurrentCultureIgnoreCase))
                            .ToList();

                    if (matches.Count == 1)
                    {
                        product = matches[0];
                    }
                    else if (matches.Count > 1)
                    {
                        MessageBox.Show("يوجد أكثر من منتج بهذا الاسم. اختر الاسم الكامل من قائمة الاقتراحات ثم اضغط Enter.",
                            "اختر منتجًا", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _txtBarcode.SelectAll();
                        return;
                    }
                    else
                    {
                        MessageBox.Show($"لم يتم العثور على منتج يطابق: {entered}",
                            "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        _txtBarcode.SelectAll();
                        return;
                    }
                }

                var existing = _cart.FirstOrDefault(i => i.ProductID == product.ProductID);
                if (existing != null)
                {
                    existing.Quantity++;
                }
                else
                {
                    _cart.Add(new SaleItem
                    {
                        ProductID = product.ProductID,
                        ProductNameAr = product.NameAr,
                        Barcode = product.Barcode,
                        UnitPrice = product.SalePrice,
                        CostPrice = product.CostPrice,
                        Quantity = 1
                    });
                }
                _txtBarcode.Clear();
                RefreshCartGrid();
                _txtBarcode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshCartGrid()
        {
            _dgvCart.Rows.Clear();
            foreach (var item in _cart)
            {
                _dgvCart.Rows.Add(
                    item.ProductID,
                    item.Barcode,
                    item.ProductNameAr,
                    item.UnitPrice.ToString("N2"),
                    item.Quantity,
                    item.TotalPrice.ToString("N2"),
                    "✕"
                );
            }
            RecalcTotals(null, EventArgs.Empty);
        }

        private void RecalcTotals(object? s, EventArgs e)
        {
            decimal sub = _cart.Sum(i => i.TotalPrice);
            decimal.TryParse(_txtDiscount.Text, out _discountAmount);
            if (_discountAmount < 0) _discountAmount = 0;
            decimal total = sub - _discountAmount;

            _lblSubtotal.Text = sub.ToString("N2") + " ج";
            _lblDiscount.Text = _discountAmount.ToString("N2") + " ج";
            _lblTotal.Text = total.ToString("N2") + " ج";

            _lblCartSummary.Text = _cart.Count == 0
                ? "الفاتورة فارغة  |  اضغط F2 للتفقيس  |  F3 منتج جديد  |  F4 إتمام الفاتورة"
                : $"عدد الأصناف: {_cart.Count}  |  إجمالي الكمية: {_cart.Sum(i => i.Quantity)}  |  الإجمالي: {total:N2} ج";

            RecalcChange(null, EventArgs.Empty);
        }

        private void RecalcChange(object? s, EventArgs e)
        {
            decimal.TryParse(_txtPaid.Text, out decimal paid);
            decimal.TryParse(_lblTotal.Text.Replace(" ج", "").Replace(",", ""), out decimal total);
            decimal change = paid - total;
            _lblChange.ForeColor = change >= 0 ? AppTheme.Success : AppTheme.Danger;
            _lblChange.Text = change >= 0
                ? $"الباقي للعميل:  {change:N2} ج"
                : $"متبقٍ على العميل:  {Math.Abs(change):N2} ج";
        }

        private async void BtnCheckout_Click(object? s, EventArgs e)
        {
            decimal.TryParse(_txtPaid.Text, out decimal paid);
            decimal.TryParse(_txtDiscount.Text, out decimal discount);
            decimal total = _cart.Sum(i => i.TotalPrice) - discount;

            // Resolve customer
            int? customerId = null;
            if (_cmbCustomer.SelectedIndex > 0 &&
                _cmbCustomer.SelectedItem is ComboCustomer cc)
            {
                customerId = cc.ID;
            }

            var sale = new Sale
            {
                EmployeeID = SessionManager.CurrentUser?.EmployeeID ?? 0,
                CustomerID = customerId,
                Items = new List<SaleItem>(_cart),
                Discount = discount,
                PaidAmount = paid,
                PaymentMethod = (PaymentMethod)_cmbPayment.SelectedIndex,
                Status = paid >= total ? SaleStatus.Completed : SaleStatus.Pending
            };

            var (ok, msg) = SaleValidator.Validate(sale, _cart);
            if (!ok)
            {
                MessageBox.Show(msg, "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int id = await _sales.CreateSaleAsync(sale);
                var invoice = await _invoices.GetInvoiceDTOAsync(id);
                var printChoice = MessageBox.Show(
                    $"تم حفظ الفاتورة برقم: {sale.InvoiceNumber}\nهل تريد طباعة الفاتورة الآن؟",
                    "تم حفظ الفاتورة", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (printChoice == DialogResult.Yes && invoice != null)
                    PrinterHelper.PrintInvoice(invoice);
                ClearCart();
                _ = LoadCustomersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearCart()
        {
            _cart.Clear();
            _dgvCart.Rows.Clear();
            _txtDiscount.Text = "0";
            _txtPaid.Text = "0";
            RecalcTotals(null, EventArgs.Empty);
        }

        private async System.Threading.Tasks.Task LoadCustomersAsync()
        {
            try
            {
                var list = await _customers.GetAllAsync();
                _cmbCustomer.Items.Clear();
                _cmbCustomer.Items.Add("— بدون عميل —");
                foreach (var c in list)
                    _cmbCustomer.Items.Add(new ComboCustomer(c.CustomerID, c.FullNameAr));
                _cmbCustomer.SelectedIndex = 0;
            }
            catch { }
        }

        private static Label AddTotalRow(Panel p, string label, ref int y,
            Color? color = null, bool bold = false)
        {
            var lblName = new Label
            {
                Text = label,
                Left = 0, Top = y, Width = 160, Height = 28,
                Tag = "TotalLabel",
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            };
            var lblVal = new Label
            {
                Text = "0 ج",
                Left = 168, Top = y, Width = 130, Height = 28,
                Tag = "TotalValue",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = bold ? AppTheme.FontSubhead : AppTheme.FontBody,
                ForeColor = color ?? AppTheme.TextPrimary,
                BackColor = Color.Transparent
            };
            p.Controls.AddRange(new Control[] { lblName, lblVal });
            y += 30;
            return lblVal;
        }

        private sealed class ComboCustomer
        {
            public int ID { get; }
            public string Name { get; }
            public ComboCustomer(int id, string name) { ID = id; Name = name; }
            public override string ToString() => Name;
        }
    }
}
