using System.Text.RegularExpressions;

namespace LibraryServer.Validators
{
    public static class GenreValidator
    {
        public static string Validate(string genreName)
        {
            if (string.IsNullOrWhiteSpace(genreName) || !Regex.IsMatch(genreName, @"^[a-zA-Zа-яА-ЯіІїЇєЄґҐ\s]+$"))
                return "Назва жанру повинна містити тільки літери та пробіли.";

            return null;
        }
    }
}