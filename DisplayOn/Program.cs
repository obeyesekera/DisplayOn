namespace DisplayOn
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            using var instanceMutex = new Mutex(true, @"Local\DisplayOn_SingleInstance", out bool isFirstInstance);

            if (!isFirstInstance)
            {
                MessageBox.Show(
                    "DisplayOn is already running. Only one instance can be open at a time.",
                    "DisplayOn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();
                Application.Run(new frmMain());
            }
            finally
            {
                instanceMutex.ReleaseMutex();
            }
        }
    }
}