using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HotelMaster.UI
{
    public class CrudTabPanel : Panel
    {
        private object gridDataSource;

        public DataGridView Grid { get; }
        public Panel EditorPanel { get; }
        public FlowLayoutPanel Toolbar { get; }
        public TextBox TxtSearch { get; }

        public Button BtnRefresh { get; }
        public Button BtnNew { get; }
        public Button BtnSave { get; }
        public Button BtnDelete { get; }
        public Button BtnClear { get; }

        public CrudTabPanel()
        {
            Dock = DockStyle.Fill;
            Padding = new Padding(16);
            BackColor = AppTheme.Background;

            Toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 8, 0, 0),
                WrapContents = false,
                BackColor = Color.Transparent
            };

            BtnRefresh = AppTheme.CreateButton("Оновити", AppTheme.Muted);
            BtnNew = AppTheme.CreateButton("Новий", AppTheme.Primary);
            BtnSave = AppTheme.CreateButton("Зберегти", AppTheme.Success);
            BtnDelete = AppTheme.CreateButton("Видалити", AppTheme.Danger);
            BtnClear = AppTheme.CreateButton("Очистити", Color.FromArgb(73, 80, 87));

            Toolbar.Controls.AddRange(new Control[]
            {
                BtnRefresh, BtnNew, BtnSave, BtnDelete, BtnClear
            });

            var searchPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(0, 0, 0, 8),
                BackColor = Color.Transparent
            };

            var lblSearch = new Label
            {
                Text = "Пошук",
                AutoSize = true,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextSecondary,
                Location = new Point(0, 2)
            };

            TxtSearch = AppTheme.CreateTextBox();
            TxtSearch.Location = new Point(52, 0);
            TxtSearch.Width = 280;
            TxtSearch.Height = 28;
            TxtSearch.TextChanged += (s, e) => ApplySearchFilter();

            searchPanel.Controls.Add(TxtSearch);
            searchPanel.Controls.Add(lblSearch);

            Grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            AppTheme.StyleDataGrid(Grid);

            var editorHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = AppTheme.Primary,
                Padding = new Padding(16, 10, 16, 10)
            };

            var lblEditor = new Label
            {
                Text = "Картка запису",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = AppTheme.FontHeading,
                TextAlign = ContentAlignment.MiddleLeft
            };
            editorHeader.Controls.Add(lblEditor);

            EditorPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 12, 16, 16),
                BackColor = AppTheme.Surface,
                AutoScroll = true
            };

            var editorShell = new Panel
            {
                Dock = DockStyle.Right,
                Width = 320,
                BackColor = AppTheme.Surface
            };

            var editorBorder = new Panel { Dock = DockStyle.Left, Width = 1, BackColor = AppTheme.Border };

            editorShell.Controls.Add(editorHeader);
            editorShell.Controls.Add(editorBorder);
            editorShell.Controls.Add(EditorPanel);

            EditorPanel.BringToFront();

            var gridShell = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Surface,
                Padding = new Padding(12)
            };
            gridShell.Controls.Add(Grid);
            gridShell.Controls.Add(searchPanel);

            var content = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Background };
            content.Controls.Add(gridShell);
            content.Controls.Add(editorShell);

            Controls.Add(content);
            Controls.Add(Toolbar);

            AppTheme.EnableDoubleBuffer(this);
        }

        public void SetGridData(object dataSource)
        {
            gridDataSource = dataSource;
            Grid.DataSource = dataSource;
            TxtSearch.Clear();
        }

        private void ApplySearchFilter()
        {
            if (gridDataSource == null)
            {
                return;
            }

            var filter = TxtSearch.Text.Trim();
            if (string.IsNullOrEmpty(filter))
            {
                Grid.DataSource = gridDataSource;
                return;
            }

            if (gridDataSource is System.Collections.IEnumerable enumerable)
            {
                var list = enumerable.Cast<object>().ToList();
                if (list.Count == 0)
                {
                    return;
                }

                var filtered = list.Where(row => RowMatchesFilter(row, filter)).ToList();
                Grid.DataSource = filtered;
            }
        }

        private static bool RowMatchesFilter(object row, string filter)
        {
            var lower = filter.ToLowerInvariant();
            foreach (var prop in row.GetType().GetProperties())
            {
                var val = prop.GetValue(row, null);
                if (val != null && val.ToString().ToLowerInvariant().Contains(lower))
                {
                    return true;
                }
            }

            return false;
        }

        public Label AddLabel(string text, int top)
        {
            var lbl = new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(0, top),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = AppTheme.Primary
            };
            EditorPanel.Controls.Add(lbl);
            return lbl;
        }

        public T AddControl<T>(T control, int top) where T : Control
        {
            control.Location = new Point(0, top);
            control.Width = EditorPanel.ClientSize.Width - 32;
            control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            if (control is TextBox tb)
            {
                tb.Height = 28;
            }
            else if (control is ComboBox cb)
            {
                cb.Height = 28;
            }

            EditorPanel.Controls.Add(control);
            return control;
        }
    }
}
