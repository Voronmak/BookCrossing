using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    /// <summary>
    /// Представляет тип INotificationService и содержит связанную с ним логику приложения
    /// </summary>
    public interface INotificationService
    {
        List<Notification> GetNotifications(int userId);
        bool MarkAsRead(int notificationId, int userId);
    }
}
