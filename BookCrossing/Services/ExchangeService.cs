using BookCrossing.Data;
using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace BookCrossing.Services
{
    /// <summary>
    /// Управляет созданием, 
    /// принятием и отклонением заявок на обмен книгами
    /// </summary>
    public sealed class ExchangeService : IExchangeService
    {
        /// <summary>
        /// Возвращает операцию GetIncomingRequests, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public List<Exchange_Request> GetIncomingRequests(int userId)
        {
            return AppDbContext.Instance.Exchange_Requests
                .Include(x => x.Book)
                .Include(x => x.Initiator)
                .Where(x => x.IdRecipient == userId &&
                            x.Status == "Pending")
                .ToList();
        }

        /// <summary>
        /// Создаёт операцию CreateRequest, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool CreateRequest(int bookId, int userId, string fullName)
        {
            var db = AppDbContext.Instance;
            var book = db.Books.Find(bookId);

            if (book == null ||
                book.IdUser == userId ||
                book.ModerationStatus != "Одобрена")
                return false;

            if (db.Exchange_Requests.Any(x =>
                x.IdBook == bookId &&
                x.IdInitiator == userId &&
                x.Status == "Pending"))
                return false;

            var request = new Exchange_Request
            {
                IdBook = book.Id,
                IdInitiator = userId,
                IdRecipient = book.IdUser,
                Message = "Хочу обменять эту книгу!",
                Status = "Pending",
                CreationDate = DateTime.Now
            };

            db.Exchange_Requests.Add(request);

            db.Notifications.Add(new Notification
            {
                IdUser = book.IdUser,
                Request = request,
                Text = $"Новый запрос на книгу '{book.Name}' от {fullName}",
                Type = "Запрос",
                IsRead = false,
                CreationDate = DateTime.Now
            });

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// Принимает операцию AcceptRequest, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool AcceptRequest(int requestId, int userId)
        {
            var db = AppDbContext.Instance;

            var request = db.Exchange_Requests
                .Include(x => x.Book)
                .FirstOrDefault(x => x.ID == requestId);

            if (request == null ||
                request.Status != "Pending" ||
                request.IdRecipient != userId ||
                request.Book == null ||
                request.Book.IdUser != userId)
                return false;

            var now = DateTime.Now;

            request.Status = "Approved";
            request.CompletionDate = now;

            db.HistoryRecords.Add(new HistoryRecord
            {
                IdRequest = request.ID,
                IdBook = request.IdBook,
                IdSender = request.IdRecipient,
                IdReceiver = request.IdInitiator,
                CompletionDate = now
            });

            request.Book.IdUser = request.IdInitiator;

            db.Notifications.Add(new Notification
            {
                IdUser = request.IdInitiator,
                Request = request,
                Text = $"Ваш запрос на книгу '{request.Book.Name}' одобрен!",
                Type = "Одобрено",
                IsRead = false,
                CreationDate = now
            });

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// Отклоняет операцию RejectRequest, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool RejectRequest(int requestId, int userId)
        {
            var db = AppDbContext.Instance;

            var request = db.Exchange_Requests
                .FirstOrDefault(x => x.ID == requestId);

            if (request == null ||
                request.Status != "Pending" ||
                request.IdRecipient != userId)
                return false;

            request.Status = "Rejected";
            request.CompletionDate = null;

            db.Notifications.Add(new Notification
            {
                IdUser = request.IdInitiator,
                Request = request,
                Text = "Ваш запрос на книгу был отклонен.",
                Type = "Отклонено",
                IsRead = false,
                CreationDate = DateTime.Now
            });

            db.SaveChanges();
            return true;
        }
    }
}
