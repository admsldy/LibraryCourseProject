using LibraryServer.Dtos;
using LibraryServer.RoleServices;
using Microsoft.AspNetCore.Mvc;
using LibraryServer.Dtos;

namespace LibraryServer.Controllers
{
    [ApiController]
    [Route("api/librarian")]
    public class LibrarianController : ControllerBase
    {
        private readonly LibrarianModuleService librarianModuleService = new LibrarianModuleService();

        [HttpGet("bookrequests/active")]
        public IActionResult GetActiveBookRequests()
        {
            var requests = librarianModuleService.GetActiveBookRequests();
            return Ok(requests);
        }

        [HttpPut("bookrequests/{id}/status")]
        public IActionResult UpdateBookRequestStatus(int id, [FromBody] UpdateBookRequestStatusDto dto)
        {
            string error = librarianModuleService.UpdateBookRequestStatus(id, dto.Status);

            if (error != null)
                return BadRequest(error);

            return Ok("Статус заявки успішно оновлено.");
        }

        [HttpGet("discard/books")]
        public IActionResult GetBooksForDiscard()
        {
            var books = librarianModuleService.GetBooksForDiscard();
            return Ok(books);
        }

        [HttpGet("discard/books/{bookId}/copies")]
        public IActionResult GetBookCopiesForDiscard(int bookId)
        {
            var copies = librarianModuleService.GetBookCopiesForDiscard(bookId);
            return Ok(copies);
        }

        [HttpPut("discard/copies/{inventoryId}")]
        public IActionResult DiscardBookCopy(int inventoryId)
        {
            string error = librarianModuleService.DiscardBookCopy(inventoryId);

            if (error != null)
                return BadRequest(error);

            return Ok("Примірник успішно списано.");
        }

        [HttpGet("readers")]
        public IActionResult GetAllReaders()
        {
            var readers = librarianModuleService.GetAllReaders();
            return Ok(readers);
        }

        [HttpGet("readers/{id}")]
        public IActionResult GetReaderById(int id)
        {
            var reader = librarianModuleService.GetReaderById(id);

            if (reader == null)
                return NotFound("Читача не знайдено.");

            return Ok(reader);
        }

        [HttpPost("readers")]
        public IActionResult AddReader([FromBody] ReaderDto dto)
        {
            string error = librarianModuleService.AddReader(dto.ReaderName, dto.Address, dto.Phone);

            if (error != null)
                return BadRequest(error);

            return Ok("Читача успішно додано.");
        }

        [HttpPut("readers/{id}")]
        public IActionResult UpdateReader(int id, [FromBody] ReaderDto dto)
        {
            string error = librarianModuleService.UpdateReader(id, dto.ReaderName, dto.Address, dto.Phone);

            if (error != null)
                return BadRequest(error);

            return Ok("Дані читача успішно оновлено.");
        }

        [HttpDelete("readers/{id}")]
        public IActionResult DeleteReader(int id)
        {
            string error = librarianModuleService.DeleteReader(id);

            if (error != null)
                return BadRequest(error);

            return Ok("Читача успішно видалено.");
        }

        [HttpGet("readers/exists-by-phone/{phone}")]
        public IActionResult CheckReaderByPhone(string phone)
        {
            var result = librarianModuleService.CheckReaderByPhone(phone);
            return Ok(result);
        }

        [HttpGet("issue/readers")]
        public IActionResult GetReadersForIssue()
        {
            var readers = librarianModuleService.GetReadersForIssue();
            return Ok(readers);
        }

        [HttpGet("issue/books")]
        public IActionResult GetBooksForIssue()
        {
            var books = librarianModuleService.GetBooksForIssue();
            return Ok(books);
        }

        [HttpPost("issue")]
        public IActionResult IssueBook([FromBody] IssueBookDto dto)
        {
            string error = librarianModuleService.IssueBook(dto.ReaderId, dto.LibraryBookId, dto.IssueDate);

            if (error != null)
                return BadRequest(error);

            return Ok("Книга успішно видана.");
        }

        [HttpGet("return/readers")]
        public IActionResult GetReadersForReturn()
        {
            var readers = librarianModuleService.GetReadersForReturn();
            return Ok(readers);
        }

        [HttpGet("return/books/{readerId}")]
        public IActionResult GetBooksForReturn(int readerId)
        {
            var books = librarianModuleService.GetBooksForReturn(readerId);
            return Ok(books);
        }

        [HttpPost("return")]
        public IActionResult ReturnBook([FromBody] ReturnBookDto dto)
        {
            string error = librarianModuleService.ReturnBook(dto.ReaderId, dto.InventoryId, dto.ReturnDate);

            if (error != null)
                return BadRequest(error);

            return Ok("Книга успішно повернена.");
        }

        [HttpPost("bookrequests/{id}/create-reader")]
        public IActionResult CreateReaderFromRequest(int id)
        {
            string error = librarianModuleService.CreateReaderFromRequest(id);

            if (error != null)
                return BadRequest(error);

            return Ok("Читача успішно додано.");
        }

        [HttpGet("statistics/top-readers")]
        public IActionResult GetTopReaders()
        {
            var data = librarianModuleService.GetTopReaders();
            return Ok(data);
        }

        [HttpGet("statistics/book-status/{bookId}")]
        public IActionResult GetBookStatusData(int bookId)
        {
            var data = librarianModuleService.GetBookStatusData(bookId);
            return Ok(data);
        }

        [HttpPost("statistics/books-taken")]
        public IActionResult GetBooksTakenStatistics([FromBody] BooksTakenStatisticsRequestDto dto)
        {
            var data = librarianModuleService.GetBooksTakenStatistics(dto.BookIds, dto.BookNames);
            return Ok(data);
        }

        [HttpPost("statistics/authors")]
        public IActionResult GetAuthorStatistics([FromBody] AuthorStatisticsRequestDto dto)
        {
            var data = librarianModuleService.GetAuthorStatistics(dto.AuthorNames);
            return Ok(data);
        }

        [HttpGet("statistics/authors-list")]
        public IActionResult GetAuthorsForStatistics()
        {
            var data = librarianModuleService.GetAuthorsForStatistics();
            return Ok(data);
        }

        [HttpGet("reader-card/readers")]
        public IActionResult GetReadersForSelection()
        {
            var readers = librarianModuleService.GetReadersForSelection();
            return Ok(readers);
        }

        [HttpGet("reader-card/readers/{id}")]
        public IActionResult GetReaderCardInfo(int id)
        {
            var reader = librarianModuleService.GetReaderById(id);

            if (reader == null)
                return NotFound("Читача не знайдено.");

            return Ok(reader);
        }

        [HttpGet("reader-card/readers/{id}/books")]
        public IActionResult GetReaderBooks(int id)
        {
            var books = librarianModuleService.GetReaderBooks(id);
            return Ok(books);
        }
    }
}