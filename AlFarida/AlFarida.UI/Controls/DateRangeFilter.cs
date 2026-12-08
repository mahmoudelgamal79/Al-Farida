using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AlFarida.UI.Themes;

namespace AlFarida.UI.Controls
{
    /// <summary>A consistently styled right-to-left date range filter for reports.</summary>
    public sealed class DateRangeFilter : UserControl
    {
        private readonly DateTimePicker _from = new();
        private readonly DateTimePicker _to = new();

        public event EventHandler<DateRangeSelectedEventArgs>? ApplyRequested;

        public DateTime FromDate
        {
            get => _from.Value.Date;
            set => _from.Value = value.Date;
        }

        public DateTime ToDate
        {
            get => _to.Value.Date;
            set => _to.Value = value.Date;
        }

        public DateRangeFilter()
        {
            Width = 600;
            Height = 40;
            MinimumSize = new Size(600, 40);
            BackColor = Color.Transparent;
            RightToLeft = RightToLeft.Yes;
            Margin = Padding.Empty;

            _from.Value = DateTime.Today.AddDays(-30);
            _to.Value = DateTime.Today;

            var fromLabel = CreateRangeLabel("من", 34);
            var toLabel = CreateRangeLabel("إلى", 38);
            var fromPicker = CreateDatePickerHost(_from);
            var toPicker = CreateDatePickerHost(_to);
            fromLabel.Location = new Point(560, 0);
            fromPicker.Location = new Point(370, 2);
            toLabel.Location = new Point(326, 0);
            toPicker.Location = new Point(136, 2);
            var applyButton = new Button
            {
                Text = "عرض",
                Width = 110,
                Height = 34,
                Location = new Point(20, 4),
                Margin = new Padding(4, 1, 4, 1),
                AccessibleName = "عرض النتائج حسب الفترة"
            };
            AppTheme.StyleButton(applyButton, true);
            applyButton.Height = 34;
            applyButton.Location = new Point(20, 4);
            applyButton.Click += (s, e) => ApplyRange();

            Controls.AddRange(new Control[] { fromLabel, fromPicker, toLabel, toPicker, applyButton });
        }

        private static Label CreateRangeLabel(string text, int width) => new()
        {
            Text = text,
            Width = width,
            Height = 40,
            Margin = new Padding(3, 0, 3, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = AppTheme.FontBodyBold,
            ForeColor = AppTheme.TextSecondary,
            BackColor = Color.Transparent
        };

        private static Panel CreateDatePickerHost(DateTimePicker picker)
        {
            var host = new Panel
            {
                Width = 184,
                Height = 36,
                Margin = new Padding(4, 1, 4, 1),
                Padding = new Padding(5, 0, 5, 0),
                BackColor = AppTheme.Surface
            };
            picker.Dock = DockStyle.Fill;
            picker.AutoSize = false;
            picker.Height = 34;
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "dd/MM/yyyy";
            picker.Font = AppTheme.FontBodyBold;
            picker.RightToLeft = RightToLeft.No;
            picker.CalendarFont = AppTheme.FontBody;
            picker.CalendarMonthBackground = AppTheme.Surface;
            picker.CalendarForeColor = AppTheme.TextPrimary;
            picker.Margin = Padding.Empty;
            host.Controls.Add(picker);
            host.Paint += (s, e) =>
            {
                var panel = (Panel)s!;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = AppTheme.GetRoundedPath(new Rectangle(0, 0, panel.Width - 1, panel.Height - 1), 7);
                using var pen = new Pen(AppTheme.Border);
                e.Graphics.DrawPath(pen, path);
            };
            host.Resize += (s, e) =>
            {
                var panel = (Panel)s!;
                using var path = AppTheme.GetRoundedPath(panel.ClientRectangle, 7);
                panel.Region = new Region(path);
            };
            return host;
        }

        private void ApplyRange()
        {
            if (FromDate > ToDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.", "فترة غير صحيحة",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ApplyRequested?.Invoke(this, new DateRangeSelectedEventArgs(FromDate, ToDate));
        }
    }

    public sealed class DateRangeSelectedEventArgs : EventArgs
    {
        public DateTime From { get; }
        public DateTime To { get; }

        public DateRangeSelectedEventArgs(DateTime from, DateTime to)
        {
            From = from;
            To = to;
        }
    }
}
