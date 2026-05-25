using System.Collections.Generic;

namespace LibraryServer.Dtos
{
    public class BookDto
    {
        public int IdLibraryBook { get; set; }

        public string BookName { get; set; }

        public string PublisherName { get; set; }

        public string PublicationYear { get; set; }

        public string Pages { get; set; }

        public string Price { get; set; }

        public string CopiesNumber { get; set; }

        public List<string> Genres { get; set; } = new List<string>();

        public List<string> Authors { get; set; } = new List<string>();
    }
}