namespace LibraryServer.Dtos
{
    public class LoginResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public string Role { get; set; }
    }
}