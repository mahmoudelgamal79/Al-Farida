using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Managers;
using AlFarida.Core.Enums;
using AlFarida.Core.Models;
using AlFarida.DAL.Context;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.UI.Forms.Inventory
{
    /// <summary>Create + list purchase orders (restocking from suppliers).</summary>
    public partial class PurchaseOrdersForm : Form
    {
        private DataGridView _dgv = new();
        private ComboBox _cmbSupplier = new();

        public PurchaseOrdersForm()
        {
            InitializeComponent();
            Text = "أوامر الشراء";
            Size = new Size(1100, 700);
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
            var header = AppTheme.CreatePageHeader("🛒  أوامر الشراء", "إنشاء أوامر شراء واستلام البضائع من المورّدين");
            header.Dock = DockStyle.Top;

            // ── New order form ───────────────────────────────────────
            var formCard = new CardPanel
            {
                Height = 84,
                Dock = DockStyle.Top,
                Padding = new Padding(AppTheme.CardPadding),
                Margin = new Padding(0, 0, 0, AppTheme.CardGap / 2)
            };
            var supplierLabel = new Label
            {
                Text = "المورّد",
                Width = 60, Height = 38,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent,
                Margin = new Padding(4, 3, 4, 3)
            };
            _cmbSupplier.Width = 280;
            _cmbSupplier.Height = 34;
            _cmbSupplier.Font = AppTheme.FontBody; _cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbSupplier.FlatStyle = FlatStyle.Flat;
            var btnNew = new Button
            {
                Text = "＋  أمر شراء جديد",
                Width = 200, Height = 38,
                Margin = new Padding(8, 3, 4, 3),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnNew, true);
            btnNew.Width = 200;
            btnNew.Height = 38;
            btnNew.Click += BtnNew_Click;
            var orderToolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            orderToolbar.Controls.AddRange(new Control[] { supplierLabel, _cmbSupplier, btnNew });
            formCard.Controls.Add(orderToolbar);

            // ── List grid ────────────────────────────────────────────
            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "ID",       HeaderText = "رقم الأمر",   Width = 80 },
                new DataGridViewTextBoxColumn { Name = "Date",     HeaderText = "التاريخ",    Width = 140 },
                new DataGridViewTextBoxColumn { Name = "Supplier",HeaderText = "المورّد",    FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Items",   HeaderText = "أصناف",     Width = 70 },
                new DataGridViewTextBoxColumn { Name = "Total",   HeaderText = "الإجمالي",   Width = 130 },
                new DataGridViewTextBoxColumn { Name = "Status",  HeaderText = "الحالة",      Width = 100 }
            });
            gridCard.Controls.Add(_dgv);

            Controls.Add(gridCard);
            Controls.Add(formCard);
            Controls.Add(header);
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            try
            {
                using var ctx = new AlFaridaDbContext();
                var suppliers = await ctx.Suppliers.ToListAsync();
                _cmbSupplier.Items.Clear();
                foreach (var s in suppliers)
                    _cmbSupplier.Items.Add(new ComboSupplier(s.SupplierID, s.NameAr));
                if (_cmbSupplier.Items.Count > 0) _cmbSupplier.SelectedIndex = 0;

                var orders = await ctx.PurchaseOrders
                    .Include(p => p.Supplier)
                    .Include(p => p.Items)
                    .OrderByDescending(p => p.OrderDate)
                    .ToListAsync();
                _dgv.Rows.Clear();
                foreach (var po in orders)
                {
                    _dgv.Rows.Add(po.PurchaseOrderID,
                        po.OrderDate.ToString("yyyy/MM/dd"),
                        po.Supplier?.NameAr ?? "—",
                        po.Items.Count,
                        po.TotalAmount.ToString("N2") + " ج",
                        po.Status);
                }
            }
            catch { }
        }

        private async void BtnNew_Click(object? s, EventArgs e)
        {
            if (_cmbSupplier.SelectedItem == null)
            {
                MessageBox.Show("اختر مورّدًا أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int supplierId = ((ComboSupplier)_cmbSupplier.SelectedItem!).ID;
            using var dlg = new NewPurchaseOrderDialog(supplierId);
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                using var ctx = new AlFaridaDbContext();
                var po = new PurchaseOrder
                {
                    SupplierID = supplierId,
                    OrderDate = DateTime.Now,
                    Status = "Pending",
                    Items = dlg.Lines.Select(l => new PurchaseOrderItem
                    {
                        ProductID = l.ProductID,
                        Quantity = l.Quantity,
                        UnitCost = l.UnitCost
                    }).ToList()
                };
                po.TotalAmount = po.Items.Sum(i => i.Quantity * i.UnitCost);
                ctx.PurchaseOrders.Add(po);
                await ctx.SaveChangesAsync();
                MessageBox.Show($"✓  تم إنشاء أمر الشراء رقم: {po.PurchaseOrderID}", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _ = LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class ComboSupplier
        {
            public int ID { get; }
            public string Name { get; }
            public ComboSupplier(int id, string name) { ID = id; Name = name; }
            public override string ToString() => Name;
        }

        public class PurchaseLine
        {
            public int ProductID { get; set; }
            public int Quantity { get; set; }
            public decimal UnitCost { get; set; }
        }
    }

    /// <summary>Dialog for adding items to a new purchase order and (optionally) receiving them.</summary>
    internal class NewPurchaseOrderDialog : Form
    {
        private readonly int _supplierId;
        private DataGridView _dgv = new();
        private ComboBox _cmbProduct = new();
        private TextBox _txtQty = new();
        private TextBox _txtCost = new();
        public List<PurchaseOrdersForm.PurchaseLine> Lines { get; } = new();

        public NewPurchaseOrderDialog(int supplierId)
        {
            _supplierId = supplierId;
            Text = "أمر شراء جديد";
            Size = new Size(760, 580);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BuildUI();
            _ = LoadProductsAsync();
        }

        private void BuildUI()
        {
            var header = AppTheme.CreatePageHeader("🛒  أمر شراء جديد", "أضف الأصناف ثم احفظ الأمر أو استلم البضاعة");
            const int headerHeight = 88;
            const int toolbarHeight = 88;
            const int footerHeight = 68;
            header.SetBounds(0, 0, ClientSize.Width, headerHeight);
            header.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var formCard = new CardPanel
            {
                Left = AppTheme.DefaultPadding,
                Top = headerHeight + 6,
                Width = ClientSize.Width - AppTheme.DefaultPadding * 2,
                Height = toolbarHeight,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Padding = new Padding(AppTheme.CardPadding, 8, AppTheme.CardPadding, 8),
                Margin = Padding.Empty
            };
            var productLabel = new Label
            {
                Text = "المنتج",
                Width = 48, Height = 38,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent,
                Margin = new Padding(2, 3, 2, 3)
            };
            _cmbProduct.Width = 165;
            _cmbProduct.Height = 34;
            _cmbProduct.Font = AppTheme.FontBody; _cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbProduct.FlatStyle = FlatStyle.Flat;
            _cmbProduct.Margin = new Padding(2, 3, 2, 3);
            var quantityLabel = new Label
            {
                Text = "الكمية",
                Width = 48, Height = 38,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent,
                Margin = new Padding(2, 3, 2, 3)
            };
            _txtQty.Width = 54;
            _txtQty.Margin = new Padding(2, 3, 2, 3);
            _txtQty.Font = AppTheme.FontBody; _txtQty.Text = "1"; _txtQty.TextAlign = HorizontalAlignment.Right;
            var costLabel = new Label
            {
                Text = "تكلفة/وحدة",
                Width = 74, Height = 38,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent,
                Margin = new Padding(2, 3, 2, 3)
            };
            _txtCost.Width = 64;
            _txtCost.Margin = new Padding(2, 3, 2, 3);
            _txtCost.Font = AppTheme.FontBody; _txtCost.Text = "0"; _txtCost.TextAlign = HorizontalAlignment.Right;
            var btnAdd = new Button
            {
                Text = "＋  إضافة",
                Width = 90, Height = 38,
                Margin = new Padding(2, 3, 2, 3),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnAdd, true);
            btnAdd.Width = 90;
            btnAdd.Height = 38;
            btnAdd.Click += BtnAdd_Click;
            var btnReceive = new Button
            {
                Text = "✓  استلام",
                Width = 108, Height = 38,
                Margin = new Padding(2, 3, 2, 3),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleSecondaryButton(btnReceive, AppTheme.Success);
            btnReceive.Width = 108;
            btnReceive.Height = 38;
            btnReceive.Click += BtnReceive_Click;
            var itemToolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            itemToolbar.Controls.AddRange(new Control[]
            {
                productLabel, _cmbProduct, quantityLabel, _txtQty,
                costLabel, _txtCost, btnAdd, btnReceive
            });
            formCard.Controls.Add(itemToolbar);

            var gridCard = new CardPanel
            {
                Left = AppTheme.DefaultPadding,
                Top = headerHeight + toolbarHeight + 12,
                Width = ClientSize.Width - AppTheme.DefaultPadding * 2,
                Height = ClientSize.Height - headerHeight - toolbarHeight - footerHeight - 18,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Padding = new Padding(0)
            };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "PID",   Visible = false },
                new DataGridViewTextBoxColumn { Name = "Name",  HeaderText = "المنتج",    FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Qty",   HeaderText = "الكمية",  Width = 80 },
                new DataGridViewTextBoxColumn { Name = "Cost",  HeaderText = "التكلفة",  Width = 90 },
                new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "الإجمالي", Width = 110 }
            });
            gridCard.Controls.Add(_dgv);

            // ── Action buttons ──────────────────────────────────────
            var actionBar = new Panel
            {
                Left = 0,
                Top = ClientSize.Height - footerHeight,
                Width = ClientSize.Width,
                Height = footerHeight,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.Background,
                Padding = new Padding(AppTheme.LargePadding, 10, AppTheme.LargePadding, 10)
            };
            var btnSave = new Button
            {
                Text = "✓  حفظ الأمر",
                Left = actionBar.Width - 232, Top = 10,
                Width = 204, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            AppTheme.StyleButton(btnSave, true);
            btnSave.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            var btnCancel = new Button
            {
                Text = "إلغاء",
                Left = actionBar.Width - 444, Top = 10,
                Width = 196, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            AppTheme.StyleSecondaryButton(btnCancel, AppTheme.TextSecondary);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            actionBar.Controls.Add(btnSave);
            actionBar.Controls.Add(btnCancel);
            actionBar.Resize += (s, e) =>
            {
                btnSave.Left = actionBar.Width - 220;
                btnCancel.Left = actionBar.Width - 420;
            };

            Controls.Add(gridCard);
            Controls.Add(formCard);
            Controls.Add(actionBar);
            Controls.Add(header);
            header.BringToFront();
            ClientSizeChanged += (_, _) =>
            {
                header.SetBounds(0, 0, ClientSize.Width, headerHeight);
                formCard.SetBounds(AppTheme.DefaultPadding, headerHeight + 6,
                    ClientSize.Width - AppTheme.DefaultPadding * 2, toolbarHeight);
                gridCard.SetBounds(AppTheme.DefaultPadding, headerHeight + toolbarHeight + 12,
                    ClientSize.Width - AppTheme.DefaultPadding * 2,
                    Math.Max(0, ClientSize.Height - headerHeight - toolbarHeight - footerHeight - 18));
                actionBar.SetBounds(0, ClientSize.Height - footerHeight, ClientSize.Width, footerHeight);
            };
        }

        private async System.Threading.Tasks.Task LoadProductsAsync()
        {
            try
            {
                using var ctx = new AlFaridaDbContext();
                var products = await ctx.Products
                    .Where(p => p.IsActive && p.SupplierID == _supplierId)
                    .ToListAsync();
                _cmbProduct.Items.Clear();
                foreach (var p in products)
                    _cmbProduct.Items.Add(new ComboProduct(p.ProductID, p.NameAr));
                if (_cmbProduct.Items.Count > 0) _cmbProduct.SelectedIndex = 0;
            }
            catch { }
        }

        private void BtnAdd_Click(object? s, EventArgs e)
        {
            if (_cmbProduct.SelectedItem == null)
            {
                MessageBox.Show("اختر منتجًا", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(_txtQty.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("كمية غير صحيحة", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(_txtCost.Text, out decimal cost) || cost < 0)
            {
                MessageBox.Show("تكلفة غير صحيحة", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var cp = (ComboProduct)_cmbProduct.SelectedItem!;
            Lines.Add(new PurchaseOrdersForm.PurchaseLine { ProductID = cp.ID, Quantity = qty, UnitCost = cost });
            _dgv.Rows.Add(cp.ID, cp.Name, qty, cost.ToString("N2"), (qty * cost).ToString("N2"));
        }

        private async void BtnReceive_Click(object? s, EventArgs e)
        {
            if (Lines.Count == 0)
            {
                MessageBox.Show("أضف أصنافًا أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using var ctx = new AlFaridaDbContext();
                var po = new PurchaseOrder
                {
                    SupplierID = _supplierId,
                    OrderDate = DateTime.Now,
                    Status = "Received",
                    Items = Lines.Select(l => new PurchaseOrderItem
                    {
                        ProductID = l.ProductID,
                        Quantity = l.Quantity,
                        UnitCost = l.UnitCost
                    }).ToList()
                };
                po.TotalAmount = po.Items.Sum(i => i.Quantity * i.UnitCost);
                ctx.PurchaseOrders.Add(po);
                foreach (var l in Lines)
                {
                    var p = await ctx.Products.FindAsync(l.ProductID);
                    if (p != null)
                    {
                        p.CurrentStock += l.Quantity;
                        if (l.UnitCost > 0) p.CostPrice = l.UnitCost;
                        ctx.StockMovements.Add(new StockMovement
                        {
                            ProductID = l.ProductID,
                            Type = MovementType.StockIn,
                            Quantity = l.Quantity,
                            Reference = $"PO-{po.PurchaseOrderID}",
                            EmployeeID = SessionManager.CurrentUser?.EmployeeID ?? 0,
                            MovementDate = DateTime.Now,
                            Notes = "استلام من أمر شراء"
                        });
                    }
                }
                await ctx.SaveChangesAsync();
                MessageBox.Show($"✓  تم حفظ واستلام أمر الشراء رقم: {po.PurchaseOrderID}", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Lines.Clear();
                _dgv.Rows.Clear();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class ComboProduct
        {
            public int ID { get; }
            public string Name { get; }
            public ComboProduct(int id, string name) { ID = id; Name = name; }
            public override string ToString() => Name;
        }
    }
}
