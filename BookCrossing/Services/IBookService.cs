using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    /// <summary>
    /// Представляет тип IBookService и содержит связанную с ним логику приложения
    /// </summary>
    public interface IBookService
    {
        List<Book> GetMyBooks(int userId);

        List<Book> GetAvailableBooks(int userId);

        List<Book> GetBooksForModeration();

        void AddBook(Book book);

        bool DeleteBook(int bookId);

        bool SetModerationStatus(int bookId, string status);
    }
}
