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
    /// Обрабатывает отзывы пользователей после обмена книгами
    /// </summary>
    public sealed class ReviewService : IReviewService
    {
        /// <summary>
        /// Возвращает операцию GetReviews, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public List<Review> GetReviews(int userId)
        {
            return AppDbContext.Instance.Reviews
                .Include(r => r.Author)
                .Where(r => r.IdRecipient == userId)
                .OrderByDescending(r => r.CreationDate)
                .ToList();
        }

        /// <summary>
        /// Выполняет операцию HasReview, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool HasReview(int historyId, int authorId)
        {
            return AppDbContext.Instance.Reviews.Any(x =>
                x.IdHistoryRecord == historyId &&
                x.IdAuthor == authorId);
        }
    }
}
