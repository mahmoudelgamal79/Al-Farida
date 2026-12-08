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
    public partial class ProfitReportForm : UserControl
    {
        private readonly SalesService _svc = new();
        private DataGridView _dgv = new();
        private Label _lblSummary = new();

        public ProfitReportForm()
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            DoubleBuffered = true;
            BuildUI();
            _ = LoadAsync(DateTime.Today.AddDays(-30), DateTime.Today);
        }

        private void BuildUI()
        {
            var header = AppTheme.CreatePageHeader("💹  تقرير الأرباح", "تحليل الإيرادات والتكاليف والأرباح");
            var toolbar = AppTheme.CreateToolbar();

            var filterGroup = new DateRangeFilter
            {
                Dock = DockStyle.Right,
                Margin = Padding.Empty
            };
            filterGroup.ApplyRequested += (s, e) => _ = LoadAsync(e.From, e.To);

            var btnExport = new Button
            {
                Text = "⬇  تصدير CSV",
                Dock = DockStyle.Left,
                Width = 140,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(0, 3, 8, 3)
            };
            AppTheme.StyleSecondaryButton(btnExport, AppTheme.Success);
            btnExport.Click += ExportCsv;

            toolbar.Controls.Add(btnExport);
            toolbar.Controls.Add(filterGroup);

            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "Invoice", HeaderText = "الفاتورة",    Width = 160 },
                new DataGridViewTextBoxColumn { Name = "Revenue", HeaderText = "الإيراد",     Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Cost",    HeaderText = "التكلفة",      Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Profit",  HeaderText = "الربح الصافي", Width = 130 },
                new DataGridViewTextBoxColumn { Name = "Margin",  HeaderText = "هامش الربح %", Width = 110 },
                new DataGridViewTextBoxColumn { Name = "Date",    HeaderText = "التاريخ",      Width = 130 }
            });
            _dgv.CellFormatting += (s, e) =>
            {
                if (_dgv.Columns[e.ColumnIndex].Name == "Profit" && e.RowIndex >= 0)
                {
                    string val = e.Value?.ToString()?.Replace(" ج", "").Replace(",", "") ?? "0";
                    if (decimal.TryParse(val, out decimal d))
                        AppTheme.SetCellForeColor(e, d >= 0 ? AppTheme.Success : AppTheme.Danger);
                }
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

        private async System.Threading.Tasks.Task LoadAsync(DateTime from, DateTime to)
        {
            try
            {
                var list = await _svc.GetSalesByDateRangeAsync(from, to);
                _dgv.Rows.Clear();
                decimal totalRev = 0, totalCost = 0, totalProfit = 0;
                foreach (var s in list)
                {
                    decimal rev = s.Items.Sum(i => i.TotalPrice);
                    decimal cost = s.Items.Sum(i => i.TotalCost);
                    decimal profit = rev - cost;
                    decimal margin = rev > 0 ? Math.Round(profit / rev * 100, 1) : 0;
                    totalRev += rev; totalCost += cost; totalProfit += profit;
                    _dgv.Rows.Add(s.InvoiceNumber,
                        rev.ToString("N2") + " ج", cost.ToString("N2") + " ج",
                        profit.ToString("N2") + " ج", margin + " %",
                        s.SaleDate.ToString("yyyy/MM/dd HH:mm"));
                }
                decimal totalMargin = totalRev > 0 ? Math.Round(totalProfit / totalRev * 100, 1) : 0;
                _lblSummary.Text = $"  الإيراد: {totalRev:N2} ج  |  التكلفة: {totalCost:N2} ج  |  صافي الربح: {totalProfit:N2} ج  |  الهامش: {totalMargin} %  ";
            }
            catch (Exception ex)
            {
                _lblSummary.Text = $"  ⚠ خطأ: {ex.Message}";
            }
        }

        private void ExportCsv(object? s, EventArgs e)
        {
            using var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"profit_{DateTime.Now:yyyyMMdd}.csv" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                var dt = new DataTable();
                foreach (DataGridViewColumn col in _dgv.Columns) dt.Columns.Add(col.HeaderText);
                foreach (DataGridViewRow row in _dgv.Rows)
                {
                    var dr = dt.NewRow();
                    int i = 0;
                    foreach (DataGridViewColumn col in _dgv.Columns)
                        dr[i++] = row.Cells[col.Index].Value?.ToString() ?? "";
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
