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
    /// Предоставляет историю и статистику обменов книгами
    /// </summary>
    public sealed class HistoryService : IHistoryService
    {
        /// <summary>
        /// Возвращает операцию GetHistory, 
        /// обеспечивая соответствующую функцию приложения
        /// </summary>
        public List<HistoryRecord> GetHistory(int userId)
        {
            return AppDbContext.Instance.HistoryRecords
                .Include(x => x.Book)
                .Include(x => x.Sender)
                .Include(x => x.Receiver)
                .Where(x =>
                    x.IdSender == userId ||
                    x.IdReceiver == userId)
                .ToList();
        }

        public (int Total, int Received, int Given) GetStatistics(int userId)
        {
            var records = AppDbContext.Instance.HistoryRecords
                .Where(x =>
                    x.IdSender == userId ||
                    x.IdReceiver == userId)
                .ToList();

            return (
                records.Count,
                records.Count(x => x.IdReceiver == userId),
                records.Count(x => x.IdSender == userId)
            );
        }
    }
}