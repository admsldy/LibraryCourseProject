using System.Data;
using System.Text.RegularExpressions;
using LibraryServer.Repositories;
using LibraryServer.Validators;

namespace LibraryServer.Services
{
    public class AuthorService
    {
        private readonly AuthorRepository authorRepository = new AuthorRepository();

        public DataTable GetAllAuthors()
        {
            return authorRepository.GetAllAuthors();
        }

        public string AddAuthor(string authorName)
        {
            string validationError = AuthorValidator.Validate(authorName);
            if (validationError != null)
                return validationError;

            if (authorRepository.ExistsAuthor(authorName))
                return "Такий автор уже існує.";

            authorRepository.AddAuthor(authorName);
            return null;
        }

        public string UpdateAuthor(string oldAuthorName, string newAuthorName)
        {
            string validationError = AuthorValidator.Validate(newAuthorName);
            if (validationError != null)
                return validationError;

            int linkedBooksCount = authorRepository.GetLinkedBooksCount(oldAuthorName);

            if (linkedBooksCount > 0)
                return "Неможливо змінити автора, оскільки він уже прив'язаний до книг.";

            if (oldAuthorName != newAuthorName && authorRepository.ExistsAuthor(newAuthorName))
                return "Такий автор уже існує.";

            authorRepository.UpdateAuthor(oldAuthorName, newAuthorName);
            return null;
        }

        public string DeleteAuthor(string authorName)
        {
            int linkedBooksCount = authorRepository.GetLinkedBooksCount(authorName);

            if (linkedBooksCount > 0)
                return "Неможливо видалити автора, оскільки до нього прив'язані книги.";

            authorRepository.DeleteAuthor(authorName);
            return null;
        }
    }
}