using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Services;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Sales
{
    public partial class ReturnInvoiceForm : UserControl
    {
        private readonly SalesService _svc = new();
        private DataGridView _dgv = new();
        private TextBox _txtInvoice = new();
        private Label _lblInfo = new();
        private AlFarida.Core.Models.Sale? _sale;

        public ReturnInvoiceForm()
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
            var header = AppTheme.CreatePageHeader("◆  المرتجعات", "ابحث عن فاتورة واختر المنتجات المرتجعة");

            // ── Search bar ─────────────────────────────────────────────
            var searchCard = new CardPanel
            {
                Height = 78,
                Dock = DockStyle.Top,
                Padding = new Padding(AppTheme.CardPadding, 8, AppTheme.CardPadding, 8),
                Margin = new Padding(0, 0, 0, AppTheme.SectionGap)
            };
            _txtInvoice = new TextBox
            {
                Width = 360,
                Height = AppTheme.InputHeight,
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                RightToLeft = RightToLeft.Yes,
                PlaceholderText = "رقم الفاتورة (مثال: INV-2026-000001)",
                Margin = new Padding(4, 4, 4, 4)
            };
            var btnFind = new Button
            {
                Text = "🔍  بحث",
                Width = 120,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(4, 0, 4, 0)
            };
            AppTheme.StyleButton(btnFind, true);
            btnFind.Width = 120;
            btnFind.Height = 38;
            btnFind.Click += BtnFind_Click;
            _txtInvoice.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnFind_Click(null, EventArgs.Empty); };
            var searchGroup = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 510,
                Height = 46,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            searchGroup.Controls.AddRange(new Control[] { _txtInvoice, btnFind });
            var lblHint = new Label
            {
                Text = "أدخل رقم الفاتورة ثم اضغط بحث",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextMuted,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            searchCard.Controls.Add(lblHint);
            searchCard.Controls.Add(searchGroup);

            // ── Info bar ──────────────────────────────────────────────
            _lblInfo = new Label
            {
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = AppTheme.SurfaceAlt,
                ForeColor = AppTheme.TextSecondary,
                Font = AppTheme.FontBody,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(AppTheme.LargePadding, 0, AppTheme.LargePadding, 0),
                Visible = false,
                Margin = new Padding(0, 0, 0, AppTheme.CardGap / 2)
            };

            // ── Grid card ─────────────────────────────────────────────
            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.EditMode = DataGridViewEditMode.EditOnEnter;
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn  { Name = "SaleItemID", Visible = false },
                new DataGridViewCheckBoxColumn { Name = "Select",  HeaderText = "اختر",       Width = 50 },
                new DataGridViewTextBoxColumn  { Name = "Name",    HeaderText = "المنتج",       FillWeight = 200 },
                new DataGridViewTextBoxColumn  { Name = "Barcode", HeaderText = "باركود",       Width = 130 },
                new DataGridViewTextBoxColumn  { Name = "Qty",     HeaderText = "الكمية المباعة", Width = 100, ReadOnly = true },
                new DataGridViewTextBoxColumn  { Name = "RetQty",  HeaderText = "كمية الإرجاع",  Width = 100 },
                new DataGridViewTextBoxColumn  { Name = "Price",   HeaderText = "السعر",       Width = 100, ReadOnly = true },
                new DataGridViewTextBoxColumn  { Name = "Total",   HeaderText = "الإجمالي",   Width = 110, ReadOnly = true },
            });

            var actionPanel = new Panel
            {
                Height = 60,
                Dock = DockStyle.Bottom,
                BackColor = AppTheme.Surface,
                Padding = new Padding(AppTheme.LargePadding, 10, AppTheme.LargePadding, 10)
            };
            actionPanel.Paint += (s, e) =>
            {
                using var pen = new Pen(AppTheme.Border);
                e.Graphics.DrawLine(pen, 0, 0, actionPanel.Width, 0);
            };
            var btnReturn = new Button
            {
                Text = "↩  تأكيد الإرجاع للمحدد",
                Width = 220,
                Height = 40,
                Dock = DockStyle.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Danger,
                ForeColor = Color.White,
                Font = AppTheme.FontSubhead,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.Click += BtnReturn_Click;
            var lblNote = new Label
            {
                Text = "سيتم إعادة المنتجات المختارة للمخزون وتسجيل المرتجع",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            actionPanel.Controls.Add(btnReturn);
            actionPanel.Controls.Add(lblNote);

            gridCard.Controls.Add(_dgv);
            gridCard.Controls.Add(actionPanel);

            Controls.Add(gridCard);
            Controls.Add(_lblInfo);
            Controls.Add(searchCard);
            Controls.Add(header);
        }

        private async void BtnFind_Click(object? s, EventArgs e)
        {
            string inv = _txtInvoice.Text.Trim();
            if (string.IsNullOrEmpty(inv))
            {
                MessageBox.Show("أدخل رقم الفاتورة أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var list = await _svc.GetSalesByDateRangeAsync(DateTime.Today.AddYears(-5), DateTime.Today);
                _sale = list.Find(x => x.InvoiceNumber == inv);
                if (_sale == null)
                {
                    MessageBox.Show("لم يتم العثور على الفاتورة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _lblInfo.Text = $"  الفاتورة: {_sale.InvoiceNumber}  |  العميل: {_sale.Customer?.FullNameAr ?? "نقدي"}  |  الإجمالي: {_sale.TotalAmount:N2} ج  |  التاريخ: {_sale.SaleDate:yyyy/MM/dd}";
                _lblInfo.Visible = true;
                _dgv.Rows.Clear();
                foreach (var item in _sale.Items)
                    _dgv.Rows.Add(item.SaleItemID, false, item.ProductNameAr, item.Barcode,
                        item.Quantity, 0, item.UnitPrice.ToString("N2") + " ج",
                        item.TotalPrice.ToString("N2") + " ج");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnReturn_Click(object? s, EventArgs e)
        {
            if (_sale == null)
            {
                MessageBox.Show("ابحث عن فاتورة أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var returnByItemId = new Dictionary<int, int>();
            int selected = 0;
            foreach (DataGridViewRow row in _dgv.Rows)
            {
                bool isChecked = row.Cells["Select"].Value is true || (row.Cells["Select"].Value as bool? == true);
                if (!isChecked) continue;

                if (!int.TryParse(row.Cells["RetQty"].Value?.ToString(), out int retQty) || retQty <= 0)
                {
                    MessageBox.Show("أدخل كمية إرجاع صحيحة لكل صنف محدد", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int originalQty = Convert.ToInt32(row.Cells["Qty"].Value);
                if (retQty > originalQty)
                {
                    string prodName = row.Cells["Name"].Value?.ToString() ?? "";
                    MessageBox.Show($"لا يمكن إرجاع {retQty} من {prodName} (المباع: {originalQty}).",
                        "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int saleItemId = Convert.ToInt32(row.Cells["SaleItemID"].Value);
                returnByItemId[saleItemId] = retQty;
                selected++;
            }
            if (selected == 0)
            {
                MessageBox.Show("اختر منتجاً واحداً على الأقل للإرجاع", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                await _svc.ReturnSaleAsync(_sale.SaleID, returnByItemId);
                MessageBox.Show($"✓  تم تسجيل إرجاع {selected} صنف من الفاتورة {_sale.InvoiceNumber}",
                    "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnFind_Click(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
