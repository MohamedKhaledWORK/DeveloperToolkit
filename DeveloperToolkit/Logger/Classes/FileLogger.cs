using DeveloperToolkit.Logger.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Logger.Classes
{
    public class FileLogger : ILogger
    {
        private readonly string _filePath;

        public FileLogger(string fileName = "log.txt")
        {
            Directory.CreateDirectory("Logs");
            _filePath = Path.Combine("Logs", fileName);
        }

        public void Info(string message) => WriteLog("INFO", message);
        public void Warning(string message) => WriteLog("WARNING", message);
        public void Error(string message) => WriteLog("ERROR", message);

        public void Error(string message, Exception ex)
        {
            WriteLog("ERROR", $"{message} | Exception: {ex.Message}");
        }

        private void WriteLog(string level, string message)
        {
            string logMessage = $"[{level}] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";
            File.AppendAllText(_filePath, logMessage + Environment.NewLine);
        }
    }
}
