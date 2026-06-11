namespace Mie_Permana
{
    internal static class Program
    {
        [STAThread]
        // Method untuk melakukan operasi Main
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
