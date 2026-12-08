using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlFarida.Core.Models;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.UI.Forms.Products
{
    public partial class CategoriesForm : UserControl
    {
        private DataGridView _dgv = new();
        private TextBox _txtSearch = new();

        public CategoriesForm()
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            DoubleBuffered = true;
            BuildUI();
            _ = LoadAsync();
        }

        private void BuildUI()
        {
            var header = AppTheme.CreatePageHeader("🗂  التصنيفات", "إدارة تصنيفات المنتجات");
            var toolbar = AppTheme.CreateToolbar();

            var btnAdd = new Button
            {
                Text = "＋  تصنيف جديد",
                Width = 180,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(3, 1, 3, 1)
            };
            AppTheme.StyleButton(btnAdd, true);
            btnAdd.Click += (s, e) =>
            {
                using var dlg = new CategoryDialog();
                if (dlg.ShowDialog() == DialogResult.OK) _ = LoadAsync();
            };

            var btnRefresh = new Button
            {
                Text = "↻  تحديث",
                Width = 120,
                Height = AppTheme.ButtonHeight,
                Margin = new Padding(3, 1, 3, 1)
            };
            AppTheme.StyleSecondaryButton(btnRefresh, AppTheme.Primary);
            btnRefresh.Width = 120;
            btnRefresh.Height = 38;
            btnRefresh.Click += (s, e) => _ = LoadAsync();

            _txtSearch = new TextBox
            {
                Width = 280,
                Height = AppTheme.InputHeight,
                AutoSize = false,
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                PlaceholderText = "🔍  ابحث عن تصنيف...",
                Margin = new Padding(3, 1, 3, 1)
            };
            _txtSearch.TextChanged += (s, e) => Filter();

            var searchGroup = AppTheme.CreateToolbarGroup(286, DockStyle.Right);
            searchGroup.Controls.Add(_txtSearch);
            var actionGroup = AppTheme.CreateToolbarGroup(330, DockStyle.Left);
            actionGroup.Controls.AddRange(new Control[] { btnAdd, btnRefresh });
            toolbar.Controls.Add(actionGroup);
            toolbar.Controls.Add(searchGroup);

            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "ID",    Visible = false },
                new DataGridViewTextBoxColumn { Name = "Name",  HeaderText = "اسم التصنيف",  FillWeight = 220 },
                new DataGridViewTextBoxColumn { Name = "Notes", HeaderText = "ملاحظات",       FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "Count",HeaderText = "عدد المنتجات", Width = 120 },
                new DataGridViewButtonColumn  { Name = "Edit",  HeaderText = "",             Width = 60, Text = "✏",  UseColumnTextForButtonValue = true },
                new DataGridViewButtonColumn  { Name = "Del",   HeaderText = "",             Width = 60, Text = "🗑", UseColumnTextForButtonValue = true }
            });
            _dgv.CellClick += Dgv_CellClick;

            gridCard.Controls.Add(_dgv);
            Controls.Add(gridCard);
            Controls.Add(toolbar);
            Controls.Add(header);
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            try
            {
                using var ctx = new AlFarida.DAL.Context.AlFaridaDbContext();
                var list = await ctx.Categories.Include(c => c.Products).ToListAsync();
                _dgv.Rows.Clear();
                foreach (var c in list)
                    _dgv.Rows.Add(c.CategoryID, c.NameAr, c.Notes ?? "—",
                        c.Products.Count(p => p.IsActive), "✏", "🗑");
            }
            catch { }
        }

        private void Filter()
        {
            string q = _txtSearch.Text;
            foreach (DataGridViewRow r in _dgv.Rows)
                r.Visible = string.IsNullOrEmpty(q) ||
                    (r.Cells["Name"].Value?.ToString() ?? "").Contains(q);
        }

        private async void Dgv_CellClick(object? s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(_dgv.Rows[e.RowIndex].Cells["ID"].Value);
            string name = _dgv.Rows[e.RowIndex].Cells["Name"].Value?.ToString() ?? "";
            if (e.ColumnIndex == _dgv.Columns["Edit"].Index)
            {
                using var dlg = new CategoryDialog(id, name, _dgv.Rows[e.RowIndex].Cells["Notes"].Value?.ToString() ?? "");
                if (dlg.ShowDialog() == DialogResult.OK) _ = LoadAsync();
            }
            else if (e.ColumnIndex == _dgv.Columns["Del"].Index)
            {
                if (MessageBox.Show($"حذف التصنيف: {name}؟", "تأكيد",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        using var ctx = new AlFarida.DAL.Context.AlFaridaDbContext();
                        var cat = await ctx.Categories.FindAsync(id);
                        if (cat != null)
                        {
                            ctx.Categories.Remove(cat);
                            await ctx.SaveChangesAsync();
                        }
                        _ = LoadAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }

    internal class CategoryDialog : Form
    {
        private readonly int _editId;
        private TextBox _txtName = new();
        private TextBox _txtNotes = new();

        public CategoryDialog(int editId = 0, string name = "", string notes = "")
        {
            _editId = editId;
            Text = editId == 0 ? "إضافة تصنيف" : "تعديل تصنيف";
            Size = new Size(440, 320);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            var header = new Panel
            {
                Height = 56,
                Dock = DockStyle.Top,
                BackColor = AppTheme.Primary
            };
            header.Controls.Add(new Label
            {
                Text = editId == 0 ? "＋  إضافة تصنيف" : "✏  تعديل تصنيف",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontSubhead,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            });

            var body = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(AppTheme.CardPadding) };
            int y = 16;
            body.Controls.Add(new Label
            {
                Text = "اسم التصنيف",
                Left = 20, Top = y, Width = 380, Height = 22,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            });
            _txtName.Left = 20;
            _txtName.Top = y + 24;
            _txtName.Width = 380;
            _txtName.Height = AppTheme.InputHeight;
            _txtName.Text = name;
            AppTheme.StyleTextBox(_txtName);
            _txtName.RightToLeft = RightToLeft.Yes;
            body.Controls.Add(_txtName);
            y += 68;
            body.Controls.Add(new Label
            {
                Text = "ملاحظات",
                Left = 20, Top = y, Width = 380, Height = 22,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            });
            _txtNotes.Left = 20;
            _txtNotes.Top = y + 24;
            _txtNotes.Width = 380;
            _txtNotes.Height = AppTheme.InputHeight;
            _txtNotes.Text = notes;
            AppTheme.StyleTextBox(_txtNotes);
            _txtNotes.RightToLeft = RightToLeft.Yes;
            body.Controls.Add(_txtNotes);
            y += 68;

            var btnSave = new Button
            {
                Text = "✓  حفظ",
                Left = 20, Top = y, Width = 180, Height = 42,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnSave, true);
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text = "إلغاء",
                Left = 220, Top = y, Width = 180, Height = 42,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleSecondaryButton(btnCancel, AppTheme.TextSecondary);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            body.Controls.Add(btnSave);
            body.Controls.Add(btnCancel);

            Controls.Add(body);
            Controls.Add(header);
        }

        private async void BtnSave_Click(object? s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("الاسم مطلوب", "تحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using var ctx = new AlFarida.DAL.Context.AlFaridaDbContext();
                Category cat;
                if (_editId == 0) { cat = new Category(); ctx.Categories.Add(cat); }
                else { cat = await ctx.Categories.FindAsync(_editId) ?? new Category(); ctx.Categories.Update(cat); }
                cat.NameAr = _txtName.Text.Trim();
                cat.Notes = _txtNotes.Text.Trim();
                await ctx.SaveChangesAsync();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
