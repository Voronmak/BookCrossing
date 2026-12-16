using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Models
{
    /// <summary>
    /// Описывает учётную запись пользователя и его профиль
    /// </summary>
    public class User
    {
        public int Id { get; set; }

        public string Login { get; set; }

        public string Password { get; set; }

        public string Email { get; set; }

        public string FullName { get; set; }

        public DateTime RegistrationDate {  get; set; }

        public int IdRole { get; set; }

        public double Rating { get; set; }

        [ForeignKey(nameof(IdRole))]
        public Role? Role { get; set; }

    }
}
