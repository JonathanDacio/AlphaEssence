namespace alphapainel
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Global Exception Handling
            Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool restart;
            do
            {
                restart = false;
                using (frmLogin login = new frmLogin())
                {
                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        using (Form1 form1 = new Form1())
                        {
                            Application.Run(form1);
                            if (form1.Tag?.ToString() == "Logout")
                            {
                                restart = true;
                            }
                        }
                    }
                }
            } while (restart);
        }

        static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show($"Unhandled Thread Exception: {e.Exception.Message}\n{e.Exception.StackTrace}", "Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"Unhandled Domain Exception: {(e.ExceptionObject as Exception)?.Message}", "Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}