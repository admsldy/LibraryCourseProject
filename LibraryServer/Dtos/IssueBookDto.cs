using System;

namespace LibraryServer.Dtos
{
    public class IssueBookDto
    {
        public int ReaderId { get; set; }

        public int LibraryBookId { get; set; }

        public DateTime IssueDate { get; set; }
    }
}