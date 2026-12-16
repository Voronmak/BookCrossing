using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    public interface INotificationService
    {
        List<Notification> GetNotifications(int userId);
        bool MarkAsRead(int notificationId, int userId);
    }
}
