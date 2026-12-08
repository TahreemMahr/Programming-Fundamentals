using System;
using System.Threading;
using System.Windows.Forms;
using CafeOrderingSystem.Forms;

namespace CafeOrderingSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                ApplicationConfiguration.Initialize();

                Application.ThreadException += new ThreadExceptionEventHandler(OnThreadException);
                AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(OnUnhandledException);

                Application.Run(new DashboardForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The app could not start.\n\n" + ex.Message,
                    "Cafe Ordering System",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            try
            {
                MessageBox.Show(
                    "Something went wrong.\n\n" + e.Exception.Message,
                    "Cafe Ordering System",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
            }
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                string message = "Something went wrong.";

                if (e.ExceptionObject is Exception ex)
                {
                    message = "Something went wrong.\n\n" + ex.Message;
                }

                MessageBox.Show(
                    message,
                    "Cafe Ordering System",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
            }
        }
    }
}
