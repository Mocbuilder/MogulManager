using MogulManager.Forms;
using MogulManager.Services;

namespace MogulManager
{
    internal static class Program
    {
        public static string MogulManagerVersion = "0.1.0-beta";

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

            Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
            
            ApplicationConfiguration.Initialize();

            ServiceHandler _serviceHandler = new ServiceHandler();
            Application.Run(new SplashScreen(_serviceHandler));
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            LogAndShowException(e.Exception, "UI Thread Error");
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                LogAndShowException(ex, "Background Thread Error");
            }
        }

        private static void LogAndShowException(Exception ex, string title)
        {
            MessageBox.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("----ERROR----");
            Console.WriteLine(ex.Message);
            Console.WriteLine(ex.StackTrace);
        }
    }
}