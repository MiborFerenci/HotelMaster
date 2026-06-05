using System.Drawing;
using System.Windows.Forms;

namespace HotelMaster.UI
{
    public static class AppTheme
    {
        public static readonly Color Primary = Color.FromArgb(30, 58, 95);
        public static readonly Color PrimaryLight = Color.FromArgb(45, 85, 130);
        public static readonly Color Accent = Color.FromArgb(201, 162, 39);
        public static readonly Color Success = Color.FromArgb(25, 135, 84);
        public static readonly Color Danger = Color.FromArgb(220, 53, 69);
        public static readonly Color Muted = Color.FromArgb(108, 117, 125);
        public static readonly Color Surface = Color.White;
        public static readonly Color Background = Color.FromArgb(243, 245, 249);
        public static readonly Color Border = Color.FromArgb(222, 226, 230);
        public static readonly Color TextPrimary = Color.FromArgb(33, 37, 41);
        public static readonly Color TextSecondary = Color.FromArgb(108, 117, 125);
        public static readonly Color SidebarHover = Color.FromArgb(52, 78, 115);
        public static readonly Color SidebarActive = Color.FromArgb(62, 95, 140);

        public static readonly Font FontTitle = new Font("Segoe UI", 18F, FontStyle.Bold);
        public static readonly Font FontHeading = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font FontBody = new Font("Segoe UI", 9.75F);
        public static readonly Font FontSmall = new Font("Segoe UI", 8.75F);
        public static readonly Font FontNav = new Font("Segoe UI", 10F);

        public static Button CreateButton(string text, Color backColor, int width = 110)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = 34,
                Margin = new Padding(0, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static TextBox CreateTextBox()
        {
            return new TextBox
            {
                Font = FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Surface,
                ForeColor = TextPrimary
            };
        }

        public static ComboBox CreateComboBox()
        {
            return new ComboBox
            {
                Font = FontBody,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Surface
            };
        }

        public static void StyleDataGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4);
            grid.ColumnHeadersHeight = 36;
            grid.DefaultCellStyle.Font = FontBody;
            grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 228, 248);
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowTemplate.Height = 32;
            grid.GridColor = Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        public static void EnableDoubleBuffer(Control control)
        {
            typeof(Control).InvokeMember(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                null,
                control,
                new object[] { true });
        }
    }
}
