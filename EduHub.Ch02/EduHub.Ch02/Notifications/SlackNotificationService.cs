using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Notifications
{
    internal class SlackNotificationService : INotificationService
    {
        public void Send(string to, string message) => Console.WriteLine($"[SLACK] to {to}: {message}");
    }
}
