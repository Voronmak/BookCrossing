using BookCrossing.Data;
using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    /// <summary>
    /// Управляет уведомлениями пользователей
    /// </summary>
    public sealed class NotificationService : INotificationService
    {
        /// <summary>
        /// Возвращает операцию GetNotifications, обеспечивая соответствующую функцию приложения
        /// </summary>
        public List<Notification> GetNotifications(int userId)
        {
            return AppDbContext.Instance.Notifications
                .Where(x => x.IdUser == userId)
                .ToList();
        }

        /// <summary>
        /// Отмечает операцию MarkAsRead, обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool MarkAsRead(int notificationId, int userId)
        {
            var db = AppDbContext.Instance;
            var notification = db.Notifications.Find(notificationId);

            if (notification == null || notification.IdUser != userId)
                return false;

            notification.IsRead = true;
            db.SaveChanges();

            return true;
        }
    }
}
