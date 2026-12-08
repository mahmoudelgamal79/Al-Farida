using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AlFarida.BLL.Services;
using AlFarida.UI.Forms;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Auth
{
    /// <summary>
    /// Polished login screen matching the Al-Farida design language:
    /// deep forest green full-screen background, centered white rounded
    /// card with brand mark, Arabic labels, RTL.
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly AuthService _auth = new();
        private TextBox _txtUser = new();
        private TextBox _txtPass = new();
        private Button _btnLogin = new();
        private Label _lblError = new();
        private Panel _card = new();
        private Image? _brandLogo;

        public LoginForm()
        {
            Text = "تسجيل الدخول – الفريدة";
            Size = new Size(520, 640);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = AppTheme.Primary;
            DoubleBuffered = true;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BuildUI();
        }

        private void BuildUI()
        {
            try
            {
                string logoPath = System.IO.Path.Combine(AppContext.BaseDirectory, "Resources", "logo.jpg");
                if (System.IO.File.Exists(logoPath))
                    _brandLogo = Image.FromFile(logoPath);
            }
            catch (Exception ex)
            {
                AlFarida.UI.Helpers.AppLogger.Log(ex, "LoginForm.LoadBrandLogo");
            }

            // ── Background gradient ────────────────────────────────
            Paint += (s, e) =>
            {
                using var grad = new LinearGradientBrush(
                    ClientRectangle, AppTheme.PrimaryDark, AppTheme.Primary,
                    LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(grad, ClientRectangle);
                // Subtle decorative circles
                using var deco = new SolidBrush(Color.FromArgb(20, Color.White));
                e.Graphics.FillEllipse(deco, -60, -60, 220, 220);
                e.Graphics.FillEllipse(deco, Width - 140, Height - 140, 240, 240);
            };

            // ── Login card ────────────────────────────────────────
            _card = new Panel
            {
                Width = 380,
                Height = 480,
                BackColor = AppTheme.Surface,
                Left = (Width - 380) / 2,
                Top = 70
            };
            _card.Paint += CardPaint;

            // ── Brand mark inside card ─────────────────────────────
            var brandPanel = new Panel
            {
                Width = 320,
                Height = 82,
                Left = 30,
                Top = 28,
                BackColor = Color.Transparent
            };
            brandPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                // Center a larger logo without adjacent brand text.
                float logoWidth = 190, logoHeight = 70;
                float x = (brandPanel.Width - logoWidth) / 2f;
                float y = (brandPanel.Height - logoHeight) / 2f;
                using var markPath = AppTheme.GetRoundedPath(new Rectangle((int)x, (int)y, (int)logoWidth, (int)logoHeight), 12);
                using var markBrush = new SolidBrush(AppTheme.Primary);
                g.FillPath(markBrush, markPath);
                if (_brandLogo != null)
                {
                    var source = new RectangleF(_brandLogo.Width * .04f, _brandLogo.Height * .30f,
                        _brandLogo.Width * .92f, _brandLogo.Height * .35f);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(_brandLogo, new RectangleF(x + 6, y + 6, logoWidth - 12, logoHeight - 12),
                        source, GraphicsUnit.Pixel);
                }
                else
                {
                    using var monoFont = new Font("Tahoma", 30f, FontStyle.Bold);
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("ف", monoFont, Brushes.White, new RectangleF(x, y, logoWidth, logoHeight), sf);
                }
            };
            _card.Controls.Add(brandPanel);

            // ── Title ──────────────────────────────────────────────
            _card.Controls.Add(new Label
            {
                Text = "تسجيل الدخول",
                Width = 320,
                Height = 32,
                Left = 30,
                Top = 118,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = AppTheme.FontHeading,
                ForeColor = AppTheme.TextPrimary,
                BackColor = Color.Transparent
            });
            _card.Controls.Add(new Label
            {
                Text = "أدخل بياناتك للوصول إلى نظام نقطة البيع",
                Width = 320,
                Height = 22,
                Left = 30,
                Top = 152,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                BackColor = Color.Transparent
            });

            // ── Username ───────────────────────────────────────────
            _card.Controls.Add(new Label
            {
                Text = "اسم المستخدم",
                Width = 320, Height = 22,
                Left = 30, Top = 188,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            });
            _txtUser = new TextBox
            {
                Width = 320,
                Height = AppTheme.InputHeight,
                Left = 30,
                Top = 212,
                Text = "admin",
                RightToLeft = RightToLeft.Yes,
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary
            };
            _card.Controls.Add(_txtUser);

            // ── Password ───────────────────────────────────────────
            _card.Controls.Add(new Label
            {
                Text = "كلمة المرور",
                Width = 320, Height = 22,
                Left = 30, Top = 262,
                TextAlign = ContentAlignment.MiddleRight,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            });
            _txtPass = new TextBox
            {
                Width = 320,
                Height = AppTheme.InputHeight,
                Left = 30,
                Top = 286,
                Text = "",
                RightToLeft = RightToLeft.Yes,
                Font = AppTheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.TextPrimary,
                UseSystemPasswordChar = true
            };
            _card.Controls.Add(_txtPass);

            // ── Error label ────────────────────────────────────────
            _lblError = new Label
            {
                Width = 320,
                Height = 24,
                Left = 30,
                Top = 332,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.Danger,
                BackColor = Color.Transparent,
                Visible = false
            };
            _card.Controls.Add(_lblError);

            // ── Login button ───────────────────────────────────────
            _btnLogin = new Button
            {
                Text = "دخول  ◆",
                Width = 320,
                Height = 48,
                Left = 30,
                Top = 364,
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.Region = AppTheme.GetRoundedRegion(_btnLogin.ClientRectangle, AppTheme.ButtonRadius);
            _btnLogin.Resize += (s, e) => _btnLogin.Region = AppTheme.GetRoundedRegion(_btnLogin.ClientRectangle, AppTheme.ButtonRadius);
            _btnLogin.Click += BtnLogin_Click;
            _card.Controls.Add(_btnLogin);

            // ── Version ────────────────────────────────────────────
            _card.Controls.Add(new Label
            {
                Text = "v1.0  ◆  الفريدة © 2026",
                Width = 320,
                Height = 20,
                Left = 30,
                Top = 440,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                BackColor = Color.Transparent
            });

            Controls.Add(_card);
            AcceptButton = _btnLogin;
        }

        private static void CardPaint(object? s, PaintEventArgs e)
        {
            if (s is not Panel p) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
            // Soft shadow
            var shadowRect = new Rectangle(0, 3, p.Width, p.Height);
            using (var shadowPath = AppTheme.GetRoundedPath(shadowRect, AppTheme.CardRadius))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(40, Color.Black)))
                g.FillPath(shadowBrush, shadowPath);
            // Body
            using (var path = AppTheme.GetRoundedPath(r, AppTheme.CardRadius))
            using (var brush = new SolidBrush(AppTheme.Surface))
                g.FillPath(brush, path);
            // Border
            using var pen = new Pen(AppTheme.Border);
            using var borderPath = AppTheme.GetRoundedPath(r, AppTheme.CardRadius);
            g.DrawPath(pen, borderPath);
        }

        private async void BtnLogin_Click(object? s, EventArgs e)
        {
            _lblError.Visible = false;
            _btnLogin.Enabled = false;
            _btnLogin.Text = "جاري التحقق...";

            try
            {
                AlFarida.UI.Helpers.AppLogger.Log($"Login attempt: user='{_txtUser.Text.Trim()}'");

                var user = await _auth.LoginAsync(_txtUser.Text.Trim(), _txtPass.Text);
                if (user != null)
                {
                    AlFarida.UI.Helpers.AppLogger.Log($"Login OK for user id={user.EmployeeID} username='{user.Username}' role={user.Role}");

                    // ── Construct MainShell ─────────────────────────
                    MainShell shell;
                    try
                    {
                        shell = new MainShell();
                        AlFarida.UI.Helpers.AppLogger.Log("MainShell constructed successfully.");
                    }
                    catch (Exception cex)
                    {
                        AlFarida.UI.Helpers.AppLogger.Log(cex, "MainShell constructor");
                        MessageBox.Show(
                            "تعذّر فتح الشاشة الرئيسية.\n" + cex.Message + "\n\n" +
                            "راجع ملف السجل: AlFarida.log",
                            "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return; // keep login open
                    }

                    // ── Wire MainShell close → exit the entire app ──
                    // (because we use Hide() below, the LoginForm stays alive
                    //  so Application.Run keeps running; MainShell.FormClosed
                    //  is the new "exit trigger".)
                    shell.FormClosed += (sender, args) =>
                    {
                        AlFarida.UI.Helpers.AppLogger.Log("MainShell closed — calling Application.Exit().");
                        Application.Exit();
                    };

                    // ── Show MainShell and hide the login ───────────
                    shell.Show();
                    AlFarida.UI.Helpers.AppLogger.Log("MainShell.Show() called.");
                    Hide();
                    AlFarida.UI.Helpers.AppLogger.Log("LoginForm hidden.");
                }
                else
                {
                    AlFarida.UI.Helpers.AppLogger.Log("Login failed (invalid credentials).");
                    _lblError.Text = "⚠  بيانات الدخول غير صحيحة";
                    _lblError.Visible = true;
                }
            }
            catch (Exception ex)
            {
                AlFarida.UI.Helpers.AppLogger.Log(ex, "BtnLogin_Click");
                MessageBox.Show("خطأ أثناء تسجيل الدخول.\n" + ex.Message + "\n\n" +
                                "راجع ملف السجل: AlFarida.log",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnLogin.Enabled = true;
                _btnLogin.Text = "دخول  ◆";
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Only call Application.Exit() if the user explicitly closed the
            // LoginForm WITHOUT logging in (i.e., MainShell was never shown).
            // After successful login we Hide() the LoginForm instead of Close(),
            // so this OnFormClosed only fires when the user truly wants to exit.
            base.OnFormClosed(e);
            if (Application.OpenForms.Count == 0)
            {
                AlFarida.UI.Helpers.AppLogger.Log("LoginForm closed with no other forms open — exiting.");
                Application.Exit();
            }
        }
    }
}
