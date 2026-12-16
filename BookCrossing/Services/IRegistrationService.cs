using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    public interface IRegistrationService
    {
        bool LoginExists(string login);
        bool EmailExists(string email);
        void Register(User user);
    }
}
