using System;
using System.Collections.Generic;
using System.Data;
using LibraryServer.Repositories;

namespace LibraryServer.Services
{
    public class StatisticsService
    {
        private readonly StatisticsRepository statisticsRepository = new StatisticsRepository();

        public DataTable GetTopReaders()
        {
            return statisticsRepository.GetTopReaders();
        }

        public DataTable GetBookStatusData(int bookId)
        {
            return statisticsRepository.GetBookStatusData(bookId);
        }

        public DataTable GetBooksTakenStatistics(List<int> bookIds, List<string> bookNames)
        {
            return statisticsRepository.GetBooksTakenStatistics(bookIds, bookNames);
        }

        public DataTable GetAuthorStatistics(List<string> authorNames)
        {
            return statisticsRepository.GetAuthorStatistics(authorNames);
        }

        public DataTable GetBookPopularity(DateTime? startDate, DateTime? endDate)
        {
            return statisticsRepository.GetBookPopularity(startDate, endDate);
        }
    }
}