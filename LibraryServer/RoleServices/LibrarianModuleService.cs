using System;
using LibraryServer.Models;
using System.Linq;
using LibraryServer.Services;
using LibraryServer.Dtos;
using System.Data;
using System.Collections.Generic;
using LibraryServer.Repositories;

namespace LibraryServer.RoleServices
{
    public class LibrarianModuleService
    {
        private readonly ReaderService readerService = new ReaderService();
        private readonly IssueReturnService issueReturnService = new IssueReturnService();
        private readonly BookFundService bookFundService = new BookFundService();
        private readonly StatisticsService statisticsService = new StatisticsService();
        private readonly BookService bookService = new BookService();
        private readonly BookRequestRepository bookRequestRepository = new BookRequestRepository();

        public object GetActiveBookRequests()
        {
            return bookRequestRepository.GetAllBookRequests()
                .Where(request => request.Status == "Нова")
                .Select(request => new
                {
                    request.Id,
                    ReaderName = request.ReaderName,
                    Phone = request.Phone,
                    Address = request.Address,
                    Books = string.Join(", ", request.Books.Select(book => book.BookName)),
                    RequestDate = request.RequestDate.ToString("dd.MM.yyyy HH:mm"),
                    Status = request.Status
                })
                .ToList();
        }

        public DataTable GetBooksForDiscard()
        {
            return bookFundService.GetBooksForDiscard();
        }

        public DataTable GetBookCopiesForDiscard(int bookId)
        {
            return bookFundService.GetBookCopiesForDiscard(bookId);
        }

        public string DiscardBookCopy(int inventoryId)
        {
            try
            {
                bookFundService.DiscardBookCopy(inventoryId);
                return null;
            }
            catch
            {
                return "Помилка при списанні примірника книги.";
            }
        }

        public string UpdateBookRequestStatus(int id, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return "Статус не може бути порожнім.";

            if (status != "Виконана" && status != "Відхилена")
                return "Недопустимий статус заявки.";

            BookRequestModel request = bookRequestRepository.GetBookRequestById(id);

            if (request == null)
                return "Заявку не знайдено.";

            bookRequestRepository.UpdateRequestStatus(id, status);

            return null;
        }

        public ReaderCheckResultDto CheckReaderByPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return new ReaderCheckResultDto
                {
                    Exists = false,
                    ReaderId = null,
                    Message = "Телефон не може бути порожнім."
                };
            }

            ReaderModel reader = readerService.GetReaderByPhone(phone);

            if (reader == null)
            {
                return new ReaderCheckResultDto
                {
                    Exists = false,
                    ReaderId = null,
                    Message = "Читача з таким телефоном не знайдено."
                };
            }

            return new ReaderCheckResultDto
            {
                Exists = true,
                ReaderId = reader.IdReaderCard,
                Message = "Читач уже існує в базі."
            };
        }

        public string CreateReaderFromRequest(int requestId)
        {
            BookRequestModel request = bookRequestRepository.GetBookRequestById(requestId);

            if (request == null)
                return "Заявку не знайдено.";

            ReaderModel existingReader = readerService.GetReaderByPhone(request.Phone);

            if (existingReader != null)
                return "Читач із таким телефоном уже існує.";

            string error = readerService.AddReader(
                request.ReaderName,
                request.Address,
                request.Phone);

            if (error != null)
                return error;

            return null;
        }

        public DataTable GetAllReaders()
        {
            return readerService.GetAllReaders();
        }

        public ReaderModel GetReaderById(int readerId)
        {
            return readerService.GetReaderById(readerId);
        }

        public string AddReader(string readerName, string address, string phone)
        {
            return readerService.AddReader(readerName, address, phone);
        }

        public string UpdateReader(int readerId, string readerName, string address, string phone)
        {
            return readerService.UpdateReader(readerId, readerName, address, phone);
        }

        public string DeleteReader(int readerId)
        {
            try
            {
                readerService.DeleteReader(readerId);
                return null;
            }
            catch
            {
                return "Неможливо видалити читача, оскільки з ним пов'язані записи видачі книг.";
            }
        }

        public DataTable GetReadersForIssue()
        {
            return issueReturnService.GetReadersForIssue();
        }

        public DataTable GetBooksForIssue()
        {
            return issueReturnService.GetBooksForIssue();
        }

        public DataTable GetReadersForReturn()
        {
            return issueReturnService.GetReadersForReturn();
        }

        public DataTable GetBooksForReturn(int readerId)
        {
            return issueReturnService.GetBooksForReturn(readerId);
        }

        public string IssueBook(int readerId, int libraryBookId, DateTime issueDate)
        {
            return issueReturnService.IssueBook(readerId, libraryBookId, issueDate);
        }

        public string ReturnBook(int readerId, int inventoryId, DateTime returnDate)
        {
            return issueReturnService.ReturnBook(readerId, inventoryId, returnDate);
        }

        public DataTable GetTopReaders()
        {
            return statisticsService.GetTopReaders();
        }

        public DataTable GetBookStatusData(int bookId)
        {
            return statisticsService.GetBookStatusData(bookId);
        }

        public DataTable GetBooksTakenStatistics(List<int> bookIds, List<string> bookNames)
        {
            return statisticsService.GetBooksTakenStatistics(bookIds, bookNames);
        }

        public DataTable GetAuthorStatistics(List<string> authorNames)
        {
            return statisticsService.GetAuthorStatistics(authorNames);
        }

        public DataTable GetAuthorsForStatistics()
        {
            return bookService.GetAllAuthors();
        }

        public DataTable GetReadersForSelection()
        {
            return readerService.GetReadersForSelection();
        }

        public DataTable GetReaderBooks(int readerId)
        {
            return readerService.GetReaderBooks(readerId);
        }
    }
}