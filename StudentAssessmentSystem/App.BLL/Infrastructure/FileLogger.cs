using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace App.BLL.Infrastructure
{
    public sealed class FileLogger
    {
        private static readonly FileLogger instance = new FileLogger();
        public static FileLogger Instance { get { return instance; } }

        private readonly object sync = new object();
        private readonly string logFolder;

        private FileLogger()
        {
            logFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
        }

        public void Error(string message, Exception ex = null)
        {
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
            catch { /* logging must never crash the app */ }
        }
    }
}
