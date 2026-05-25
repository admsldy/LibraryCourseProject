namespace LibraryServer.Dtos
{
    public class ReaderCheckResultDto
    {
        public bool Exists { get; set; }

        public int? ReaderId { get; set; }

        public string Message { get; set; }
    }
}