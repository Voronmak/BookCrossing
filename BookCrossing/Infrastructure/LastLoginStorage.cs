using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Infrastructure
{
    /// <summary>
    /// Сохраняет и загружает логин последнего пользователя из локального файла
    /// </summary>
    public static class LastLoginStorage
    {
        private static readonly string Folder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BookCrossing");

        private static readonly string FilePath =
            Path.Combine(Folder, "last-login.txt");

        /// <summary>
        /// Загружает операцию, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public static string Load()
        {
            try
            {
                return File.Exists(FilePath)
                    ? File.ReadAllText(FilePath).Trim()
                    : string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Сохраняет операцию, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public static void Save(string login)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                File.WriteAllText(FilePath, login);
            }
            catch
            {

            }
        }
    }
}
