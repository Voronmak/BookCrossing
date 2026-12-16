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
    public sealed class UserService : IUserService
    {
        public User? GetById(int userId)
        {
            return AppDbContext.Instance.Users
                .FirstOrDefault(u => u.Id == userId);
        }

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

        public List<User> GetAllUsers()
        {
            return AppDbContext.Instance.Users
                .Include(u => u.Role)
                .ToList();
        }

        public bool EmailExists(string email, int exceptUserId)
        {
            return AppDbContext.Instance.Users.Any(u =>
                u.Email == email &&
                u.Id != exceptUserId);
        }
    }
}
