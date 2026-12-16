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
    public sealed class ReviewService : IReviewService
    {
        public List<Review> GetReviews(int userId)
        {
            return AppDbContext.Instance.Reviews
                .Include(r => r.Author)
                .Where(r => r.IdRecipient == userId)
                .OrderByDescending(r => r.CreationDate)
                .ToList();
        }

        public bool HasReview(int historyId, int authorId)
        {
            return AppDbContext.Instance.Reviews.Any(x =>
                x.IdHistoryRecord == historyId &&
                x.IdAuthor == authorId);
        }
    }
}
