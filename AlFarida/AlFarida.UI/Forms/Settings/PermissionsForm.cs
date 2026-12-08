using System;
using System.Drawing;
using System.Windows.Forms;
using AlFarida.BLL.Managers;
using AlFarida.Core.Enums;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Settings
{
    /// <summary>Displays the role-permission matrix used by PermissionManager.</summary>
    public partial class PermissionsForm : Form
    {
        public PermissionsForm()
        {
            InitializeComponent();
            Text = "الصلاحيات";
            Size = new Size(760, 540);
            MinimumSize = new Size(640, 440);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            DoubleBuffered = true;
            BuildUI();
        }

        private void BuildUI()
        {
            var header = AppTheme.CreatePageHeader("🔒  مصفوفة الصلاحيات", "صلاحيات كل دور داخل النظام");
            header.Dock = DockStyle.Top;

            var card = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(0) };
            var dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = AppTheme.Surface };
            AppTheme.StyleDataGrid(dgv);
            dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "Permission", HeaderText = "الصلاحية",          FillWeight = 220 },
                new DataGridViewTextBoxColumn { Name = "Admin",      HeaderText = "مدير عام",   Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Manager",    HeaderText = "مدير",         Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Cashier",    HeaderText = "كاشير",        Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Employee",   HeaderText = "موظف",         Width = 100 }
            });
            var rows = new[]
            {
                ("الوصول إلى نقطة البيع",          Can(UserRole.Admin),      Can(UserRole.Manager),  Can(UserRole.Cashier), Cannot()),
                ("إضافة منتج جديد",                  Can(UserRole.Admin),      Can(UserRole.Manager),  Cannot(),             Cannot()),
                ("حذف منتج",                       Can(UserRole.Admin),      Cannot(),               Cannot(),             Cannot()),
                ("عرض التقارير",                   Can(UserRole.Admin),      Can(UserRole.Manager),  Cannot(),             Cannot()),
                ("إدارة المستخدمين",                Can(UserRole.Admin),      Cannot(),               Cannot(),             Cannot()),
                ("تعديل الإعدادات",                 Can(UserRole.Admin),      Cannot(),               Cannot(),             Cannot()),
                ("إنشاء فاتورة بيع",                Can(UserRole.Admin),      Can(UserRole.Manager),  Can(UserRole.Cashier), Cannot()),
                ("إرجاع بضاعة",                   Can(UserRole.Admin),      Can(UserRole.Manager),  Can(UserRole.Cashier), Cannot()),
                ("تعديل المخزون",                  Can(UserRole.Admin),      Can(UserRole.Manager),  Can(UserRole.Cashier), Cannot())
            };
            foreach (var r in rows)
                dgv.Rows.Add(r.Item1, r.Item2, r.Item3, r.Item4, r.Item5);
            dgv.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex > 0)
                {
                    string? v = e.Value?.ToString();
                    if (e.CellStyle is { } style)
                    {
                        style.ForeColor = v == "✓" ? AppTheme.Success : AppTheme.TextMuted;
                        style.Font = AppTheme.FontSubhead;
                    }
                }
            };
            card.Controls.Add(dgv);

            var note = new Label
            {
                Height = 36,
                Dock = DockStyle.Bottom,
                BackColor = AppTheme.Primary,
                ForeColor = AppTheme.AccentMuted,
                Font = AppTheme.FontSmall,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(AppTheme.LargePadding, 0, AppTheme.LargePadding, 0),
                Text = "الصلاحيات مُطبّقة داخل التطبيق عبر PermissionManager ولا يمكن تعديلها من هنا."
            };
            card.Controls.Add(note);

            Controls.Add(card);
            Controls.Add(header);
        }

        private static string Can(UserRole r) =>
            SessionManager.CurrentUser?.Role == r || SessionManager.CurrentUser?.Role == UserRole.Admin ? "✓" : "—";
        private static string Cannot() => "—";
    }
}
