using System;
using System.Windows.Forms;
using AgroManagerERP.Forms;
using AgroManagerERP.Helpers;

namespace AgroManagerERP
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Після «Змінити користувача» знову показується вікно входу
            bool switchUser = true;
            while (switchUser)
            {
                using (SignInForm signIn = new SignInForm())
                {
                    if (signIn.ShowDialog() != DialogResult.OK)
                        return;
                }

                using (FarmMainForm main = new FarmMainForm())
                {
                    Application.Run(main);
                    switchUser = main.SwitchUserRequested;
                }
                CurrentUser.SignOut();
            }
        }
    }
}
