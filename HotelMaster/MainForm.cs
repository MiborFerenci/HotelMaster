using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HotelMaster.Database;
using HotelMaster.Models;
using HotelMaster.Repositories;
using HotelMaster.UI;

namespace HotelMaster
{
    public partial class MainForm : Form
    {
        private readonly User currentUser;
        private readonly DatabaseManager database;

        private readonly CategoryRepository categoryRepository;
        private readonly RoomRepository roomRepository;
        private readonly GuestRepository guestRepository;
        private readonly BookingRepository bookingRepository;

        private Dictionary<int, string> categoryNames = new Dictionary<int, string>();

        private NavSidebar sidebar;
        private DashboardView dashboard;
        private CrudTabPanel roomsTab;
        private CrudTabPanel guestsTab;
        private CrudTabPanel bookingsTab;
        private CrudTabPanel categoriesTab;

        private TextBox txtRoomNumber;
        private ComboBox cmbRoomCategory;
        private ComboBox cmbRoomStatus;
        private NumericUpDown numRoomPrice;
        private int? selectedRoomId;

        private TextBox txtGuestName;
        private TextBox txtGuestPassport;
        private TextBox txtGuestPhone;
        private TextBox txtGuestEmail;
        private int? selectedGuestId;

        private ComboBox cmbBookingGuest;
        private ComboBox cmbBookingRoom;
        private DateTimePicker dtpCheckIn;
        private DateTimePicker dtpCheckOut;
        private NumericUpDown numTotalAmount;
        private ComboBox cmbBookingStatus;
        private Button btnCalcTotal;
        private Button btnConfirmBooking;
        private Button btnCancelBooking;
        private Button btnCompleteBooking;
        private int? selectedBookingId;

        private TextBox txtCategoryName;
        private TextBox txtCategoryDescription;
        private int? selectedCategoryId;

        public MainForm(User user, DatabaseManager db)
        {
            currentUser = user ?? throw new ArgumentNullException(nameof(user));
            database = db ?? throw new ArgumentNullException(nameof(db));

            categoryRepository = new CategoryRepository(database);
            roomRepository = new RoomRepository(database);
            guestRepository = new GuestRepository(database);
            bookingRepository = new BookingRepository(database, roomRepository);

            InitializeComponent();
            Text = $"Hotel Master — {user.Username} ({user.Role})";
            lblStatusUser.Text = $"  {user.Username}  |  {user.Role}  ";
            lblHeaderUser.Text = $"{user.Username}  ·  {TranslateRole(user.Role)}";
            lblAppTitle.Text = "Панель керування";

            BuildShell();
            BuildTabs();
        }

        private void BuildShell()
        {
            sidebar = new NavSidebar();
            sidebar.SectionSelected += (s, index) =>
            {
                if (index >= 0 && index < tabControl.TabPages.Count)
                {
                    tabControl.SelectedIndex = index;
                    UpdateHeaderForTab(index);
                }
            };
            Controls.Add(sidebar);
        }

        private void BuildTabs()
        {
            dashboard = new DashboardView();
            var dashPage = new TabPage("Огляд") { BackColor = AppTheme.Background };
            dashPage.Controls.Add(dashboard);
            tabControl.TabPages.Add(dashPage);
            sidebar.AddSection("◆", "Огляд", 0);

            roomsTab = CreateTabPage("Номери", BuildRoomsEditor, 1);
            sidebar.AddSection("▣", "Номери", 1);

            guestsTab = CreateTabPage("Гості", BuildGuestsEditor, 2);
            sidebar.AddSection("☺", "Гості", 2);

            bookingsTab = CreateTabPage("Бронювання", BuildBookingsEditor, 3);
            sidebar.AddSection("☰", "Бронювання", 3);

            roomsTab.Grid.SelectionChanged += (s, e) => LoadRoomFromGrid();
            guestsTab.Grid.SelectionChanged += (s, e) => LoadGuestFromGrid();
            bookingsTab.Grid.SelectionChanged += (s, e) => LoadBookingFromGrid();

            roomsTab.BtnRefresh.Click += (s, e) => LoadRooms();
            roomsTab.BtnNew.Click += (s, e) => ClearRoomForm();
            roomsTab.BtnSave.Click += (s, e) => SaveRoom();
            roomsTab.BtnDelete.Click += (s, e) => DeleteRoom();
            roomsTab.BtnClear.Click += (s, e) => ClearRoomForm();

            guestsTab.BtnRefresh.Click += (s, e) => LoadGuests();
            guestsTab.BtnNew.Click += (s, e) => ClearGuestForm();
            guestsTab.BtnSave.Click += (s, e) => SaveGuest();
            guestsTab.BtnDelete.Click += (s, e) => DeleteGuest();
            guestsTab.BtnClear.Click += (s, e) => ClearGuestForm();

            bookingsTab.BtnRefresh.Click += (s, e) => LoadBookings();
            bookingsTab.BtnNew.Click += (s, e) => ClearBookingForm();
            bookingsTab.BtnSave.Click += (s, e) => SaveBooking();
            bookingsTab.BtnDelete.Click += (s, e) => DeleteBooking();
            bookingsTab.BtnClear.Click += (s, e) => ClearBookingForm();

            // ====== ДОДАНІ КНОПКИ EXCEL ======
            Button btnExportGuests = AppTheme.CreateButton("Експорт в Excel", Color.FromArgb(33, 115, 70));
            guestsTab.Toolbar.Controls.Add(btnExportGuests);
            btnExportGuests.Click += (s, e) => HotelMaster.Services.ExportService.ExportGridToExcel(guestsTab.Grid, "Гості_Готелю");

            Button btnExportBookings = AppTheme.CreateButton("Експорт в Excel", Color.FromArgb(33, 115, 70));
            bookingsTab.Toolbar.Controls.Add(btnExportBookings);
            btnExportBookings.Click += (s, e) => HotelMaster.Services.ExportService.ExportGridToExcel(bookingsTab.Grid, "Бронювання_Готелю");
            // ==================================

            if (currentUser.IsAdmin())
            {
                categoriesTab = CreateTabPage("Категорії", BuildCategoriesEditor, 4);
                sidebar.AddSection("◇", "Категорії", 4);
                categoriesTab.Grid.SelectionChanged += (s, e) => LoadCategoryFromGrid();
                categoriesTab.BtnRefresh.Click += (s, e) => LoadCategories();
                categoriesTab.BtnNew.Click += (s, e) => ClearCategoryForm();
                categoriesTab.BtnSave.Click += (s, e) => SaveCategory();
                categoriesTab.BtnDelete.Click += (s, e) => DeleteCategory();
                categoriesTab.BtnClear.Click += (s, e) => ClearCategoryForm();
            }
        }

        private CrudTabPanel CreateTabPage(string title, Action<CrudTabPanel> buildEditor, int navIndex)
        {
            var page = new TabPage(title) { BackColor = AppTheme.Background };
            var panel = new CrudTabPanel();
            buildEditor(panel);
            page.Controls.Add(panel);
            tabControl.TabPages.Add(page);
            return panel;
        }

        private static void FillEnumCombo(ComboBox combo, Type enumType)
        {
            combo.DataSource = null;
            combo.Items.Clear();
            foreach (var value in Enum.GetValues(enumType))
            {
                combo.Items.Add(value);
            }
        }

        private void UpdateHeaderForTab(int index)
        {
            if (index < 0 || index >= tabControl.TabPages.Count)
            {
                return;
            }

            lblAppTitle.Text = tabControl.TabPages[index].Text;
        }

        private void BuildRoomsEditor(CrudTabPanel tab)
        {
            tab.AddLabel("Номер кімнати", 8);
            txtRoomNumber = tab.AddControl(AppTheme.CreateTextBox(), 28);
            tab.AddLabel("Категорія", 60);
            cmbRoomCategory = tab.AddControl(AppTheme.CreateComboBox(), 80);
            tab.AddLabel("Статус", 112);
            cmbRoomStatus = tab.AddControl(AppTheme.CreateComboBox(), 132);
            FillEnumCombo(cmbRoomStatus, typeof(RoomStatus));
            tab.AddLabel("Ціна за ніч (грн)", 164);
            numRoomPrice = tab.AddControl(new NumericUpDown
            {
                Minimum = 1,
                Maximum = 999999,
                DecimalPlaces = 2,
                ThousandsSeparator = true
            }, 184);
        }

        private void BuildGuestsEditor(CrudTabPanel tab)
        {
            tab.AddLabel("ПІБ", 8);
            txtGuestName = tab.AddControl(AppTheme.CreateTextBox(), 28);
            tab.AddLabel("Паспортні дані", 60);
            txtGuestPassport = tab.AddControl(AppTheme.CreateTextBox(), 80);
            tab.AddLabel("Телефон *", 112);
            txtGuestPhone = tab.AddControl(AppTheme.CreateTextBox(), 132);
            tab.AddLabel("Email", 164);
            txtGuestEmail = tab.AddControl(AppTheme.CreateTextBox(), 184);
        }

        private void BuildBookingsEditor(CrudTabPanel tab)
        {
            tab.AddLabel("Гість", 8);
            cmbBookingGuest = tab.AddControl(AppTheme.CreateComboBox(), 28);
            tab.AddLabel("Номер", 60);
            cmbBookingRoom = tab.AddControl(AppTheme.CreateComboBox(), 80);
            tab.AddLabel("Заїзд", 112);
            dtpCheckIn = tab.AddControl(new DateTimePicker { Format = DateTimePickerFormat.Short }, 132);
            tab.AddLabel("Виїзд", 164);
            dtpCheckOut = tab.AddControl(new DateTimePicker { Format = DateTimePickerFormat.Short }, 184);
            dtpCheckOut.Value = DateTime.Today.AddDays(1);

            btnCalcTotal = tab.AddControl(AppTheme.CreateButton("Розрахувати суму", AppTheme.Primary, 260), 220);
            btnCalcTotal.Height = 32;
            btnCalcTotal.Click += (s, e) => CalculateBookingTotal();

            tab.AddLabel("Сума (грн)", 258);
            numTotalAmount = tab.AddControl(new NumericUpDown
            {
                Minimum = 1,
                Maximum = 9999999,
                DecimalPlaces = 2,
                ThousandsSeparator = true
            }, 278);

            tab.AddLabel("Статус", 310);
            cmbBookingStatus = tab.AddControl(AppTheme.CreateComboBox(), 330);
            FillEnumCombo(cmbBookingStatus, typeof(BookingStatus));

            var actions = new FlowLayoutPanel
            {
                Location = new Point(0, 370),
                Width = 260,
                Height = 160, // ЗБІЛЬШЕНО ВИСОТУ ДЛЯ 4-ї КНОПКИ
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            btnConfirmBooking = MakeActionButton("Підтвердити", Color.FromArgb(25, 135, 84));
            btnCancelBooking = MakeActionButton("Скасувати", Color.FromArgb(220, 53, 69));
            btnCompleteBooking = MakeActionButton("Завершити", Color.FromArgb(30, 58, 95));

            // ====== ДОДАНА КНОПКА КВИТАНЦІЇ ======
            Button btnGenerateReceipt = MakeActionButton("Друк квитанції", Color.FromArgb(108, 117, 125));
            btnGenerateReceipt.Click += (s, e) => GenerateReceiptForSelectedBooking();
            // =====================================

            btnConfirmBooking.Click += (s, e) => ChangeBookingStatus(b => b.Confirm());
            btnCancelBooking.Click += (s, e) => ChangeBookingStatus(b => b.Cancel());
            btnCompleteBooking.Click += (s, e) => ChangeBookingStatus(b => b.Complete());

            // ДОДАЄМО УСІ 4 КНОПКИ НА ПАНЕЛЬ:
            actions.Controls.AddRange(new Control[] { btnConfirmBooking, btnCancelBooking, btnCompleteBooking, btnGenerateReceipt });
            tab.EditorPanel.Controls.Add(actions);
        }

        private void BuildCategoriesEditor(CrudTabPanel tab)
        {
            tab.AddLabel("Назва", 8);
            txtCategoryName = tab.AddControl(AppTheme.CreateTextBox(), 28);
            tab.AddLabel("Опис", 60);
            txtCategoryDescription = tab.AddControl(AppTheme.CreateTextBox(), 80);
            txtCategoryDescription.Multiline = true;
            txtCategoryDescription.Height = 100;
        }

        private static Button MakeActionButton(string text, Color color)
        {
            var btn = AppTheme.CreateButton(text, color, 260);
            btn.Height = 32;
            btn.Margin = new Padding(0, 0, 0, 6);
            return btn;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                lblStatusDb.Text = database.TestConnection()
                    ? "MySQL: підключено  |  hotelmaster_db"
                    : "MySQL: помилка підключення";

                ReloadCategories();
                LoadRooms();
                LoadGuests();
                LoadBookings();
                if (categoriesTab != null)
                {
                    LoadCategories();
                }

                RefreshDashboard();
                UpdateHeaderForTab(0);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            database.Dispose();
        }

        private void ReloadCategories()
        {
            var categories = categoryRepository.GetAll();
            categoryNames = categories.ToDictionary(c => c.Id, c => c.Name);

            cmbRoomCategory.DisplayMember = "Name";
            cmbRoomCategory.ValueMember = "Id";
            cmbRoomCategory.DataSource = categories.ToList();

            if (categories.Count == 0)
            {
                cmbRoomCategory.DataSource = null;
            }
        }

        private void LoadRooms()
        {
            var rooms = roomRepository.GetAll();
            var roomRows = rooms.Select(r => new
            {
                ID = r.Id,
                Номер = r.RoomNumber,
                Категорія = categoryNames.ContainsKey(r.CategoryId) ? categoryNames[r.CategoryId] : r.CategoryId.ToString(),
                Статус = TranslateRoomStatus(r.Status),
                Ціна = r.Price
            }).ToList();
            roomsTab.SetGridData(roomRows);
            ClearRoomForm();
            RefreshDashboard();
        }

        private void LoadGuests()
        {
            var guests = guestRepository.GetAll();
            var guestRows = guests.Select(g => new
            {
                ID = g.Id,
                ПІБ = g.FullName,
                Паспорт = g.PassportData,
                Телефон = g.Phone,
                Email = g.Email
            }).ToList();
            guestsTab.SetGridData(guestRows);

            cmbBookingGuest.DisplayMember = "Text";
            cmbBookingGuest.ValueMember = "Id";
            cmbBookingGuest.DataSource = guests.Select(g => new ComboItem(g.Id, g.FullName)).ToList();

            ClearGuestForm();
            RefreshDashboard();
        }

        private void LoadBookings()
        {
            var bookings = bookingRepository.GetAll();
            var guests = guestRepository.GetAll().ToDictionary(g => g.Id, g => g.FullName);
            var rooms = roomRepository.GetAll().ToDictionary(r => r.Id, r => r.RoomNumber);

            var bookingRows = bookings.Select(b => new
            {
                ID = b.Id,
                Гість = guests.ContainsKey(b.GuestId) ? guests[b.GuestId] : b.GuestId.ToString(),
                Номер = rooms.ContainsKey(b.RoomId) ? rooms[b.RoomId] : b.RoomId.ToString(),
                Заїзд = b.CheckInDate.ToString("dd.MM.yyyy"),
                Виїзд = b.CheckOutDate.ToString("dd.MM.yyyy"),
                Ночей = b.Nights,
                Сума = b.TotalAmount,
                Статус = TranslateBookingStatus(b.Status)
            }).ToList();
            bookingsTab.SetGridData(bookingRows);

            var roomItems = roomRepository.GetAll().Select(r => new ComboItem(r.Id, $"{r.RoomNumber} ({TranslateRoomStatus(r.Status)})")).ToList();
            cmbBookingRoom.DisplayMember = "Text";
            cmbBookingRoom.ValueMember = "Id";
            cmbBookingRoom.DataSource = roomItems;

            ClearBookingForm();
            RefreshDashboard();
        }

        private void LoadCategories()
        {
            if (categoriesTab == null)
            {
                return;
            }

            var list = categoryRepository.GetAll();
            var rows = list.Select(c => new
            {
                ID = c.Id,
                Назва = c.Name,
                Опис = c.Description
            }).ToList();
            categoriesTab.SetGridData(rows);
            ClearCategoryForm();
        }

        private void RefreshDashboard()
        {
            if (dashboard == null)
            {
                return;
            }

            var rooms = roomRepository.GetAll();
            var guests = guestRepository.GetAll();
            var bookings = bookingRepository.GetAll();

            int available = rooms.Count(r => r.Status == RoomStatus.Available);
            int activeBookings = bookings.Count(b =>
                b.Status == BookingStatus.Reserved || b.Status == BookingStatus.Confirmed);

            dashboard.CardRooms.SetValue(rooms.Count.ToString());
            dashboard.CardAvailable.SetValue(available.ToString(), $"з {rooms.Count} номерів");
            dashboard.CardBookings.SetValue(activeBookings.ToString());
            dashboard.CardGuests.SetValue(guests.Count.ToString());
        }

        private static string TranslateRole(UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin: return "Адміністратор";
                case UserRole.Receptionist: return "Рецепція";
                default: return role.ToString();
            }
        }

        private void LoadRoomFromGrid()
        {
            if (roomsTab.Grid.CurrentRow == null)
            {
                return;
            }

            selectedRoomId = (int)roomsTab.Grid.CurrentRow.Cells["ID"].Value;
            var room = roomRepository.GetById(selectedRoomId.Value);
            if (room == null)
            {
                return;
            }

            txtRoomNumber.Text = room.RoomNumber;
            cmbRoomCategory.SelectedValue = room.CategoryId;
            cmbRoomStatus.SelectedItem = room.Status;
            numRoomPrice.Value = room.Price;
        }

        private void LoadGuestFromGrid()
        {
            if (guestsTab.Grid.CurrentRow == null)
            {
                return;
            }

            selectedGuestId = (int)guestsTab.Grid.CurrentRow.Cells["ID"].Value;
            var guest = guestRepository.GetById(selectedGuestId.Value);
            if (guest == null)
            {
                return;
            }

            txtGuestName.Text = guest.FullName;
            txtGuestPassport.Text = guest.PassportData;
            txtGuestPhone.Text = guest.Phone;
            txtGuestEmail.Text = guest.Email;
        }

        private void LoadBookingFromGrid()
        {
            if (bookingsTab.Grid.CurrentRow == null)
            {
                return;
            }

            selectedBookingId = (int)bookingsTab.Grid.CurrentRow.Cells["ID"].Value;
            var booking = bookingRepository.GetById(selectedBookingId.Value);
            if (booking == null)
            {
                return;
            }

            cmbBookingGuest.SelectedValue = booking.GuestId;
            cmbBookingRoom.SelectedValue = booking.RoomId;
            dtpCheckIn.Value = booking.CheckInDate;
            dtpCheckOut.Value = booking.CheckOutDate;
            numTotalAmount.Value = booking.TotalAmount;
            cmbBookingStatus.SelectedItem = booking.Status;
        }

        private void LoadCategoryFromGrid()
        {
            if (categoriesTab?.Grid.CurrentRow == null)
            {
                return;
            }

            selectedCategoryId = (int)categoriesTab.Grid.CurrentRow.Cells["ID"].Value;
            var cat = categoryRepository.GetById(selectedCategoryId.Value);
            if (cat == null)
            {
                return;
            }

            txtCategoryName.Text = cat.Name;
            txtCategoryDescription.Text = cat.Description;
        }

        private void ClearRoomForm()
        {
            selectedRoomId = null;
            txtRoomNumber.Clear();
            if (cmbRoomCategory.Items.Count > 0)
            {
                cmbRoomCategory.SelectedIndex = 0;
            }
            cmbRoomStatus.SelectedItem = RoomStatus.Available;
            numRoomPrice.Value = 1000;
            roomsTab.Grid.ClearSelection();
        }

        private void ClearGuestForm()
        {
            selectedGuestId = null;
            txtGuestName.Clear();
            txtGuestPassport.Clear();
            txtGuestPhone.Clear();
            txtGuestEmail.Clear();
            guestsTab.Grid.ClearSelection();
        }

        private void ClearBookingForm()
        {
            selectedBookingId = null;
            if (cmbBookingGuest.Items.Count > 0)
            {
                cmbBookingGuest.SelectedIndex = 0;
            }
            if (cmbBookingRoom.Items.Count > 0)
            {
                cmbBookingRoom.SelectedIndex = 0;
            }
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            numTotalAmount.Value = 1000;
            cmbBookingStatus.SelectedItem = BookingStatus.Reserved;
            bookingsTab.Grid.ClearSelection();
        }

        private void ClearCategoryForm()
        {
            selectedCategoryId = null;
            txtCategoryName.Clear();
            txtCategoryDescription.Clear();
            categoriesTab?.Grid.ClearSelection();
        }

        private void SaveRoom()
        {
            try
            {
                if (cmbRoomCategory.SelectedValue == null)
                {
                    MessageBox.Show("Оберіть категорію.", "Номери", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int categoryId = (int)cmbRoomCategory.SelectedValue;
                var status = (RoomStatus)cmbRoomStatus.SelectedItem;

                if (selectedRoomId == null)
                {
                    var room = new Room(txtRoomNumber.Text, categoryId, numRoomPrice.Value, status);
                    roomRepository.Create(room);
                }
                else
                {
                    var room = roomRepository.GetById(selectedRoomId.Value);
                    room.UpdateDetails(txtRoomNumber.Text, categoryId, numRoomPrice.Value, status);
                    roomRepository.Update(room);
                }

                ReloadCategories();
                LoadRooms();
                LoadBookings();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void DeleteRoom()
        {
            if (selectedRoomId == null)
            {
                return;
            }

            if (!ConfirmDelete("номер"))
            {
                return;
            }

            try
            {
                roomRepository.Delete(selectedRoomId.Value);
                LoadRooms();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void SaveGuest()
        {
            try
            {
                if (selectedGuestId == null)
                {
                    var guest = new Guest(txtGuestName.Text, txtGuestPhone.Text, txtGuestEmail.Text, txtGuestPassport.Text);
                    guestRepository.Create(guest);
                }
                else
                {
                    var guest = guestRepository.GetById(selectedGuestId.Value);
                    guest.UpdateDetails(txtGuestName.Text, txtGuestPhone.Text, txtGuestEmail.Text, txtGuestPassport.Text);
                    guestRepository.Update(guest);
                }

                LoadGuests();
                LoadBookings();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void DeleteGuest()
        {
            if (selectedGuestId == null || !ConfirmDelete("гостя"))
            {
                return;
            }

            try
            {
                guestRepository.Delete(selectedGuestId.Value);
                LoadGuests();
                LoadBookings();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void CalculateBookingTotal()
        {
            try
            {
                if (cmbBookingRoom.SelectedValue == null)
                {
                    return;
                }

                int roomId = (int)cmbBookingRoom.SelectedValue;
                var room = roomRepository.GetById(roomId);
                if (room == null)
                {
                    return;
                }

                numTotalAmount.Value = Booking.CalculateTotal(room, dtpCheckIn.Value, dtpCheckOut.Value);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void SaveBooking()
        {
            try
            {
                if (cmbBookingGuest.SelectedValue == null || cmbBookingRoom.SelectedValue == null)
                {
                    MessageBox.Show("Оберіть гостя та номер.", "Бронювання", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int guestId = (int)cmbBookingGuest.SelectedValue;
                int roomId = (int)cmbBookingRoom.SelectedValue;
                var status = (BookingStatus)cmbBookingStatus.SelectedItem;

                if (selectedBookingId == null)
                {
                    var booking = new Booking(roomId, guestId, dtpCheckIn.Value, dtpCheckOut.Value, numTotalAmount.Value, status);
                    bookingRepository.Create(booking);
                }
                else
                {
                    var booking = bookingRepository.GetById(selectedBookingId.Value);
                    booking.UpdateAssignment(roomId, guestId);
                    booking.Reschedule(dtpCheckIn.Value, dtpCheckOut.Value, numTotalAmount.Value);
                    if (booking.Status != status)
                    {
                        ApplyBookingStatus(booking, status);
                    }

                    bookingRepository.Update(booking);
                }

                LoadBookings();
                LoadRooms();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ChangeBookingStatus(Action<Booking> change)
        {
            if (selectedBookingId == null)
            {
                MessageBox.Show("Оберіть бронювання в таблиці.", "Бронювання", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var booking = bookingRepository.GetById(selectedBookingId.Value);
                change(booking);
                bookingRepository.Update(booking);
                LoadBookings();
                LoadRooms();
                LoadBookingFromGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void DeleteBooking()
        {
            if (selectedBookingId == null || !ConfirmDelete("бронювання"))
            {
                return;
            }

            try
            {
                bookingRepository.Delete(selectedBookingId.Value);
                LoadBookings();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void SaveCategory()
        {
            try
            {
                if (selectedCategoryId == null)
                {
                    var cat = new Category(txtCategoryName.Text, txtCategoryDescription.Text);
                    categoryRepository.Create(cat);
                }
                else
                {
                    var cat = categoryRepository.GetById(selectedCategoryId.Value);
                    cat.UpdateDetails(txtCategoryName.Text, txtCategoryDescription.Text);
                    categoryRepository.Update(cat);
                }

                ReloadCategories();
                LoadCategories();
                LoadRooms();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void DeleteCategory()
        {
            if (selectedCategoryId == null || !ConfirmDelete("категорію"))
            {
                return;
            }

            try
            {
                categoryRepository.Delete(selectedCategoryId.Value);
                ReloadCategories();
                LoadCategories();
                LoadRooms();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private static void ApplyBookingStatus(Booking booking, BookingStatus target)
        {
            if (booking.Status == target)
            {
                return;
            }

            switch (target)
            {
                case BookingStatus.Confirmed:
                    booking.Confirm();
                    break;
                case BookingStatus.Cancelled:
                    booking.Cancel();
                    break;
                case BookingStatus.Completed:
                    booking.Complete();
                    break;
                case BookingStatus.Reserved:
                    throw new InvalidOperationException("Повернення у Reserved через UI не підтримується.");
            }
        }

        private static string TranslateRoomStatus(RoomStatus status)
        {
            switch (status)
            {
                case RoomStatus.Available: return "Вільний";
                case RoomStatus.Occupied: return "Зайнятий";
                case RoomStatus.Maintenance: return "Ремонт";
                case RoomStatus.Dirty: return "Потребує прибирання";
                default: return status.ToString();
            }
        }

        private static string TranslateBookingStatus(BookingStatus status)
        {
            switch (status)
            {
                case BookingStatus.Reserved: return "Зарезервовано";
                case BookingStatus.Confirmed: return "Підтверджено";
                case BookingStatus.Cancelled: return "Скасовано";
                case BookingStatus.Completed: return "Завершено";
                default: return status.ToString();
            }
        }

        private static bool ConfirmDelete(string entity)
        {
            return MessageBox.Show(
                $"Видалити {entity}?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private sealed class ComboItem
        {
            public int Id { get; }
            public string Text { get; }

            public ComboItem(int id, string text)
            {
                Id = id;
                Text = text;
            }
        }

        private void GenerateReceiptForSelectedBooking()
        {
            if (selectedBookingId == null)
            {
                MessageBox.Show("Оберіть бронювання в таблиці.", "Квитанція", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var booking = bookingRepository.GetById(selectedBookingId.Value);
                var guest = guestRepository.GetById(booking.GuestId);
                var room = roomRepository.GetById(booking.RoomId);

                HotelMaster.Services.ExportService.GenerateReceipt(booking, guest, room);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}
