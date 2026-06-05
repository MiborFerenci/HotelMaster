using System;
using System.Windows.Forms;
using HotelMaster.Database;
using HotelMaster.Models;
using HotelMaster.Repositories;

namespace HotelMaster
{
    public partial class LoginForm : Form
    {
        public User AuthenticatedUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            txtUsername.Text = "admin";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введіть логін і пароль.", "Вхід", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new DatabaseManager())
                {
                    if (!db.TestConnection())
                    {
                        MessageBox.Show(
                            "Не вдалося підключитися до MySQL. Перевірте сервер і App.config.",
                            "Помилка підключення",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    var users = new UserRepository(db);
                    if (!users.Authenticate(username, password))
                    {
                        MessageBox.Show("Невірний логін або пароль.", "Вхід", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    AuthenticatedUser = users.GetByUsername(username);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
