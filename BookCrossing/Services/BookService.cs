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
    /// Реализует операции получения, добавления,
    /// удаления и модерации книг
    /// </summary>
    public sealed class BookService : IBookService
    {
        /// <summary>
        /// Возвращает операцию GetMyBooks, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public List<Book> GetMyBooks(int userId)
        {
            return AppDbContext.Instance.Books
                .Where(b => b.IdUser == userId)
                .ToList();
        }

        /// <summary>
        /// Возвращает операцию GetAvailableBooks,
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public List<Book> GetAvailableBooks(int userId)
        {
            return AppDbContext.Instance.Books
                .Include(b => b.User)
                .Where(b =>
                    b.IdUser != userId &&
                    b.ModerationStatus == "Одобрена")
                .ToList();
        }

        /// <summary>
        /// Возвращает операцию GetBooksForModeration,
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public List<Book> GetBooksForModeration()
        {
            return AppDbContext.Instance.Books
                .Include(b => b.User)
                .Where(b => b.ModerationStatus == "На проверке")
                .ToList();
        }

        /// <summary>
        /// Добавляет операцию AddBook,
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public void AddBook(Book book)
        {
            AppDbContext.Instance.Books.Add(book);
            AppDbContext.Instance.SaveChanges();
        }

        /// <summary>
        /// Удаляет операцию DeleteBook, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool DeleteBook(int bookId)
        {
            var db = AppDbContext.Instance;

            var book = db.Books.Find(bookId);

            if (book == null)
                return false;

            bool hasHistory = db.HistoryRecords
                .Any(h => h.IdBook == bookId);

            if (hasHistory)
                throw new InvalidOperationException(
                    "Нельзя удалить книгу, которая присутствует в истории обменов.");

            bool hasRequests = db.Exchange_Requests
                .Any(r => r.IdBook == bookId);

            if (hasRequests)
                throw new InvalidOperationException(
                    "Нельзя удалить книгу, по которой существуют заявки на обмен.");

            db.Books.Remove(book);
            db.SaveChanges();

            return true;
        }

        /// <summary>
        /// Устанавливает операцию SetModerationStatus, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool SetModerationStatus(int bookId, string status)
        {
            var db = AppDbContext.Instance;
            var book = db.Books.Find(bookId);

            if (book == null || book.ModerationStatus != "На проверке")
                return false;

            if (status != "Одобрена" && status != "Отклонена")
                return false;

            book.ModerationStatus = status;
            db.SaveChanges();

            return true;
        }
    }
}
