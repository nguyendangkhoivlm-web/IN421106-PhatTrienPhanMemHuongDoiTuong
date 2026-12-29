using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Notifications
{
    internal interface INotificationServiceFactory
    {
        INotificationService Create(NotificationChannel channel);
    }
}
