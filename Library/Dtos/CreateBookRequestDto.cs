using System.Collections.Generic;

namespace Library.Dtos
{
    public class CreateBookRequestDto
    {
        public string ReaderName { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public List<BookRequestBookDto> Books { get; set; } = new List<BookRequestBookDto>();
    }
}