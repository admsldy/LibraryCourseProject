namespace LibraryServer.Models
{
    public class BookModel
    {
        public int IdLibraryBook { get; set; }
        public string BookName { get; set; }
        public string NamePublisher { get; set; }
        public int PublicationYear { get; set; }
        public int Pages { get; set; }
        public decimal Price { get; set; }
        public int CopiesNumber { get; set; }
    }
}