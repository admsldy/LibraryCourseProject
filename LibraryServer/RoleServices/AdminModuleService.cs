using System.Data;
using LibraryServer.Services;
using LibraryServer.Repositories;
using System.Collections.Generic;
using LibraryServer.Models;
using LibraryServer.Dtos;

namespace LibraryServer.RoleServices
{
    public class AdminModuleService
    {
        private readonly BookService bookService = new BookService();
        private readonly AuthorService authorService = new AuthorService();
        private readonly GenreService genreService = new GenreService();
        private readonly PublisherService publisherService = new PublisherService();

        private readonly AuthorRepository authorRepository = new AuthorRepository();
        private readonly PublisherRepository publisherRepository = new PublisherRepository();
        private readonly GenreRepository genreRepository = new GenreRepository();

        public string AddAuthor(string authorName)
        {
            if (string.IsNullOrWhiteSpace(authorName))
                return "Ім'я автора не може бути порожнім.";

            if (authorRepository.ExistsAuthor(authorName))
                return "Такий автор уже існує.";

            authorRepository.AddAuthor(authorName);
            return null;
        }

        public string UpdateAuthor(string oldAuthorName, string newAuthorName)
        {
            if (string.IsNullOrWhiteSpace(oldAuthorName))
                return "Не обрано автора для редагування.";

            if (string.IsNullOrWhiteSpace(newAuthorName))
                return "Нове ім'я автора не може бути порожнім.";

            if (oldAuthorName != newAuthorName && authorRepository.ExistsAuthor(newAuthorName))
                return "Автор з таким ім'ям уже існує.";

            int linkedBooksCount = authorRepository.GetLinkedBooksCount(oldAuthorName);

            if (linkedBooksCount > 0)
                return "Неможливо редагувати автора, оскільки він пов'язаний з книгами.";

            authorRepository.UpdateAuthor(oldAuthorName, newAuthorName);
            return null;
        }

        public string DeleteAuthor(string authorName)
        {
            if (string.IsNullOrWhiteSpace(authorName))
                return "Не обрано автора для видалення.";

            int linkedBooksCount = authorRepository.GetLinkedBooksCount(authorName);

            if (linkedBooksCount > 0)
                return "Неможливо видалити автора, оскільки він пов'язаний з книгами.";

            authorRepository.DeleteAuthor(authorName);
            return null;
        }

        public string AddGenre(string genreName)
        {
            if (string.IsNullOrWhiteSpace(genreName))
                return "Назва жанру не може бути порожньою.";

            if (genreRepository.ExistsGenre(genreName))
                return "Такий жанр уже існує.";

            genreRepository.AddGenre(genreName);
            return null;
        }

        public string UpdateGenre(string oldGenreName, string newGenreName)
        {
            if (string.IsNullOrWhiteSpace(oldGenreName))
                return "Не обрано жанр для редагування.";

            if (string.IsNullOrWhiteSpace(newGenreName))
                return "Нова назва жанру не може бути порожньою.";

            if (oldGenreName != newGenreName && genreRepository.ExistsGenre(newGenreName))
                return "Жанр з такою назвою вже існує.";

            int linkedBooksCount = genreRepository.GetLinkedBooksCount(oldGenreName);

            if (linkedBooksCount > 0)
                return "Неможливо редагувати жанр, оскільки він пов'язаний з книгами.";

            genreRepository.UpdateGenre(oldGenreName, newGenreName);
            return null;
        }

        public string DeleteGenre(string genreName)
        {
            if (string.IsNullOrWhiteSpace(genreName))
                return "Не обрано жанр для видалення.";

            int linkedBooksCount = genreRepository.GetLinkedBooksCount(genreName);

            if (linkedBooksCount > 0)
                return "Неможливо видалити жанр, оскільки він пов'язаний з книгами.";

            genreRepository.DeleteGenre(genreName);
            return null;
        }

        public string AddPublisher(string publisherName)
        {
            if (string.IsNullOrWhiteSpace(publisherName))
                return "Назва видавництва не може бути порожньою.";

            if (publisherRepository.ExistsPublisher(publisherName))
                return "Таке видавництво вже існує.";

            publisherRepository.AddPublisher(publisherName);
            return null;
        }

        public string UpdatePublisher(string oldPublisherName, string newPublisherName)
        {
            if (string.IsNullOrWhiteSpace(oldPublisherName))
                return "Не обрано видавництво для редагування.";

            if (string.IsNullOrWhiteSpace(newPublisherName))
                return "Нова назва видавництва не може бути порожньою.";

            if (oldPublisherName != newPublisherName && publisherRepository.ExistsPublisher(newPublisherName))
                return "Видавництво з такою назвою вже існує.";

            int linkedBooksCount = publisherRepository.GetLinkedBooksCount(oldPublisherName);

            if (linkedBooksCount > 0)
                return "Неможливо редагувати видавництво, оскільки воно пов'язане з книгами.";

            publisherRepository.UpdatePublisher(oldPublisherName, newPublisherName);
            return null;
        }

        public string DeletePublisher(string publisherName)
        {
            if (string.IsNullOrWhiteSpace(publisherName))
                return "Не обрано видавництво для видалення.";

            int linkedBooksCount = publisherRepository.GetLinkedBooksCount(publisherName);

            if (linkedBooksCount > 0)
                return "Неможливо видалити видавництво, оскільки воно пов'язане з книгами.";

            publisherRepository.DeletePublisher(publisherName);
            return null;
        }

        public DataTable GetBooks()
        {
            return bookService.GetAllBooks();
        }

        public DataTable GetAuthors()
        {
            return authorService.GetAllAuthors();
        }

        public DataTable GetGenres()
        {
            return genreService.GetAllGenres();
        }

        public DataTable GetPublishers()
        {
            return publisherService.GetAllPublishers();
        }

        public DataTable GetAllBooks()
        {
            return bookService.GetAllBooks();
        }

        public DataTable GetBooksForView()
        {
            return bookService.GetBooksForView();
        }

        public BookDetailsDto GetBookDetails(int bookId)
        {
            BookModel book = bookService.GetBookById(bookId);

            if (book == null)
                return null;

            return new BookDetailsDto
            {
                IdLibraryBook = book.IdLibraryBook,
                BookName = book.BookName,
                PublisherName = book.NamePublisher,
                PublicationYear = book.PublicationYear,
                Pages = book.Pages,
                Price = book.Price,
                CopiesNumber = book.CopiesNumber,
                Genres = bookService.GetBookGenres(bookId),
                Authors = bookService.GetBookAuthors(bookId)
            };
        }

        public string AddBook(BookDto dto)
        {
            return bookService.AddBook(
                dto.BookName,
                dto.PublisherName,
                dto.PublicationYear,
                dto.Pages,
                dto.Price,
                dto.CopiesNumber,
                dto.Genres,
                dto.Authors);
        }

        public string UpdateBook(int bookId, BookDto dto)
        {
            return bookService.UpdateBook(
                bookId,
                dto.BookName,
                dto.PublisherName,
                dto.PublicationYear,
                dto.Pages,
                dto.Price,
                dto.CopiesNumber,
                dto.Genres,
                dto.Authors);
        }

        public string DeleteBook(int bookId)
        {
            try
            {
                bookService.DeleteBook(bookId);
                return null;
            }
            catch
            {
                return "Неможливо видалити книгу, оскільки з нею пов'язані записи в системі.";
            }
        }
    }
}