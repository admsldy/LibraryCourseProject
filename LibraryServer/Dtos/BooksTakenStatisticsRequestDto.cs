using System.Collections.Generic;

namespace LibraryServer.Dtos
{
    public class BooksTakenStatisticsRequestDto
    {
        public List<int> BookIds { get; set; } = new List<int>();

        public List<string> BookNames { get; set; } = new List<string>();
    }
}