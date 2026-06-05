using System.Drawing;
using System.Windows.Forms;

namespace HotelMaster.UI
{
    public sealed class DashboardView : Panel
    {
        public StatCardPanel CardRooms { get; }
        public StatCardPanel CardAvailable { get; }
        public StatCardPanel CardBookings { get; }
        public StatCardPanel CardGuests { get; }

        public DashboardView()
        {
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;
            Padding = new Padding(24);
            AutoScroll = true;

            var lblWelcome = new Label
            {
                Text = "Огляд готелю",
                AutoSize = true,
                Font = AppTheme.FontTitle,
                ForeColor = AppTheme.Primary,
                Location = new Point(24, 24)
            };

            var lblDesc = new Label
            {
                Text = "Ключові показники на сьогодні",
                AutoSize = true,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                Location = new Point(24, 58)
            };

            var cards = new FlowLayoutPanel
            {
                Location = new Point(24, 96),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent
            };

            CardRooms = new StatCardPanel("Номери", "Усього в каталозі", AppTheme.Primary);
            CardAvailable = new StatCardPanel("Вільні", "Готові до заселення", AppTheme.Success);
            CardBookings = new StatCardPanel("Бронювання", "Активні (не скасовані)", AppTheme.Accent);
            CardGuests = new StatCardPanel("Гості", "У базі даних", AppTheme.PrimaryLight);

            CardRooms.Size = new Size(240, 120);
            CardAvailable.Size = new Size(240, 120);
            CardBookings.Size = new Size(240, 120);
            CardGuests.Size = new Size(240, 120);

            cards.Controls.AddRange(new Control[]
            {
                CardRooms, CardAvailable, CardBookings, CardGuests
            });

            var panelHint = new Panel
            {
                Location = new Point(24, 240),
                Size = new Size(800, 120),
                BackColor = AppTheme.Surface,
                Padding = new Padding(20)
            };

            var lblHintTitle = new Label
            {
                Text = "Швидкий старт",
                Dock = DockStyle.Top,
                Height = 24,
                Font = AppTheme.FontHeading,
                ForeColor = AppTheme.Primary
            };

            var lblHint = new Label
            {
                Text = "• Оберіть розділ у меню зліва для роботи з номерами, гостями та бронюваннями.\r\n" +
                       "• Для нового запису натисніть «Новий», заповніть форму справа та «Зберегти».\r\n" +
                       "• Використовуйте пошук над таблицею для швидкого фільтрування рядків.",
                Dock = DockStyle.Fill,
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary
            };

            panelHint.Controls.Add(lblHint);
            panelHint.Controls.Add(lblHintTitle);

            Controls.Add(panelHint);
            Controls.Add(cards);
            Controls.Add(lblDesc);
            Controls.Add(lblWelcome);

            AppTheme.EnableDoubleBuffer(this);
        }
    }
}
