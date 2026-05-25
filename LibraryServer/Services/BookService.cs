using System;
using System.Collections.Generic;
using System.Data;
using LibraryServer.Models;
using LibraryServer.Repositories;
using LibraryServer.Validators;

namespace LibraryServer.Services
{
    public class BookService
    {
        private readonly BookRepository bookRepository = new BookRepository();
        private readonly BookDetailsRepository bookDetailsRepository = new BookDetailsRepository();
        private readonly BookFundRepository bookFundRepository = new BookFundRepository();

        public DataTable GetAllBooks()
        {
            return bookRepository.GetAllBooks();
        }

        public DataTable GetAllAuthors()
        {
            return bookDetailsRepository.GetAllAuthors();
        }

        public DataTable GetAllGenres()
        {
            return bookDetailsRepository.GetAllGenres();
        }

        public DataTable GetAllPublishers()
        {
            return bookDetailsRepository.GetAllPublishers();
        }

        public BookModel GetBookById(int bookId)
        {
            return bookRepository.GetBookById(bookId);
        }

        public List<string> GetBookGenres(int bookId)
        {
            return bookDetailsRepository.GetBookGenres(bookId);
        }

        public List<string> GetBookAuthors(int bookId)
        {
            return bookDetailsRepository.GetBookAuthors(bookId);
        }

        public string AddBook(string bookName, string publisherName, string yearText, string pagesText, string priceText, string copiesText, List<string> genres, List<string> authors)
        {
            string validationError = BookValidator.Validate(bookName, publisherName, yearText, pagesText, priceText, copiesText, genres, authors);
            if (validationError != null)
                return validationError;

            if (bookRepository.ExistsBook(bookName))
                return "Така книга вже існує.";

            int publicationYear = int.Parse(yearText);
            int pages = int.Parse(pagesText);
            decimal price = decimal.Parse(priceText);
            int copies = int.Parse(copiesText);

            BookModel book = new BookModel
            {
                BookName = bookName,
                NamePublisher = publisherName,
                PublicationYear = publicationYear,
                Pages = pages,
                Price = price,
                CopiesNumber = copies
            };

            int bookId = bookRepository.AddBook(book);

            foreach (string genre in genres)
            {
                bookDetailsRepository.AddBookGenre(bookId, genre);
            }

            foreach (string author in authors)
            {
                if (!bookDetailsRepository.AuthorExists(author))
                {
                    bookDetailsRepository.AddAuthor(author);
                }

                bookDetailsRepository.AddBookAuthor(bookId, author);
            }

            bookFundRepository.AddBookFundCopies(bookId, copies);

            return null;
        }

        public string UpdateBook(int bookId, string bookName, string publisherName, string yearText, string pagesText, string priceText, string copiesText, List<string> genres, List<string> authors)
        {
            string validationError = BookValidator.Validate(bookName, publisherName, yearText, pagesText, priceText, copiesText, genres, authors);
            if (validationError != null)
                return validationError;

            BookModel existingBook = bookRepository.GetBookById(bookId);

            if (existingBook != null && existingBook.BookName != bookName && bookRepository.ExistsBook(bookName))
                return "Така книга вже існує.";

            int publicationYear = int.Parse(yearText);
            int pages = int.Parse(pagesText);
            decimal price = decimal.Parse(priceText);
            int newCopies = int.Parse(copiesText);

            BookModel book = new BookModel
            {
                IdLibraryBook = bookId,
                BookName = bookName,
                NamePublisher = publisherName,
                PublicationYear = publicationYear,
                Pages = pages,
                Price = price,
                CopiesNumber = newCopies
            };

            bookRepository.UpdateBook(book);

            bookDetailsRepository.DeleteBookGenres(bookId);
            foreach (string genre in genres)
            {
                bookDetailsRepository.AddBookGenre(bookId, genre);
            }

            bookDetailsRepository.DeleteBookAuthors(bookId);
            foreach (string author in authors)
            {
                if (!bookDetailsRepository.AuthorExists(author))
                {
                    bookDetailsRepository.AddAuthor(author);
                }

                bookDetailsRepository.AddBookAuthor(bookId, author);
            }

            int currentCopies = bookFundRepository.GetCurrentCopiesCount(bookId);

            if (newCopies > currentCopies)
            {
                bookFundRepository.AddAvailableCopies(bookId, newCopies - currentCopies);
            }
            else if (newCopies < currentCopies)
            {
                bookFundRepository.DeleteAvailableCopies(bookId, currentCopies - newCopies);
            }

            return null;
        }

        public void DeleteBook(int bookId)
        {
            bookFundRepository.DeleteBookFund(bookId);
            bookDetailsRepository.DeleteBookGenres(bookId);
            bookDetailsRepository.DeleteBookAuthors(bookId);
            bookRepository.DeleteBook(bookId);
        }

        public DataTable GetBooksForView()
        {
            return bookRepository.GetAllBooks();
        }
    }
}