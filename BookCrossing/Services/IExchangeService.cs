using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    public interface IExchangeService
    {
        List<Exchange_Request> GetIncomingRequests(int userId);
        bool CreateRequest(int bookId, int userId, string fullName);
        bool AcceptRequest(int requestId, int userId);
        bool RejectRequest(int requestId, int userId);
    }
}
