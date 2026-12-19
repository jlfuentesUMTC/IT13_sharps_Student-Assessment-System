using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace App.BLL.Infrastructure
{
    // Define file logger.
    public sealed class FileLogger
    {
        // Keep the required values and services.
        private static readonly FileLogger instance = new FileLogger();
        public static FileLogger Instance
        {
            get
            {
                return instance;
            }
        }

        private readonly object sync = new object();
        private readonly string logFolder;

        // Set up the file logger.
        private FileLogger()
        {
            logFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
        }

        // Handle error.
        public void Error(string message, Exception ex = null)
        {
            // Run the operation and handle any error.
            try
            {
                lock (sync)
                {
                    Directory.CreateDirectory(logFolder);
                    string file = Path.Combine(logFolder, DateTime.Now.ToString("yyyy-MM-dd") + ".log");
                    File.AppendAllText(file, DateTime.Now.ToString("HH:mm:ss") + " " + message + Environment.NewLine
                        + (ex != null ? ex + Environment.NewLine : ""));
                }
            }
            // Handle the error.
            catch
            { /* logging must never crash the app */
            }
        }
    }
}
