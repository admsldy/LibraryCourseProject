using System.Text.RegularExpressions;

namespace LibraryServer.Validators
{
    public static class AuthorValidator
    {
        public static string Validate(string authorName)
        {
            if (string.IsNullOrWhiteSpace(authorName) || !Regex.IsMatch(authorName, @"^[a-zA-Zа-яА-ЯіІїЇєЄґҐ\s]+$"))
                return "Ім'я автора повинно містити тільки літери та пробіли.";

            return null;
        }
    }
}