using System;
using System.IO;
using System.Windows.Forms;
using CurrencyConverter.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AppServices services = new AppServices(Path.Combine(Application.StartupPath, "Data"));

            while (true)
            {
                using (LoginForm login = new LoginForm(services.Auth))
                {
                    // إغلاق نافذة الدخول دون نجاح ينهي البرنامج
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                using (MainForm main = new MainForm(services))
                {
                    Application.Run(main);
                    if (!main.LoggedOut)
                        return;
                }

                services.Favorites.Clear();
            }
        }
    }
}
