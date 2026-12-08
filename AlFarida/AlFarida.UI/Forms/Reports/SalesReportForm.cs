using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Helpers;
using AlFarida.BLL.Services;
using AlFarida.Core.Enums;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Reports
{
    public partial class SalesReportForm : UserControl
    {
        private readonly SalesService _svc = new();
        private DataGridView _dgv = new();
        private Label _lblSummary = new();

        public SalesReportForm()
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
            var header = AppTheme.CreatePageHeader("📉  تقرير المبيعات", "استعراض فواتير المبيعات خلال فترة محددة");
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
                new DataGridViewTextBoxColumn { Name = "Invoice",   HeaderText = "رقم الفاتورة",   Width = 160 },
                new DataGridViewTextBoxColumn { Name = "Customer",  HeaderText = "العميل",           FillWeight = 150 },
                new DataGridViewTextBoxColumn { Name = "Items",    HeaderText = "أصناف",            Width = 70 },
                new DataGridViewTextBoxColumn { Name = "Total",    HeaderText = "الإجمالي",        Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Paid",     HeaderText = "المدفوع",         Width = 110 },
                new DataGridViewTextBoxColumn { Name = "Remaining",HeaderText = "المتبقي",         Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Payment",  HeaderText = "طريقة الدفع",    Width = 110 },
                new DataGridViewTextBoxColumn { Name = "Status",   HeaderText = "الحالة",          Width = 90 },
                new DataGridViewTextBoxColumn { Name = "Date",     HeaderText = "التاريخ",         Width = 130 }
            });
            _dgv.CellFormatting += (s, e) =>
            {
                if (_dgv.Columns[e.ColumnIndex].Name == "Status" && e.RowIndex >= 0)
                    AppTheme.SetCellForeColor(e, e.Value?.ToString() switch
                    {
                        "مكتملة" => AppTheme.Success,
                        "معلّقة" => AppTheme.Warning,
                        "مُلغاة" => AppTheme.Danger,
                        _ => AppTheme.Info
                    });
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
                foreach (var s in list)
                {
                    string pay = s.PaymentMethod switch
                    {
                        PaymentMethod.Cash => "كاش",
                        PaymentMethod.Card => "بطاقة",
                        PaymentMethod.BankTransfer => "تحويل",
                        PaymentMethod.VodafoneCash => "فودافون",
                        _ => ""
                    };
                    string stat = s.Status switch
                    {
                        SaleStatus.Completed => "مكتملة",
                        SaleStatus.Pending => "معلّقة",
                        SaleStatus.Cancelled => "مُلغاة",
                        _ => "مرتجعة"
                    };
                    _dgv.Rows.Add(s.InvoiceNumber, s.Customer?.FullNameAr ?? "نقدي", s.Items.Count,
                        s.TotalAmount.ToString("N2") + " ج", s.PaidAmount.ToString("N2") + " ج",
                        s.Remaining > 0 ? s.Remaining.ToString("N2") + " ج" : "—",
                        pay, stat, s.SaleDate.ToString("yyyy/MM/dd HH:mm"));
                }
                decimal total = list.Sum(s => s.TotalAmount);
                decimal paid = list.Sum(s => s.PaidAmount);
                decimal debt = list.Sum(s => s.Remaining);
                _lblSummary.Text = $"  الفواتير: {list.Count}  |  الإجمالي: {total:N2} ج  |  المحصّل: {paid:N2} ج  |  الديون: {debt:N2} ج  ";
            }
            catch (Exception ex)
            {
                _lblSummary.Text = $"  ⚠ خطأ: {ex.Message}";
            }
        }

        private void ExportCsv(object? s, EventArgs e)
        {
            using var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"sales_{DateTime.Now:yyyyMMdd}.csv" };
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
                MessageBox.Show("✓  تم التصدير بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
