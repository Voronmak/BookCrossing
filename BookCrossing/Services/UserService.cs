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
    /// Предоставляет операции получения, 
    /// изменения и удаления пользовательских данных
    /// </summary>
    public sealed class UserService : IUserService
    {
        /// <summary>
        /// Возвращает операцию GetById, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public User? GetById(int userId)
        {
            return AppDbContext.Instance.Users
                .FirstOrDefault(u => u.Id == userId);
        }

        /// <summary>
        /// Обновляет операцию UpdateProfile,
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool UpdateProfile(User user)
        {
            var db = AppDbContext.Instance;
            var existingUser = db.Users.Find(user.Id);

            if (existingUser == null)
                return false;

            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// Удаляет операцию DeleteUser, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool DeleteUser(int userId)
        {
            var db = AppDbContext.Instance;
            var user = db.Users.Find(userId);

            if (user == null)
                return false;

            db.Users.Remove(user);
            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// Возвращает операцию GetAllUsers, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public List<User> GetAllUsers()
        {
            return AppDbContext.Instance.Users
                .Include(u => u.Role)
                .ToList();
        }

        /// <summary>
        /// Выполняет операцию EmailExists, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public bool EmailExists(string email, int exceptUserId)
        {
            return AppDbContext.Instance.Users.Any(u =>
                u.Email == email &&
                u.Id != exceptUserId);
        }
    }
}
