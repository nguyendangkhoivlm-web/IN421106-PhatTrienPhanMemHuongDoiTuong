using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Logging
{
    internal class FileLogger : IAppLogger
    {
        private readonly string _filePath;

        public FileLogger(string filePath = "eduhub-log.txt")
        {
            _filePath = filePath;
        }

        public void Info(string message)
            => File.AppendAllText(_filePath, $"[INFO {DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");

        public void Error(string message)
            => File.AppendAllText(_filePath, $"[ERROR {DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
    }
}
