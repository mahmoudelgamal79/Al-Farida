using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Services;
using AlFarida.Core.Enums;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Sales
{
    public partial class InvoiceHistoryForm : UserControl
    {
        private readonly SalesService _svc = new();
        private DataGridView _dgv = new();
        private Label _lblSummary = new();

        public InvoiceHistoryForm()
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
            var header = AppTheme.CreatePageHeader("◆  سجل الفواتير", "استعراض الفواتير السابقة خلال فترة محددة");

            var filterBar = AppTheme.CreateToolbar();
            var filterGroup = new DateRangeFilter
            {
                Dock = DockStyle.Right,
                Margin = Padding.Empty
            };
            filterGroup.ApplyRequested += (s, e) => _ = LoadAsync(e.From, e.To);

            filterBar.Controls.Add(filterGroup);

            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "Invoice",   HeaderText = "رقم الفاتورة",  Width = 160 },
                new DataGridViewTextBoxColumn { Name = "Customer",  HeaderText = "العميل",         FillWeight = 150 },
                new DataGridViewTextBoxColumn { Name = "Items",    HeaderText = "أصناف",          Width = 70 },
                new DataGridViewTextBoxColumn { Name = "Total",    HeaderText = "الإجمالي",       Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Paid",     HeaderText = "المدفوع",        Width = 110 },
                new DataGridViewTextBoxColumn { Name = "Remaining",HeaderText = "المتبقي",        Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Payment",  HeaderText = "طريقة الدفع",   Width = 110 },
                new DataGridViewTextBoxColumn { Name = "Status",   HeaderText = "الحالة",        Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Date",     HeaderText = "التاريخ",        Width = 140 },
            });
            _dgv.CellFormatting += (s, e) =>
            {
                if (_dgv.Columns[e.ColumnIndex].Name == "Status" && e.RowIndex >= 0)
                {
                    string? v = e.Value?.ToString();
                    AppTheme.SetCellForeColor(e, v switch
                    {
                        "مكتملة" => AppTheme.Success,
                        "معلّقة" => AppTheme.Warning,
                        "مُلغاة" => AppTheme.Danger,
                        _ => AppTheme.Info
                    });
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
            Controls.Add(filterBar);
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
                    // Older sales may have been saved before checkout populated the
                    // total fields. Reconstruct those values from the saved items.
                    decimal subtotal = s.SubTotal;
                    decimal totalAmount = s.TotalAmount;
                    if (s.Items.Count > 0 && totalAmount == 0 && s.Items.Any(i => i.TotalPrice > 0))
                    {
                        subtotal = s.Items.Sum(i => i.TotalPrice);
                        totalAmount = Math.Max(0, subtotal - s.Discount);
                    }
                    decimal remaining = Math.Max(0, totalAmount - s.PaidAmount);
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
                        totalAmount.ToString("N2") + " ج", s.PaidAmount.ToString("N2") + " ج",
                        remaining.ToString("N2") + " ج",
                        pay, stat, s.SaleDate.ToString("yyyy/MM/dd HH:mm"));
                }
                decimal total = list.Sum(s => s.TotalAmount == 0 && s.Items.Any(i => i.TotalPrice > 0)
                    ? Math.Max(0, s.Items.Sum(i => i.TotalPrice) - s.Discount)
                    : s.TotalAmount);
                decimal paid = list.Sum(s => s.PaidAmount);
                decimal debt = list.Sum(s => Math.Max(0,
                    (s.TotalAmount == 0 && s.Items.Any(i => i.TotalPrice > 0)
                        ? Math.Max(0, s.Items.Sum(i => i.TotalPrice) - s.Discount)
                        : s.TotalAmount) - s.PaidAmount));
                _lblSummary.Text = $"  الفواتير: {list.Count}  |  الإجمالي: {total:N2} ج  |  المحصّل: {paid:N2} ج  |  الديون: {debt:N2} ج  ";
            }
            catch (Exception ex)
            {
                _lblSummary.Text = $"  ⚠ خطأ: {ex.Message}";
            }
        }
    }
}
