using System.Drawing;
using System.Windows.Forms;

namespace HotelMaster.UI
{
    public sealed class StatCardPanel : Panel
    {
        private readonly Label lblValue;
        private readonly Label lblTitle;
        private readonly Label lblSubtitle;

        public StatCardPanel(string title, string subtitle, Color accentColor)
        {
            BackColor = AppTheme.Surface;
            Padding = new Padding(20, 16, 20, 16);
            Margin = new Padding(0, 0, 16, 0);
            MinimumSize = new Size(200, 110);

            var accent = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = accentColor
            };

            lblTitle = new Label
            {
                Text = title,
                AutoSize = true,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextSecondary,
                Location = new Point(16, 12)
            };

            lblValue = new Label
            {
                Text = "—",
                AutoSize = true,
                Font = new Font("Segoe UI", 26F, FontStyle.Bold),
                ForeColor = AppTheme.Primary,
                Location = new Point(16, 32)
            };

            lblSubtitle = new Label
            {
                Text = subtitle,
                AutoSize = true,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextSecondary,
                Location = new Point(16, 72)
            };

            Controls.Add(lblSubtitle);
            Controls.Add(lblValue);
            Controls.Add(lblTitle);
            Controls.Add(accent);

            AppTheme.EnableDoubleBuffer(this);
        }

        public void SetValue(string value, string subtitle = null)
        {
            lblValue.Text = value;
            if (subtitle != null)
            {
                lblSubtitle.Text = subtitle;
            }
        }
    }
}
