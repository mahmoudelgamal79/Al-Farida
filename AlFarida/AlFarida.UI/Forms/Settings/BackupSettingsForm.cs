using System;
using System.Drawing;
using System.Windows.Forms;
using AlFarida.BLL.Services;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Settings
{
    /// <summary>Standalone Backup form wrapping BackupService.BackupAsync.</summary>
    public partial class BackupSettingsForm : Form
    {
        private readonly BackupService _svc = new();
        private TextBox _txtFolder = new();
        private Label _lblStatus = new();

        public BackupSettingsForm()
        {
            InitializeComponent();
            Text = "النسخ الاحتياطي";
            Size = new Size(580, 360);
            MinimumSize = new Size(560, 340);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = AppTheme.Background;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            DoubleBuffered = true;
            BuildUI();
        }

        private void BuildUI()
        {
            var header = AppTheme.CreatePageHeader("💾  النسخ الاحتياطي", "حفظ نسخة كاملة من قاعدة البيانات");
            header.Dock = DockStyle.Top;

            var card = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(AppTheme.CardPadding) };
            int y = 20;

            card.Controls.Add(new Label
            {
                Text = "حفظ نسخة احتياطية من قاعدة البيانات",
                Left = 20, Top = y, Width = 500, Height = 28,
                Font = AppTheme.FontSubhead,
                ForeColor = AppTheme.Primary,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            });
            y += 38;
            card.Controls.Add(new Label
            {
                Text = "مجلد الحفظ",
                Left = 20, Top = y, Width = 500, Height = 22,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            });
            y += 24;
            _txtFolder = new TextBox
            {
                Left = 20, Top = y, Width = 420, Height = AppTheme.InputHeight,
                Text = @"C:\Backups\AlFarida",
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary
            };
            var btnBrowse = new Button
            {
                Text = "تصفح",
                Left = 450, Top = y, Width = 70, Height = AppTheme.InputHeight,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleSecondaryButton(btnBrowse, AppTheme.Primary);
            btnBrowse.Click += (s, e) =>
            {
                using var dlg = new FolderBrowserDialog();
                if (dlg.ShowDialog() == DialogResult.OK) _txtFolder.Text = dlg.SelectedPath;
            };
            y += 50;
            var btnBackup = new Button
            {
                Text = "◆  إنشاء نسخة احتياطية الآن",
                Left = 20, Top = y, Width = 280, Height = 44,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnBackup, true);
            btnBackup.Click += async (s, e) =>
            {
                btnBackup.Enabled = false;
                btnBackup.Text = "جاري النسخ...";
                try
                {
                    string file = await _svc.BackupAsync(_txtFolder.Text);
                    _lblStatus.Text = $"✓  تم الحفظ: {file}";
                    _lblStatus.ForeColor = AppTheme.Success;
                    MessageBox.Show($"✓  تم الحفظ:\n{file}", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    _lblStatus.Text = $"✗  خطأ: {ex.Message}";
                    _lblStatus.ForeColor = AppTheme.Danger;
                    MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnBackup.Enabled = true;
                    btnBackup.Text = "◆  إنشاء نسخة احتياطية الآن";
                }
            };
            y += 60;
            _lblStatus = new Label
            {
                Left = 20, Top = y, Width = 500, Height = 60,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                TextAlign = ContentAlignment.TopRight,
                Text = "تُحفظ النسخة بصيغة .bak في المجلد المحدد بالتاريخ والوقت"
            };
            card.Controls.Add(_txtFolder);
            card.Controls.Add(btnBrowse);
            card.Controls.Add(btnBackup);
            card.Controls.Add(_lblStatus);

            Controls.Add(card);
            Controls.Add(header);
        }
    }
}
