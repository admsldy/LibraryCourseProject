using System.Data;
using LibraryServer.Repositories;

namespace LibraryServer.Services
{
    public class CatalogService
    {
        private readonly BookRepository bookRepository = new BookRepository();
        private readonly CatalogRepository catalogRepository = new CatalogRepository();

        public DataTable GetCatalog()
        {
            return bookRepository.GetAllBooks();
        }

        public DataTable SearchCatalog(string searchText)
        {
            return catalogRepository.SearchCatalog(searchText);
        }

        public DataTable GetCatalogSortedByAuthor()
        {
            return catalogRepository.GetCatalogSortedByAuthor();
        }

        public DataTable GetCatalogSortedByGenre()
        {
            return catalogRepository.GetCatalogSortedByGenre();
        }

        public DataTable GetGenresForAvailability()
        {
            return catalogRepository.GetGenresForAvailability();
        }

        public DataTable GetPublishersForAvailability()
        {
            return catalogRepository.GetPublishersForAvailability();
        }

        public DataTable GetAuthorsForAvailability()
        {
            return catalogRepository.GetAuthorsForAvailability();
        }

        public DataTable GetFilteredBooks(string filterType, string filterValue)
        {
            return catalogRepository.GetFilteredBooks(filterType, filterValue);
        }
    }
}