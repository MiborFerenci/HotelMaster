using System;
using System.Windows.Forms;
using HotelMaster.Database;

namespace HotelMaster
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                var db = new DatabaseManager();
                Application.Run(new MainForm(login.AuthenticatedUser, db));
            }
        }
    }
}
