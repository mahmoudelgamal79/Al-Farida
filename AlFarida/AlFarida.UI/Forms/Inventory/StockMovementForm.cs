using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Managers;
using AlFarida.DAL.Context;
using AlFarida.DAL.Repositories;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.UI.Forms.Inventory
{
    /// <summary>Lists recent stock movements (Stock In / Out / Return / Adjustment).</summary>
    public partial class StockMovementForm : Form
    {
        private DataGridView _dgv = new();
        private TextBox _txtSearch = new();
        private ComboBox _cmbType = new();

        public StockMovementForm()
        {
            InitializeComponent();
            Text = "حركات المخزون";
            Size = new Size(1100, 640);
            MinimumSize = new Size(900, 540);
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
            var header = AppTheme.CreatePageHeader("↔  حركات المخزون", "سجل حركات الإدخال والإخراج والإرجاع والتسوية");
            header.Dock = DockStyle.Top;

            var toolbar = AppTheme.CreateToolbar();
            _txtSearch = new TextBox
            {
                Width = 280,
                Height = AppTheme.InputHeight,
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                PlaceholderText = "ابحث بالمنتج...",
                Margin = new Padding(4, 4, 4, 4)
            };
            _txtSearch.TextChanged += (s, e) => ApplyFilter();
            _cmbType = new ComboBox
            {
                Width = 180,
                Height = AppTheme.InputHeight,
                Font = AppTheme.FontBody,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(4, 4, 4, 4)
            };
            _cmbType.Items.AddRange(new object[] { "الكل", "إدخال", "إخراج", "إرجاع", "تسوية" });
            _cmbType.SelectedIndex = 0;
            _cmbType.SelectedIndexChanged += (s, e) => ApplyFilter();
            var btnRefresh = new Button
            {
                Text = "↻  تحديث",
                Width = 150,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(4, 0, 4, 0)
            };
            AppTheme.StyleButton(btnRefresh, true);
            btnRefresh.Width = 150;
            btnRefresh.Height = 38;
            btnRefresh.Padding = new Padding(8, 0, 8, 0);
            btnRefresh.Click += (s, e) => _ = LoadAsync();
            var filterGroup = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 650,
                Height = 42,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            filterGroup.Controls.AddRange(new Control[] { _txtSearch, _cmbType, btnRefresh });
            toolbar.Controls.Add(filterGroup);

            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "ID",       Visible = false },
                new DataGridViewTextBoxColumn { Name = "Date",     HeaderText = "التاريخ",     Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Barcode",  HeaderText = "باركود",       Width = 130 },
                new DataGridViewTextBoxColumn { Name = "Product",  HeaderText = "المنتج",       FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Type",     HeaderText = "النوع",        Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Qty",      HeaderText = "الكمية",       Width = 90 },
                new DataGridViewTextBoxColumn { Name = "User",    HeaderText = "بواسطة",      Width = 140 },
                new DataGridViewTextBoxColumn { Name = "Notes",   HeaderText = "ملاحظات",    FillWeight = 200 }
            });
            gridCard.Controls.Add(_dgv);
            Controls.Add(gridCard);
            Controls.Add(toolbar);
            Controls.Add(header);
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            try
            {
                using var ctx = new AlFaridaDbContext();
                var repo = new InventoryRepository(ctx);
                var list = await repo.GetAllWithDetailsAsync();
                _dgv.Rows.Clear();
                foreach (var m in list.OrderByDescending(x => x.MovementDate))
                {
                    string typeName = m.Type switch
                    {
                        AlFarida.Core.Enums.MovementType.StockIn => "إدخال",
                        AlFarida.Core.Enums.MovementType.StockOut => "إخراج",
                        AlFarida.Core.Enums.MovementType.Return => "إرجاع",
                        _ => "تسوية"
                    };
                    _dgv.Rows.Add(m.MovementID,
                        m.MovementDate.ToString("yyyy/MM/dd HH:mm"),
                        m.Product?.Barcode ?? "—",
                        m.Product?.NameAr ?? "—",
                        typeName,
                        m.Quantity,
                        m.Employee?.FullNameAr ?? "—",
                        m.Notes ?? "");
                }
            }
            catch { }
        }

        private void ApplyFilter()
        {
            string q = _txtSearch.Text?.Trim() ?? "";
            int filter = _cmbType.SelectedIndex;
            string typeFilter = filter switch
            {
                1 => "إدخال",
                2 => "إخراج",
                3 => "إرجاع",
                4 => "تسوية",
                _ => ""
            };
            foreach (DataGridViewRow r in _dgv.Rows)
            {
                bool matchText = string.IsNullOrEmpty(q) ||
                    (r.Cells["Product"].Value?.ToString() ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    (r.Cells["Barcode"].Value?.ToString() ?? "").Contains(q, StringComparison.OrdinalIgnoreCase);
                bool matchType = string.IsNullOrEmpty(typeFilter) ||
                    (r.Cells["Type"].Value?.ToString() ?? "") == typeFilter;
                r.Visible = matchText && matchType;
            }
        }
    }
}
