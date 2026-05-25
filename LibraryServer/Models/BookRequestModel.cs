using System;
using System.Collections.Generic;

namespace LibraryServer.Models
{
    public class BookRequestModel
    {
        public int Id { get; set; }

        public string ReaderName { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public List<BookRequestBookModel> Books { get; set; } = new List<BookRequestBookModel>();

        public DateTime RequestDate { get; set; }

        public string Status { get; set; }
    }
}