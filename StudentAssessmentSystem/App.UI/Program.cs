using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using App.UI.Forms;
using App.BLL.Infrastructure;

namespace App.UI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => HandleError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => HandleError(e.ExceptionObject as Exception);

            Application.Run(new LoginForm());
        }

        static void HandleError(Exception ex)
        {
            FileLogger.Instance.Error("Unhandled error", ex);
            MessageBox.Show("Something went wrong. The error was saved to the log. Please try again.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}