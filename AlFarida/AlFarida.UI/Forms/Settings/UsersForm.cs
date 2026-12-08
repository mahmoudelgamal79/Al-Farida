using System;
using System.Drawing;
using System.Windows.Forms;
using AlFarida.Core.Enums;
using AlFarida.DAL.Context;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.UI.Forms.Settings
{
    /// <summary>Standalone Users management form.</summary>
    public partial class UsersForm : Form
    {
        private DataGridView _dgv = new();

        public UsersForm()
        {
            InitializeComponent();
            Text = "إدارة المستخدمين";
            Size = new Size(1000, 620);
            MinimumSize = new Size(800, 480);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            DoubleBuffered = true;
            BuildUI();
            _ = LoadUsersAsync();
        }

        private void BuildUI()
        {
            var header = AppTheme.CreatePageHeader("👤  إدارة المستخدمين", "إنشاء وتعديل وحذف حسابات الموظفين");
            header.Dock = DockStyle.Top;

            var toolbar = AppTheme.CreateToolbar();
            var btnAdd = new Button
            {
                Text = "＋  مستخدم جديد",
                Width = 195, Height = AppTheme.ButtonHeight,
                Margin = new Padding(3, 1, 3, 1)
            };
            AppTheme.StyleButton(btnAdd, true);
            btnAdd.Click += (s, e) =>
            {
                using var dlg = new AddUserDialog();
                dlg.ShowDialog();
                _ = LoadUsersAsync();
            };
            var btnRefresh = new Button
            {
                Text = "↻  تحديث",
                Width = 120, Height = AppTheme.ButtonHeight,
                Margin = new Padding(3, 1, 3, 1)
            };
            AppTheme.StyleSecondaryButton(btnRefresh, AppTheme.Primary);
            btnRefresh.Width = 120;
            btnRefresh.Height = 38;
            btnRefresh.Click += (s, e) => _ = LoadUsersAsync();
            var actionGroup = AppTheme.CreateToolbarGroup(327, DockStyle.Right);
            actionGroup.Controls.AddRange(new Control[] { btnAdd, btnRefresh });
            toolbar.Controls.Add(actionGroup);

            var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(_dgv);
            _dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "ID",     Visible = false },
                new DataGridViewTextBoxColumn { Name = "Name",   HeaderText = "الاسم",          FillWeight = 200 },
                new DataGridViewTextBoxColumn { Name = "User",   HeaderText = "اسم المستخدم", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Role",   HeaderText = "الدور",         Width = 110 },
                new DataGridViewTextBoxColumn { Name = "Active", HeaderText = "نشط",            Width = 70 },
                new DataGridViewButtonColumn  { Name = "Edit",   HeaderText = "",              Width = 60, Text = "✏",  UseColumnTextForButtonValue = true },
                new DataGridViewButtonColumn  { Name = "Del",    HeaderText = "",              Width = 60, Text = "🗑", UseColumnTextForButtonValue = true }
            });
            _dgv.CellClick += Dgv_CellClick;
            gridCard.Controls.Add(_dgv);
            Controls.Add(gridCard);
            Controls.Add(toolbar);
            Controls.Add(header);
        }

        private async System.Threading.Tasks.Task LoadUsersAsync()
        {
            try
            {
                using var ctx = new AlFaridaDbContext();
                var list = await ctx.Employees.ToListAsync();
                _dgv.Rows.Clear();
                foreach (var e in list)
                {
                    string role = e.Role switch
                    { UserRole.Admin => "مدير عام", UserRole.Manager => "مدير", UserRole.Cashier => "كاشير", _ => "موظف" };
                    _dgv.Rows.Add(e.EmployeeID, e.FullNameAr, e.Username, role, e.IsActive ? "✓" : "—", "✏", "🗑");
                }
            }
            catch { }
        }

        private async void Dgv_CellClick(object? s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(_dgv.Rows[e.RowIndex].Cells["ID"].Value);
            if (e.ColumnIndex == _dgv.Columns["Edit"].Index)
            {
                using var dlg = new AddUserDialog(id);
                dlg.ShowDialog();
                _ = LoadUsersAsync();
            }
            else if (e.ColumnIndex == _dgv.Columns["Del"].Index)
            {
                if (MessageBox.Show("تأكيد حذف المستخدم؟", "تأكيد",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                try
                {
                    using var ctx = new AlFaridaDbContext();
                    var emp = await ctx.Employees.FindAsync(id);
                    if (emp != null)
                    {
                        ctx.Employees.Remove(emp);
                        await ctx.SaveChangesAsync();
                    }
                    _ = LoadUsersAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
