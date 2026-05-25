using System.Collections.Generic;

namespace Library.Dtos
{
    public class AuthorStatisticsRequestDto
    {
        public List<string> AuthorNames { get; set; } = new List<string>();
    }
}