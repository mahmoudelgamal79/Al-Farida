using System;
using System.Drawing;
using System.Windows.Forms;
using AlFarida.BLL.Services;
using AlFarida.BLL.Validators;
using AlFarida.Core.Models;
using AlFarida.UI.Controls;
using AlFarida.UI.Forms;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Products
{
    public partial class ProductsForm : BaseContentForm
    {
        private readonly ProductService _svc = new();
        private DataGridView _dgv = new();
        private TextBox _txtSearch = new();
        private Label _lblSummary = new();

        public ProductsForm()
        {
            SetTitle("◆  إدارة المنتجات");
            SetSubtitle("إضافة وتعديل وحذف المنتجات وإدارة المخزون");
            BuildUI();
            _ = LoadAsync();
        }

        private void BuildUI()
        {
            // ── Toolbar (search + Add button) ────────────────────────
            var toolbar = AppTheme.CreateToolbar();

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
                Width = 320,
                Height = AppTheme.InputHeight,
                AutoSize = false,
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                RightToLeft = RightToLeft.Yes,
                Margin = new Padding(3, 1, 3, 1),
                PlaceholderText = "ابحث باسم المنتج أو الباركود..."
            };
            _txtSearch.TextChanged += (s, e) => FilterGrid(_txtSearch.Text);

            var btnAdd = new Button
            {
                Text = "＋  إضافة منتج",
                Width = 160,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(3, 1, 3, 1)
            };
            AppTheme.StyleButton(btnAdd, true);
            btnAdd.Click += (s, e) =>
            {
                using var form = new AddProductForm();
                form.ShowDialog();
                _ = LoadAsync();
            };

            var btnRefresh = new Button
            {
                Text = "↻  تحديث",
                Width = 120,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(3, 1, 3, 1)
            };
            AppTheme.StyleSecondaryButton(btnRefresh, AppTheme.Primary);
            btnRefresh.Width = 120;
            btnRefresh.Height = 38;
            btnRefresh.Click += (s, e) => _ = LoadAsync();

            var searchGroup = AppTheme.CreateToolbarGroup(366, DockStyle.Right);
            searchGroup.Controls.AddRange(new Control[] { lblSearch, _txtSearch });
            var actionGroup = AppTheme.CreateToolbarGroup(306, DockStyle.Left);
            actionGroup.Controls.AddRange(new Control[] { btnAdd, btnRefresh });
            toolbar.Controls.Add(actionGroup);
            toolbar.Controls.Add(searchGroup);

            // ── Grid card ─────────────────────────────────────────────
            var gridCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0)
            };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "ProductID", Visible = false },
                new DataGridViewTextBoxColumn { Name = "Barcode",    HeaderText = "باركود",      Width = 130 },
                new DataGridViewTextBoxColumn { Name = "NameAr",     HeaderText = "اسم المنتج",  FillWeight = 220 },
                new DataGridViewTextBoxColumn { Name = "Category",   HeaderText = "التصنيف",     Width = 130 },
                new DataGridViewTextBoxColumn { Name = "CostPrice",  HeaderText = "التكلفة",     Width = 100 },
                new DataGridViewTextBoxColumn { Name = "SalePrice",  HeaderText = "سعر البيع",  Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Stock",      HeaderText = "المخزون",     Width = 80 },
                new DataGridViewTextBoxColumn { Name = "MinStock",   HeaderText = "الحد الأدنى",  Width = 100 },
                new DataGridViewButtonColumn  { Name = "Edit",       HeaderText = "",             Width = 60,  Text = "✏",  UseColumnTextForButtonValue = true },
                new DataGridViewButtonColumn  { Name = "Delete",     HeaderText = "",             Width = 60,  Text = "🗑", UseColumnTextForButtonValue = true }
            });
            _dgv.CellFormatting += (s, e) =>
            {
                if (_dgv.Columns[e.ColumnIndex].Name == "Stock" && e.RowIndex >= 0)
                {
                    if (int.TryParse(e.Value?.ToString(), out int st) && st <= 5)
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
                Text = ""
            };

            gridCard.Controls.Add(_dgv);
            gridCard.Controls.Add(_lblSummary);

            _contentArea.Controls.Add(gridCard);
            _contentArea.Controls.Add(toolbar);
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            try
            {
                var list = await _svc.GetAllProductsAsync();
                _dgv.Rows.Clear();
                int lowCount = 0;
                foreach (var p in list)
                {
                    if (p.IsLowStock) lowCount++;
                    int row = _dgv.Rows.Add(
                        p.ProductID, p.Barcode, p.NameAr,
                        p.Category?.NameAr ?? "—",
                        p.CostPrice.ToString("N2") + " ج",
                        p.SalePrice.ToString("N2") + " ج",
                        p.CurrentStock, p.MinStockLevel,
                        "✏", "🗑");
                    if (p.IsLowStock)
                    {
                        _dgv.Rows[row].DefaultCellStyle.BackColor = AppTheme.WarningLight;
                        _dgv.Rows[row].DefaultCellStyle.ForeColor = AppTheme.Warning;
                    }
                }
                _lblSummary.Text = $"  المنتجات: {list.Count}  |  منخفضة المخزون: {lowCount}  |  آخر تحديث: {DateTime.Now:HH:mm:ss}  ";
            }
            catch (Exception ex)
            {
                _lblSummary.Text = "  ⚠ تعذّر تحميل المنتجات: " + ex.Message;
            }
        }

        private void FilterGrid(string search)
        {
            foreach (DataGridViewRow row in _dgv.Rows)
            {
                string name = row.Cells["NameAr"].Value?.ToString() ?? "";
                string bar = row.Cells["Barcode"].Value?.ToString() ?? "";
                row.Visible = string.IsNullOrWhiteSpace(search) ||
                    name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    bar.Contains(search, StringComparison.OrdinalIgnoreCase);
            }
        }

        private async void Dgv_CellClick(object? s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = (int)(_dgv.Rows[e.RowIndex].Cells["ProductID"].Value ?? 0);

            if (e.ColumnIndex == _dgv.Columns["Edit"].Index)
            {
                using var form = new AddProductForm(id);
                form.ShowDialog();
                _ = LoadAsync();
            }
            else if (e.ColumnIndex == _dgv.Columns["Delete"].Index)
            {
                string name = _dgv.Rows[e.RowIndex].Cells["NameAr"].Value?.ToString() ?? "";
                if (MessageBox.Show($"تأكيد حذف المنتج: {name}؟", "تأكيد",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        await _svc.DeleteProductAsync(id);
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
}
