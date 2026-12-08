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
    /// <summary>Lists all customers with outstanding debt, with CSV export.</summary>
    public partial class CustomerDebtReportForm : Form
    {
        private readonly CustomerService _svc = new();
        private DataGridView _dgv = new();
        private Label _lblSummary = new();

        public CustomerDebtReportForm()
        {
            InitializeComponent();
            Text = "تقرير ديون العملاء";
            Size = new Size(1000, 620);
            MinimumSize = new Size(820, 480);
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
            var header = AppTheme.CreatePageHeader("📋  تقرير ديون العملاء", "قائمة العملاء المدينين وأرصدتهم");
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
                new DataGridViewTextBoxColumn { Name = "ID",     Visible = false },
                new DataGridViewTextBoxColumn { Name = "Name",  HeaderText = "الاسم",          FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Phone", HeaderText = "الهاتف",         Width = 140 },
                new DataGridViewTextBoxColumn { Name = "Addr",  HeaderText = "العنوان",        FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Debt",  HeaderText = "الدين",          Width = 140 },
                new DataGridViewTextBoxColumn { Name = "Since", HeaderText = "تاريخ التسجيل",  Width = 130 }
            });
            _dgv.CellFormatting += (s, e) =>
            {
                if (_dgv.Columns[e.ColumnIndex].Name == "Debt" && e.RowIndex >= 0)
                {
                    if (decimal.TryParse(e.Value?.ToString()?.Replace(" ج", "").Replace(",", ""), out decimal d) && d > 0)
                        AppTheme.SetCellForeColor(e, AppTheme.Danger);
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

        private async System.Threading.Tasks.Task LoadAsync()
        {
            try
            {
                var list = await _svc.GetWithDebtAsync();
                _dgv.Rows.Clear();
                foreach (var c in list)
                    _dgv.Rows.Add(c.CustomerID, c.FullNameAr, c.PhoneNumber,
                        c.Address ?? "—",
                        c.TotalDebt.ToString("N2") + " ج",
                        c.CreatedAt.ToString("yyyy/MM/dd"));
                _lblSummary.Text = $"  عدد العملاء المدينين: {list.Count}  |  إجمالي الديون: {list.Sum(c => c.TotalDebt):N2} ج  ";
            }
            catch (Exception ex)
            {
                _lblSummary.Text = $"  ⚠ خطأ: {ex.Message}";
            }
        }

        private void ExportCsv(object? s, EventArgs e)
        {
            using var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"customer_debt_{DateTime.Now:yyyyMMdd}.csv" };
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
