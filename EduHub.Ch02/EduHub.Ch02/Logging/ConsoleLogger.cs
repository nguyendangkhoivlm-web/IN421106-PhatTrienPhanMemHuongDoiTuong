using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Logging
{
    internal class ConsoleLogger : IAppLogger
    {
        public void Info(string message) => Console.WriteLine($"[INFO] {message}");
        public void Error(string message) => Console.WriteLine($"[ERROR] {message}");
    }
}
