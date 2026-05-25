using System;

namespace LibraryServer.Dtos
{
    public class ReturnBookDto
    {
        public int ReaderId { get; set; }

        public int InventoryId { get; set; }

        public DateTime ReturnDate { get; set; }
    }
}