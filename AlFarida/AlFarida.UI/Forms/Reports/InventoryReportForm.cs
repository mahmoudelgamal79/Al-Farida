using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Helpers;
using AlFarida.BLL.Services;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Reports
{
    /// <summary>Lists all active products with stock value + low-stock flag.</summary>
    public partial class InventoryReportForm : Form
    {
        private readonly ProductService _svc = new();
        private DataGridView _dgv = new();
        private Label _lblSummary = new();

        public InventoryReportForm()
        {
            InitializeComponent();
            Text = "تقرير المخزون";
            Size = new Size(1100, 620);
            MinimumSize = new Size(900, 480);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            DoubleBuffered = true;
            BuildUI();
            _ = LoadAsync();
        }

        private void BuildUI()
        {
            var header = AppTheme.CreatePageHeader("📦  تقرير المخزون", "قيمة المخزون الحالية وأصناف النقص");
            header.Dock = DockStyle.Top;

            var toolbar = AppTheme.CreateToolbar();
            var btnRefresh = new Button
            {
                Text = "↻  تحديث",
                Width = 150,
                Height = AppTheme.ButtonHeight,
                Dock = DockStyle.Right,
                Margin = new Padding(0, 3, 8, 3)
            };
            AppTheme.StyleButton(btnRefresh, true);
            btnRefresh.Width = 150;
            btnRefresh.Height = 34;
            btnRefresh.Padding = new Padding(8, 0, 8, 0);
            btnRefresh.Click += (s, e) => _ = LoadAsync();
            var btnExport = new Button
            {
                Text = "⬇  تصدير CSV",
                Width = 150,
                Height = AppTheme.ButtonHeight,
                Dock = DockStyle.Left,
                Margin = new Padding(0, 3, 8, 3)
            };
            AppTheme.StyleSecondaryButton(btnExport, AppTheme.Success);
            btnExport.Width = 150;
            btnExport.Height = 34;
            btnExport.Click += ExportCsv;
            toolbar.Controls.Add(btnExport);
            toolbar.Controls.Add(btnRefresh);

            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "Barcode", HeaderText = "باركود",          Width = 130 },
                new DataGridViewTextBoxColumn { Name = "Name",   HeaderText = "المنتج",          FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Cat",    HeaderText = "التصنيف",         Width = 130 },
                new DataGridViewTextBoxColumn { Name = "Cost",   HeaderText = "التكلفة",          Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Price",  HeaderText = "سعر البيع",       Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Stock",  HeaderText = "المتبقي",        Width = 90 },
                new DataGridViewTextBoxColumn { Name = "Value",  HeaderText = "قيمة المخزون",  Width = 130 },
                new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "الحالة",          Width = 100 }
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
            try
            {
                var list = await _svc.GetAllProductsAsync();
                _dgv.Rows.Clear();
                decimal totalValue = 0;
                int lowCount = 0;
                foreach (var p in list)
                {
                    decimal value = p.CurrentStock * p.CostPrice;
                    totalValue += value;
                    if (p.IsLowStock) lowCount++;
                    _dgv.Rows.Add(p.Barcode, p.NameAr,
                        p.Category?.NameAr ?? "—",
                        p.CostPrice.ToString("N2") + " ج",
                        p.SalePrice.ToString("N2") + " ج",
                        p.CurrentStock,
                        value.ToString("N2") + " ج",
                        p.IsLowStock ? "⚠ منخفض" : "✓ كافٍ");
                }
                _lblSummary.Text = $"  عدد المنتجات: {list.Count}  |  منخفضة: {lowCount}  |  إجمالي قيمة المخزون: {totalValue:N2} ج  ";
            }
            catch (Exception ex)
            {
                _lblSummary.Text = $"  ⚠ خطأ: {ex.Message}";
            }
        }

        private void ExportCsv(object? s, EventArgs e)
        {
            using var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"inventory_{DateTime.Now:yyyyMMdd}.csv" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                var dt = new DataTable();
                foreach (DataGridViewColumn col in _dgv.Columns) if (col.Visible) dt.Columns.Add(col.HeaderText);
                foreach (DataGridViewRow row in _dgv.Rows)
                {
                    var dr = dt.NewRow();
                    int i = 0;
                    foreach (DataGridViewColumn col in _dgv.Columns)
                        if (col.Visible) dr[i++] = row.Cells[col.Index].Value?.ToString() ?? "";
                    dt.Rows.Add(dr);
                }
                ExcelHelper.ExportToCsv(dt, dlg.FileName);
                MessageBox.Show("✓  تم التصدير", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
