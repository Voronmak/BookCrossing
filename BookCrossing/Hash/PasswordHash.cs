using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Hash
{
    /// <summary>
    /// Содержит средства криптографического хеширования паролей
    /// </summary>
    public static class PasswordHash
    {
        /// <summary>
        /// Вычисляет хеш операцию HashPassword, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
