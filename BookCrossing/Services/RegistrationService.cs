using BookCrossing.Data;
using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    public sealed class RegistrationService : IRegistrationService
    {
        public bool LoginExists(string login)
        {
            return AppDbContext.Instance.Users
                .Any(u => u.Login == login);
        }

        public bool EmailExists(string email)
        {
            return AppDbContext.Instance.Users
                .Any(u => u.Email == email);
        }

        public void Register(User user)
        {
            AppDbContext.Instance.Users.Add(user);
            AppDbContext.Instance.SaveChanges();
        }
    }
}
