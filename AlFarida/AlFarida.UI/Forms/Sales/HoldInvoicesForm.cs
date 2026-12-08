using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Services;
using AlFarida.Core.Enums;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.UI.Forms.Sales
{
    /// <summary>Lists Pending (unpaid) invoices; allows cancellation.</summary>
    public partial class HoldInvoicesForm : Form
    {
        private readonly SalesService _svc = new();
        private DataGridView _dgv = new();
        private Label _lblSummary = new();

        public HoldInvoicesForm()
        {
            InitializeComponent();
            Text = "الفواتير المعلّقة";
            Size = new Size(1100, 640);
            MinimumSize = new Size(900, 560);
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
            var header = AppTheme.CreatePageHeader("⏸  الفواتير المعلّقة", "فواتير غير مسددة بالكامل — يمكن إلغاؤها وإرجاع المخزون");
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
            toolbar.Controls.Add(btnRefresh);

            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "ID",         Visible = false },
                new DataGridViewTextBoxColumn { Name = "Invoice",   HeaderText = "الفاتورة",   Width = 160 },
                new DataGridViewTextBoxColumn { Name = "Customer",  HeaderText = "العميل",      FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Total",     HeaderText = "الإجمالي",   Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Paid",      HeaderText = "المدفوع",    Width = 110 },
                new DataGridViewTextBoxColumn { Name = "Remaining", HeaderText = "المتبقي",     Width = 110 },
                new DataGridViewTextBoxColumn { Name = "Date",      HeaderText = "التاريخ",     Width = 140 },
                new DataGridViewButtonColumn  { Name = "Cancel",    HeaderText = "",            Width = 100, Text = "✗ إلغاء", UseColumnTextForButtonValue = true }
            });
            _dgv.CellFormatting += (s, e) =>
            {
                if (_dgv.Columns[e.ColumnIndex].Name == "Remaining" && e.RowIndex >= 0)
                    if (decimal.TryParse(e.Value?.ToString()?.Replace(" ج", "").Replace(",", ""), out decimal d) && d > 0)
                        AppTheme.SetCellForeColor(e, AppTheme.Danger);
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
                var list = await _svc.GetSalesByDateRangeAsync(DateTime.Today.AddYears(-2), DateTime.Today);
                var pending = list.Where(s => s.Status == SaleStatus.Pending).ToList();
                _dgv.Rows.Clear();
                foreach (var s in pending)
                {
                    _dgv.Rows.Add(s.SaleID, s.InvoiceNumber,
                        s.Customer?.FullNameAr ?? "نقدي",
                        s.TotalAmount.ToString("N2") + " ج",
                        s.PaidAmount.ToString("N2") + " ج",
                        s.Remaining.ToString("N2") + " ج",
                        s.SaleDate.ToString("yyyy/MM/dd HH:mm"),
                        "✗ إلغاء");
                }
                decimal totalRemaining = pending.Sum(s => s.Remaining);
                _lblSummary.Text = $"  عدد الفواتير المعلّقة: {pending.Count}  |  إجمالي المتبقي: {totalRemaining:N2} ج  ";
            }
            catch (Exception ex)
            {
                _lblSummary.Text = $"  ⚠ خطأ: {ex.Message}";
            }
        }

        private async void Dgv_CellClick(object? s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex != _dgv.Columns["Cancel"].Index) return;
            int id = Convert.ToInt32(_dgv.Rows[e.RowIndex].Cells["ID"].Value);
            string invoice = _dgv.Rows[e.RowIndex].Cells["Invoice"].Value?.ToString() ?? "";
            if (MessageBox.Show($"إلغاء الفاتورة {invoice}؟ سيتم رفع ذمّة العميل وإرجاع المخزون.",
                "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using var ctx = new AlFarida.DAL.Context.AlFaridaDbContext();
                var sale = ctx.Sales.Include(x => x.Items).FirstOrDefault(x => x.SaleID == id);
                if (sale == null) return;
                if (sale.Status == SaleStatus.Cancelled) { MessageBox.Show("الفاتورة ملغاة بالفعل"); return; }
                foreach (var it in sale.Items)
                {
                    var p = ctx.Products.Find(it.ProductID);
                    if (p != null) p.CurrentStock += it.Quantity;
                }
                if (sale.CustomerID.HasValue)
                {
                    var c = ctx.Customers.Find(sale.CustomerID.Value);
                    if (c != null) c.TotalDebt = Math.Max(0, c.TotalDebt - sale.Remaining);
                }
                sale.Status = SaleStatus.Cancelled;
                await ctx.SaveChangesAsync();
                MessageBox.Show("✓  تم إلغاء الفاتورة", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _ = LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
