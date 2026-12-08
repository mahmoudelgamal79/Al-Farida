using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Services;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Inventory
{
    /// <summary>Lists products whose CurrentStock is at or below MinStockLevel.</summary>
    public partial class LowStockForm : Form
    {
        private readonly ProductService _svc = new();
        private DataGridView _dgv = new();
        private Label _lblSummary = new();

        public LowStockForm()
        {
            InitializeComponent();
            Text = "المنتجات تحت الحد الأدنى";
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
            var header = AppTheme.CreatePageHeader("⚠  المنتجات تحت الحد الأدنى", "تنبيهات نقص المخزون");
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
                new DataGridViewTextBoxColumn { Name = "Barcode", HeaderText = "باركود",     Width = 130 },
                new DataGridViewTextBoxColumn { Name = "Name",   HeaderText = "المنتج",      FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Cat",    HeaderText = "التصنيف",     Width = 130 },
                new DataGridViewTextBoxColumn { Name = "Stock",  HeaderText = "المتبقي",    Width = 90 },
                new DataGridViewTextBoxColumn { Name = "Min",    HeaderText = "الحد الأدنى", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Deficit",HeaderText = "العجز",      Width = 90 }
            });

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
                var list = await _svc.GetLowStockAsync();
                _dgv.Rows.Clear();
                foreach (var p in list)
                {
                    int deficit = p.MinStockLevel - p.CurrentStock;
                    _dgv.Rows.Add(p.Barcode, p.NameAr,
                        p.Category?.NameAr ?? "—",
                        p.CurrentStock, p.MinStockLevel, deficit);
                }
                _lblSummary.Text = $"  عدد المنتجات المنخفضة: {list.Count}  ";
            }
            catch (Exception ex)
            {
                _lblSummary.Text = $"  ⚠ خطأ: {ex.Message}";
            }
        }
    }
}
