using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    public interface IReviewService
    {
        List<Review> GetReviews(int userId);
        bool HasReview(int historyId, int authorId);
    }
}
