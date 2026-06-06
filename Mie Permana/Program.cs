namespace Mie_Permana
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Login login = new Login();

            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new panelMain());
            }
        }
    }
}