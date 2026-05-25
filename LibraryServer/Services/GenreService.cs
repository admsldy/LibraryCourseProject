using System.Data;
using System.Text.RegularExpressions;
using LibraryServer.Repositories;
using LibraryServer.Validators;

namespace LibraryServer.Services
{
    public class GenreService
    {
        private readonly GenreRepository genreRepository = new GenreRepository();

        public DataTable GetAllGenres()
        {
            return genreRepository.GetAllGenres();
        }

        public string AddGenre(string genreName)
        {
            string validationError = GenreValidator.Validate(genreName);
            if (validationError != null)
                return validationError;

            if (genreRepository.ExistsGenre(genreName))
                return "Такий жанр уже існує.";

            genreRepository.AddGenre(genreName);
            return null;
        }

        public string UpdateGenre(string oldGenreName, string newGenreName)
        {
            string validationError = GenreValidator.Validate(newGenreName);
            if (validationError != null)
                return validationError;

            if (oldGenreName != newGenreName && genreRepository.ExistsGenre(newGenreName))
                return "Такий жанр уже існує.";

            genreRepository.UpdateGenre(oldGenreName, newGenreName);
            return null;
        }

        public string DeleteGenre(string genreName)
        {
            int linkedBooksCount = genreRepository.GetLinkedBooksCount(genreName);

            if (linkedBooksCount > 0)
                return "Неможливо видалити жанр, оскільки до нього прив'язані книги.";

            genreRepository.DeleteGenre(genreName);
            return null;
        }
    }
}