using BookCrossing.Data;
using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    public sealed class NotificationService : INotificationService
    {
        public List<Notification> GetNotifications(int userId)
        {
            return AppDbContext.Instance.Notifications
                .Where(x => x.IdUser == userId)
                .ToList();
        }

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
