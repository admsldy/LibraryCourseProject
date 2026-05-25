using System.Collections.Generic;

namespace LibraryServer.Dtos
{
    public class AuthorStatisticsRequestDto
    {
        public List<string> AuthorNames { get; set; } = new List<string>();
    }
}