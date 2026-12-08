using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Controls
{
    /// <summary>
    /// Reusable read-only DataGridView tailored for displaying invoice line items.
    /// Auto-styled via AppTheme, RTL, with summary footer.
    /// </summary>
    public partial class InvoiceGrid : UserControl
    {
        private DataGridView _dgv = new();
        private Label _lblSummary = new();

        public InvoiceGrid()
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Surface;
            RightToLeft = RightToLeft.Yes;
            DoubleBuffered = true;
            BuildUI();
        }

        private void BuildUI()
        {
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "Barcode", HeaderText = "باركود",   Width = 130 },
                new DataGridViewTextBoxColumn { Name = "Name",    HeaderText = "المنتج",   FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Qty",     HeaderText = "الكمية",  Width = 80 },
                new DataGridViewTextBoxColumn { Name = "Price",   HeaderText = "السعر",   Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Total",   HeaderText = "الإجمالي", Width = 120 }
            });

            _lblSummary = new Label
            {
                Height = AppTheme.StatusBarHeight,
                Dock = DockStyle.Bottom,
                BackColor = AppTheme.Primary,
                ForeColor = AppTheme.AccentMuted,
                Font = AppTheme.FontSmall,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(AppTheme.LargePadding, 0, AppTheme.LargePadding, 0),
                Text = "الإجمالي: 0.00 ج"
            };

            var gridPanel = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Surface };
            gridPanel.Controls.Add(_dgv);
            gridPanel.Controls.Add(_lblSummary);
            Controls.Add(gridPanel);
        }

        public void LoadItems(IEnumerable<Core.Models.SaleItem> items)
        {
            _dgv.Rows.Clear();
            decimal total = 0;
            foreach (var it in items)
            {
                _dgv.Rows.Add(it.Barcode, it.ProductNameAr, it.Quantity,
                    it.UnitPrice.ToString("N2") + " ج",
                    it.TotalPrice.ToString("N2") + " ج");
                total += it.TotalPrice;
            }
            _lblSummary.Text = $"  الإجمالي: {total:N2} ج  ";
        }
    }
}
