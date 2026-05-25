using System;
using System.Data;
using LibraryServer.Models;
using LibraryServer.Services;
using LibraryServer.Dtos;
using LibraryServer.Storage;
using System.Text.RegularExpressions;
using LibraryServer.Repositories;

namespace LibraryServer.RoleServices
{
    public class ReaderModuleService
    {
        private readonly CatalogService catalogService = new CatalogService();
        private readonly StatisticsService statisticsService = new StatisticsService();
        private readonly BookRequestRepository bookRequestRepository = new BookRequestRepository();

        public DataTable GetCatalog()
        {
            return catalogService.GetCatalog();
        }

        public string CreateBookRequest(CreateBookRequestDto dto, out BookRequestModel createdRequest)
        {
            createdRequest = null;

            if (dto == null)
                return "Запит не може бути порожнім.";

            if (string.IsNullOrWhiteSpace(dto.ReaderName))
                return "ПІБ читача не може бути порожнім.";

            if (!Regex.IsMatch(dto.ReaderName, @"^[a-zA-Zа-яА-ЯіІїЇєЄґҐ\s]+$"))
                return "ПІБ може містити тільки літери та пробіли.";

            if (string.IsNullOrWhiteSpace(dto.Phone))
                return "Телефон не може бути порожнім.";

            if (!Regex.IsMatch(dto.Phone, @"^\d{9}$"))
                return "Телефон повинен містити 9 цифр після +380.";

            if (string.IsNullOrWhiteSpace(dto.Address))
                return "Адреса не може бути порожньою.";

            if (dto.Books == null || dto.Books.Count == 0)
                return "Потрібно обрати хоча б одну книгу.";

            createdRequest = bookRequestRepository.CreateBookRequest(dto);

            return null;
        }

        public DataTable SearchCatalog(string searchText)
        {
            return catalogService.SearchCatalog(searchText);
        }

        public DataTable GetCatalogSortedByAuthor()
        {
            return catalogService.GetCatalogSortedByAuthor();
        }

        public DataTable GetCatalogSortedByGenre()
        {
            return catalogService.GetCatalogSortedByGenre();
        }

        public DataTable GetGenresForAvailability()
        {
            return catalogService.GetGenresForAvailability();
        }

        public DataTable GetPublishersForAvailability()
        {
            return catalogService.GetPublishersForAvailability();
        }

        public DataTable GetAuthorsForAvailability()
        {
            return catalogService.GetAuthorsForAvailability();
        }

        public DataTable GetFilteredBooks(string filterType, string filterValue)
        {
            return catalogService.GetFilteredBooks(filterType, filterValue);
        }

        public DataTable GetBookPopularity(DateTime? startDate, DateTime? endDate)
        {
            return statisticsService.GetBookPopularity(startDate, endDate);
        }
    }
}