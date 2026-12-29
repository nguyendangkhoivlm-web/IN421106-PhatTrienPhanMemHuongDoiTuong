using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Notifications
{
    internal class NotificationServiceFactory : INotificationServiceFactory
    {
        public INotificationService Create(NotificationChannel channel) => channel switch
        {
            NotificationChannel.Email => new EmailNotificationService(),
            NotificationChannel.Sms => new SmsNotificationService(),
            NotificationChannel.Slack => new SlackNotificationService(),
            _ => throw new ArgumentOutOfRangeException(nameof(channel), $"Kênh '{channel}' không được hỗ trợ.")
        };
    }
}
