namespace FishingShop
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            while (true)
            {
                using var loginForm = new LoginForm();
                if (loginForm.ShowDialog() != DialogResult.OK || loginForm.ZalogowanyPracownik == null)
                    break;

                using var mainForm = new Form1(loginForm.ZalogowanyPracownik);
                Application.Run(mainForm);

                if (!mainForm.CzyWylogowano)
                    break;
            }
        }
    }
}