using System.Data;
using LibraryServer.Repositories;

namespace LibraryServer.Services
{
    public class BookFundService
    {
        private readonly BookFundRepository bookFundRepository = new BookFundRepository();

        public DataTable GetBooksForDiscard()
        {
            return bookFundRepository.GetBooksForDiscard();
        }

        public DataTable GetBookCopiesForDiscard(int bookId)
        {
            return bookFundRepository.GetBookCopiesForDiscard(bookId);
        }

        public void DiscardBookCopy(int inventoryId)
        {
            bookFundRepository.DiscardBookCopy(inventoryId);
        }
    }
}