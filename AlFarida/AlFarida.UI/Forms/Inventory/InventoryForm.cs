using AlFarida.BLL.Services;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AlFarida.UI.Forms.Inventory
{
    public partial class InventoryForm : UserControl
    {
        private readonly ProductService _products = new();
        private readonly InventoryService _inventory = new();
        private DataGridView _dgv = new();
        private TextBox _txtSearch = new();
        private Label _lblSummary = new();

        public InventoryForm()
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            DoubleBuffered = true;
            BuildUI();
            _ = LoadAsync();
        }

        private void BuildUI()
        {
            var header = AppTheme.CreatePageHeader("📊  إدارة المخزون", "متابعة كميات المخزون وإجراء التسويات");
            var toolbar = AppTheme.CreateToolbar();

            var btnAdjust = new Button
            {
                Text = "✎  تعديل الكمية",
                Width = 190,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(4, 0, 4, 0)
            };
            AppTheme.StyleButton(btnAdjust, true);
            btnAdjust.Width = 190;
            btnAdjust.Height = 38;
            btnAdjust.Click += ShowAdjustDialog;

            var btnLow = new Button
            {
                Text = "⚠  الحد الأدنى",
                Width = 140,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(4, 0, 4, 0)
            };
            AppTheme.StyleSecondaryButton(btnLow, AppTheme.Warning);
            btnLow.Width = 140;
            btnLow.Height = 38;
            btnLow.Click += async (s, e) =>
            {
                var list = await _products.GetLowStockAsync();
                PopulateGrid(list);
            };

            var btnAll = new Button
            {
                Text = "الكل",
                Width = 76,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(4, 0, 4, 0)
            };
            AppTheme.StyleSecondaryButton(btnAll, AppTheme.TextSecondary);
            btnAll.Width = 76;
            btnAll.Height = 38;
            btnAll.Click += async (s, e) =>
            {
                var list = await _products.GetAllProductsAsync();
                PopulateGrid(list);
            };

            _txtSearch = new TextBox
            {
                Width = 320,
                Dock = DockStyle.Left,
                Height = AppTheme.InputHeight,
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                PlaceholderText = "ابحث بالاسم أو الباركود...",
                Margin = new Padding(4, 4, 4, 4)
            };
            _txtSearch.TextChanged += (s, e) => Filter(_txtSearch.Text);

            var actionGroup = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 430,
                Height = 42,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            actionGroup.Controls.AddRange(new Control[] { btnAll, btnLow, btnAdjust });
            toolbar.Controls.Add(_txtSearch);
            toolbar.Controls.Add(actionGroup);

            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "ID",       Visible = false },
                new DataGridViewTextBoxColumn { Name = "Barcode",  HeaderText = "باركود",         Width = 130 },
                new DataGridViewTextBoxColumn { Name = "Name",     HeaderText = "المنتج",          FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Category",HeaderText = "التصنيف",        Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Stock",    HeaderText = "الكمية الحالية", Width = 110 },
                new DataGridViewTextBoxColumn { Name = "Min",      HeaderText = "الحد الأدنى",   Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Value",   HeaderText = "قيمة المخزون",  Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Status",  HeaderText = "الحالة",         Width = 100 }
            });
            _dgv.CellFormatting += (s, e) =>
            {
                if (_dgv.Columns[e.ColumnIndex].Name == "Status" && e.RowIndex >= 0)
                    AppTheme.SetCellForeColor(e, e.Value?.ToString() == "⚠ منخفض" ? AppTheme.Danger : AppTheme.Success);
            };

            _lblSummary = new Label
            {
                Height = AppTheme.StatusBarHeight,
                Dock = DockStyle.Bottom,
                BackColor = AppTheme.Primary,
                ForeColor = AppTheme.AccentMuted,
                Font = AppTheme.FontSmall,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(AppTheme.LargePadding, 0, AppTheme.LargePadding, 0)
            };

            gridCard.Controls.Add(_dgv);
            gridCard.Controls.Add(_lblSummary);

            Controls.Add(gridCard);
            Controls.Add(toolbar);
            Controls.Add(header);
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            var list = await _products.GetAllProductsAsync();
            PopulateGrid(list);
        }

        private void PopulateGrid(List<AlFarida.Core.Models.Product> list)
        {
            _dgv.Rows.Clear();
            decimal totalValue = 0;
            int lowCount = 0;
            foreach (var p in list)
            {
                decimal val = p.CurrentStock * p.CostPrice;
                totalValue += val;
                bool low = p.IsLowStock;
                if (low) lowCount++;
                int row = _dgv.Rows.Add(p.ProductID, p.Barcode, p.NameAr,
                    p.Category?.NameAr ?? "—",
                    p.CurrentStock, p.MinStockLevel,
                    val.ToString("N2") + " ج",
                    low ? "⚠ منخفض" : "✓ كافٍ");
                if (low) _dgv.Rows[row].DefaultCellStyle.BackColor = AppTheme.WarningLight;
            }
            _lblSummary.Text = $"  المنتجات: {list.Count}  |  منخفضة: {lowCount}  |  إجمالي قيمة المخزون: {totalValue:N2} ج  ";
        }

        private void Filter(string q)
        {
            foreach (DataGridViewRow r in _dgv.Rows)
                r.Visible = string.IsNullOrEmpty(q) ||
                    (r.Cells["Name"].Value?.ToString() ?? "").Contains(q) ||
                    (r.Cells["Barcode"].Value?.ToString() ?? "").Contains(q);
        }

        private void ShowAdjustDialog(object? s, EventArgs e)
        {
            if (_dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختر منتجاً أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = (int)(_dgv.SelectedRows[0].Cells["ID"].Value ?? 0);
            int curr = int.Parse(_dgv.SelectedRows[0].Cells["Stock"].Value?.ToString() ?? "0");
            string name = _dgv.SelectedRows[0].Cells["Name"].Value?.ToString() ?? "";
            using var dlg = new StockAdjustDialog(id, name, curr, _inventory, () => _ = LoadAsync());
            dlg.ShowDialog();
        }
    }

    internal class StockAdjustDialog : Form
    {
        private readonly InventoryService _svc;
        private readonly int _id;
        private readonly Action _onSaved;
        private TextBox _txtQty = new(), _txtNotes = new();

        public StockAdjustDialog(int id, string name, int current, InventoryService svc, Action onSaved)
        {
            _id = id;
            _svc = svc;
            _onSaved = onSaved;
            Text = $"تعديل مخزون – {name}";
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
                Text = "✎  تعديل مخزون",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontSubhead,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            });

            var body = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(AppTheme.CardPadding) };
            int y = 16;
            body.Controls.Add(new Label
            {
                Text = $"الكمية الحالية: {current}",
                Left = 20, Top = y, Width = 380, Height = 24,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                Font = AppTheme.FontSubhead,
                ForeColor = AppTheme.TextPrimary,
                BackColor = Color.Transparent
            });
            y += 36;
            body.Controls.Add(new Label
            {
                Text = "الكمية الجديدة",
                Left = 20, Top = y, Width = 380, Height = 22,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            });
            y += 24;
            _txtQty = new TextBox
            {
                Left = 20, Top = y, Width = 380, Height = AppTheme.InputHeight,
                Text = current.ToString(),
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                TextAlign = HorizontalAlignment.Right
            };
            body.Controls.Add(_txtQty);
            y += 56;
            body.Controls.Add(new Label
            {
                Text = "سبب التعديل",
                Left = 20, Top = y, Width = 380, Height = 22,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            });
            y += 24;
            _txtNotes = new TextBox
            {
                Left = 20, Top = y, Width = 380, Height = AppTheme.InputHeight,
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                PlaceholderText = "مثال: جرد دوري، تلف، إرجاع..."
            };
            _txtNotes.RightToLeft = RightToLeft.Yes;
            body.Controls.Add(_txtNotes);
            y += 56;

            var btnSave = new Button
            {
                Text = "✓  حفظ",
                Left = 20, Top = y, Width = 180, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnSave, true);
            btnSave.Click += async (s, e) =>
            {
                if (!int.TryParse(_txtQty.Text, out int qty) || qty < 0)
                {
                    MessageBox.Show("أدخل كمية صحيحة", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    await _svc.AdjustStockAsync(_id, qty, _txtNotes.Text);
                    _onSaved();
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
                Left = 220, Top = y, Width = 180, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleSecondaryButton(btnCancel, AppTheme.TextSecondary);
            btnCancel.Click += (s, e) => Close();
            body.Controls.Add(btnSave);
            body.Controls.Add(btnCancel);

            Controls.Add(body);
            Controls.Add(header);
        }
    }
}
