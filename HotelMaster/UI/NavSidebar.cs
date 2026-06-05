using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HotelMaster.UI
{
    public sealed class NavSidebar : Panel
    {
        private readonly FlowLayoutPanel navList;
        private readonly List<NavItem> items = new List<NavItem>();
        private NavItem selected;

        public event EventHandler<int> SectionSelected;

        public NavSidebar()
        {
            Dock = DockStyle.Left;
            Width = 220;
            BackColor = AppTheme.Primary;
            Padding = new Padding(0, 8, 0, 8);

            var logo = new Label
            {
                Text = "Hotel Master",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = false,
                Height = 44,
                Width = 220,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 8, 0, 0)
            };

            var subtitle = new Label
            {
                Text = "Рецепція",
                ForeColor = Color.FromArgb(180, 195, 220),
                Font = AppTheme.FontSmall,
                AutoSize = false,
                Height = 22,
                Width = 220,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, 12)
            };

            navList = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(4, 0, 4, 0),
                BackColor = Color.Transparent
            };

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.Transparent
            };
            header.Controls.Add(subtitle);
            subtitle.Location = new Point(0, 48);
            header.Controls.Add(logo);
            logo.Location = new Point(0, 4);

            Controls.Add(navList);
            Controls.Add(header);

            AppTheme.EnableDoubleBuffer(this);
        }

        public void AddSection(string icon, string title, int index)
        {
            var item = new NavItem(icon, title, index);
            item.Click += (s, e) => SelectItem(item);
            items.Add(item);
            navList.Controls.Add(item);

            if (selected == null)
            {
                SelectItem(item);
            }
        }

        public void SelectByIndex(int index)
        {
            foreach (var item in items)
            {
                if (item.Index == index)
                {
                    SelectItem(item);
                    return;
                }
            }
        }

        private void SelectItem(NavItem item)
        {
            if (selected != null)
            {
                selected.SetActive(false);
            }

            selected = item;
            selected.SetActive(true);
            SectionSelected?.Invoke(this, item.Index);
        }

        private sealed class NavItem : Panel
        {
            public int Index { get; }

            public NavItem(string icon, string title, int index)
            {
                Index = index;
                Width = 200;
                Height = 42;
                Cursor = Cursors.Hand;
                Padding = new Padding(12, 0, 8, 0);
                Margin = new Padding(4, 2, 4, 2);

                var lbl = new Label
                {
                    Text = icon + "  " + title,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = AppTheme.FontNav,
                    ForeColor = Color.White,
                    BackColor = Color.Transparent
                };

                Controls.Add(lbl);
                lbl.Click += (s, e) => this.OnClick(e);
                lbl.MouseEnter += (s, e) => this.OnMouseEnter(e);
                lbl.MouseLeave += (s, e) => this.OnMouseLeave(e);
                SetActive(false);
            }

            public void SetActive(bool active)
            {
                BackColor = active ? AppTheme.SidebarActive : Color.Transparent;
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                base.OnMouseEnter(e);
                if (BackColor != AppTheme.SidebarActive)
                {
                    BackColor = AppTheme.SidebarHover;
                }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                if (BackColor != AppTheme.SidebarActive)
                {
                    BackColor = Color.Transparent;
                }
            }
        }
    }
}
