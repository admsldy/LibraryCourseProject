using LibraryServer.Dtos;

namespace LibraryServer.Models
{
    public class BookRequestBookModel
    {
        public int BookId { get; set; }

        public string BookName { get; set; }

        public List<BookRequestBookDto> Books { get; set; } = new List<BookRequestBookDto>();
    }
}