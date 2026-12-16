using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    /// <summary>
    /// Представляет тип IRegistrationService и содержит связанную с ним логику приложения
    /// </summary>
    public interface IRegistrationService
    {
        bool LoginExists(string login);
        bool EmailExists(string email);
        void Register(User user);
    }
}
