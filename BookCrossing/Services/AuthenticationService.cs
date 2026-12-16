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
    public sealed class AuthenticationService : IAuthenticationService
    {
        public User? Authenticate(string login, string password)
        {
            string hash = PasswordHash.HashPassword(password);

            return AppDbContext.Instance.Users.FirstOrDefault(
                u => u.Login == login && u.Password == hash);
        }
    }
}
