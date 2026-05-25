using System.Collections.Generic;

namespace LibraryServer.Dtos
{
    public class BookDetailsDto
    {
        public int IdLibraryBook { get; set; }

        public string BookName { get; set; }

        public string PublisherName { get; set; }

        public int PublicationYear { get; set; }

        public int Pages { get; set; }

        public decimal Price { get; set; }

        public int CopiesNumber { get; set; }

        public List<string> Genres { get; set; } = new List<string>();

        public List<string> Authors { get; set; } = new List<string>();
    }
}