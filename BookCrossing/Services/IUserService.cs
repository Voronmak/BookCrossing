using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    public interface IUserService
    {
        User? GetById(int userId);
        bool UpdateProfile(User user);
        bool DeleteUser(int userId);
        List<User> GetAllUsers();
        bool EmailExists(string email, int exceptUserId);
    }
}
