using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using AlFarida.BLL.Services;
using AlFarida.Core.DTOs;
using AlFarida.UI.Controls;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Forms.Reports
{
    /// <summary>Full-screen analytics view with KPIs and a weekly sales chart.</summary>
    public partial class DashboardAnalyticsForm : Form
    {
        private readonly DashboardService _svc = new();
        private DashboardDTO? _data;
        private DashboardCard[] _kpiCards = new DashboardCard[4];

        public DashboardAnalyticsForm()
        {
            InitializeComponent();
            Text = "الفريدة – تحليلات لوحة التحكم";
            Size = new Size(1200, 760);
            MinimumSize = new Size(1024, 640);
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
            var header = AppTheme.CreatePageHeader("📊  تحليلات لوحة التحكم", "نظرة موسّعة على المؤشرات الرئيسية");
            header.Dock = DockStyle.Top;

            var body = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Background, Padding = new Padding(AppTheme.LargePadding) };

            var kpiStrip = new Panel { Height = 130, Dock = DockStyle.Top, BackColor = Color.Transparent, Padding = new Padding(0, 0, 0, AppTheme.CardGap) };
            for (int i = 0; i < 4; i++)
            {
                _kpiCards[i] = new DashboardCard
                {
                    Width = 0,
                    Dock = DockStyle.None,
                    Margin = Padding.Empty
                };
                kpiStrip.Controls.Add(_kpiCards[i]);
            }
            void LayoutKpiCards()
            {
                int available = kpiStrip.ClientSize.Width - kpiStrip.Padding.Left - kpiStrip.Padding.Right;
                int gap = AppTheme.CardGap;
                int cardWidth = Math.Max(0, (available - gap * (_kpiCards.Length - 1)) / _kpiCards.Length);
                int cardHeight = Math.Max(0, kpiStrip.ClientSize.Height - kpiStrip.Padding.Top - kpiStrip.Padding.Bottom);
                for (int i = 0; i < _kpiCards.Length; i++)
                {
                    int x = kpiStrip.ClientSize.Width - kpiStrip.Padding.Right - cardWidth - i * (cardWidth + gap);
                    _kpiCards[i].Bounds = new Rectangle(x, kpiStrip.Padding.Top, cardWidth, cardHeight);
                }
            }
            kpiStrip.Resize += (s, e) => LayoutKpiCards();
            LayoutKpiCards();
            // Set tags
            _kpiCards[0].Tag = "sales_today";
            _kpiCards[1].Tag = "profit_today";
            _kpiCards[2].Tag = "invoices_today";
            _kpiCards[3].Tag = "debt_total";

            var chartCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(AppTheme.CardPadding) };
            chartCard.Paint += ChartPanel_Paint;

            body.Controls.Add(chartCard);
            body.Controls.Add(kpiStrip);

            Controls.Add(body);
            Controls.Add(header);
        }

        private void ChartPanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var titleFont = new Font("Segoe UI", 12f, FontStyle.Bold);
            g.DrawString("◆  مبيعات آخر 7 أيام", titleFont,
                new SolidBrush(AppTheme.TextPrimary), new RectangleF(16, 8, 400, 30));
            if (_data == null || _data.WeeklySales.Count == 0) return;
            var card = (Control)sender!;
            int titleH = 40;
            const int labelBandHeight = 24;
            var plot = new Rectangle(AppTheme.CardPadding, titleH + 12,
                card.Width - AppTheme.CardPadding * 2,
                card.Height - titleH - AppTheme.CardPadding - 20 - labelBandHeight);
            g.DrawRectangle(new Pen(AppTheme.Border), plot);
            decimal maxVal = Math.Max(0.0001m, _data.WeeklySales.Max(p => p.Value));
            int n = _data.WeeklySales.Count;
            if (n < 2) return;
            float stepX = (float)plot.Width / (n - 1);
            var pts = new PointF[n];
            for (int i = 0; i < n; i++)
            {
                float x = plot.Left + i * stepX;
                float y = plot.Bottom - (float)(_data.WeeklySales[i].Value / maxVal) * plot.Height;
                pts[i] = new PointF(x, y);
            }
            // Area fill
            var areaPath = new GraphicsPath();
            areaPath.AddLine(pts[0], new PointF(pts[0].X, plot.Bottom));
            for (int i = 1; i < n; i++) areaPath.AddLine(pts[i - 1], pts[i]);
            areaPath.AddLine(pts[n - 1], new PointF(pts[n - 1].X, plot.Bottom));
            areaPath.CloseFigure();
            using (var areaBrush = new LinearGradientBrush(plot,
                Color.FromArgb(120, AppTheme.SuccessLight),
                Color.FromArgb(30, AppTheme.SuccessLight), 90f))
                g.FillPath(areaBrush, areaPath);
            // Line
            using var linePen = new Pen(AppTheme.PrimaryLight, 3);
            g.DrawLines(linePen, pts);
            // Dots + labels
            using var dotBrush = new SolidBrush(AppTheme.Primary);
            using var labelFont = AppTheme.FontSmall;
            using var labelBrush = new SolidBrush(AppTheme.TextMuted);
            using var labelFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Near,
                FormatFlags = StringFormatFlags.NoWrap
            };
            float labelWidth = Math.Min(72f, stepX);
            for (int i = 0; i < n; i++)
            {
                g.FillEllipse(dotBrush, pts[i].X - 4, pts[i].Y - 4, 8, 8);
                var lbl = _data.WeeklySales[i].Label;
                float labelX = Math.Clamp(pts[i].X - labelWidth / 2, plot.Left, plot.Right - labelWidth);
                var labelRect = new RectangleF(labelX, plot.Bottom + 4, labelWidth, labelBandHeight - 4);
                g.DrawString(lbl, labelFont, labelBrush, labelRect, labelFormat);
            }
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            try
            {
                _data = await _svc.GetDashboardAsync();
                PopulateKpis();
                Invalidate(true);
            }
            catch { }
        }

        private void PopulateKpis()
        {
            if (_data == null) return;
            foreach (var card in _kpiCards)
            {
                switch ((string)card.Tag!)
                {
                    case "sales_today":
                        card.CardTitle = "مبيعات اليوم";
                        card.KPIValue = _data.TodaySales.ToString("N2") + " ج";
                        card.SubText = $"+{_data.TodayInvoices} فاتورة";
                        card.AccentColor = AppTheme.Success;
                        card.Icon = "💰";
                        break;
                    case "profit_today":
                        card.CardTitle = "أرباح اليوم";
                        card.KPIValue = _data.TodayProfit.ToString("N2") + " ج";
                        card.SubText = "صافي الربح";
                        card.AccentColor = AppTheme.PrimaryLight;
                        card.Icon = "📈";
                        break;
                    case "invoices_today":
                        card.CardTitle = "فواتير اليوم";
                        card.KPIValue = _data.TodayInvoices.ToString();
                        card.SubText = "عدد العمليات";
                        card.AccentColor = AppTheme.Info;
                        card.Icon = "🧾";
                        break;
                    case "debt_total":
                        card.CardTitle = "إجمالي الديون";
                        card.KPIValue = _data.TotalDebt.ToString("N2") + " ج";
                        card.SubText = _data.TotalDebt > 0 ? "⚠ يتطلب متابعة" : "✓ الحالة جيدة";
                        card.AccentColor = AppTheme.Danger;
                        card.Icon = "💳";
                        break;
                }
                card.Invalidate();
            }
        }

        protected override void OnResize(EventArgs e) { base.OnResize(e); Invalidate(); }
    }
}
