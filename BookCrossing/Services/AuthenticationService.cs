using BookCrossing.Data;
using BookCrossing.Hash;
using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    /// <summary>
    /// Проверяет учётные данные пользователя при входе в приложение
    /// </summary>
    public sealed class AuthenticationService : IAuthenticationService
    {
        /// <summary>
        /// Проверяет подлинность учётных данных операцию Authenticate,
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public User? Authenticate(string login, string password)
        {
            string hash = PasswordHash.HashPassword(password);

            return AppDbContext.Instance.Users.FirstOrDefault(
                u => u.Login == login && u.Password == hash);
        }
    }
}
