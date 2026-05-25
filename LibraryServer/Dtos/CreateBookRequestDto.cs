using System.Collections.Generic;
using LibraryServer.Models;

namespace LibraryServer.Dtos
{
    public class CreateBookRequestDto
    {
        public string ReaderName { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public List<BookRequestBookModel> Books { get; set; } = new List<BookRequestBookModel>();
    }
}