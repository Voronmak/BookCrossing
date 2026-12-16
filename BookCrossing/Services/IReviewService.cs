using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    /// <summary>
    /// Представляет тип IReviewService и содержит связанную с ним логику приложения
    /// </summary>
    public interface IReviewService
    {
        List<Review> GetReviews(int userId);
        bool HasReview(int historyId, int authorId);
    }
}
