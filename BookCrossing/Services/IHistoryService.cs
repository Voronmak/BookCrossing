using BookCrossing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Services
{
    /// <summary>
    /// Представляет тип IHistoryService и содержит связанную с ним логику приложения
    /// </summary>
    public interface IHistoryService
    {
        List<HistoryRecord> GetHistory(int userId);
        (int Total, int Received, int Given) GetStatistics(int userId);
    }
}
