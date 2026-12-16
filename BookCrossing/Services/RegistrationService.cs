using BookCrossing.Data;
using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    /// <summary>
    /// Реализует регистрацию пользователей и проверку уникальности данных
    /// </summary>
    public sealed class RegistrationService : IRegistrationService
    {
        /// <summary>
        /// Выполняет вход операцию LoginExists, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool LoginExists(string login)
        {
            return AppDbContext.Instance.Users
                .Any(u => u.Login == login);
        }

        /// <summary>
        /// Выполняет операцию EmailExists, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool EmailExists(string email)
        {
            return AppDbContext.Instance.Users
                .Any(u => u.Email == email);
        }

        /// <summary>
        /// Регистрирует операцию Register, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public void Register(User user)
        {
            AppDbContext.Instance.Users.Add(user);
            AppDbContext.Instance.SaveChanges();
        }
    }
}
