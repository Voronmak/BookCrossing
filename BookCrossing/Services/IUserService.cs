using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    /// <summary>
    /// Представляет тип IUserService и содержит связанную с ним логику приложения
    /// </summary>
    public interface IUserService
    {
        User? GetById(int userId);
        bool UpdateProfile(User user);
        bool DeleteUser(int userId);
        List<User> GetAllUsers();
        bool EmailExists(string email, int exceptUserId);
    }
}
