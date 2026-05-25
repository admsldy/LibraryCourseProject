using LibraryServer.RoleServices;
using Microsoft.AspNetCore.Mvc;
using LibraryServer.Dtos;

namespace LibraryServer.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly AdminModuleService adminModuleService = new AdminModuleService();

        [HttpGet("books")]
        public IActionResult GetBooks()
        {
            var books = adminModuleService.GetBooks();
            return Ok(books);
        }

        [HttpGet("authors")]
        public IActionResult GetAuthors()
        {
            var authors = adminModuleService.GetAuthors();
            return Ok(authors);
        }

        [HttpPost("authors")]
        public IActionResult AddAuthor([FromBody] AuthorDto dto)
        {
            string error = adminModuleService.AddAuthor(dto.AuthorName);

            if (error != null)
                return BadRequest(error);

            return Ok("Автора успішно додано.");
        }

        [HttpPut("authors")]
        public IActionResult UpdateAuthor([FromBody] UpdateAuthorDto dto)
        {
            string error = adminModuleService.UpdateAuthor(dto.OldAuthorName, dto.NewAuthorName);

            if (error != null)
                return BadRequest(error);

            return Ok("Автора успішно оновлено.");
        }

        [HttpDelete("authors/{authorName}")]
        public IActionResult DeleteAuthor(string authorName)
        {
            string error = adminModuleService.DeleteAuthor(authorName);

            if (error != null)
                return BadRequest(error);

            return Ok("Автора успішно видалено.");
        }

        [HttpGet("genres")]
        public IActionResult GetGenres()
        {
            var genres = adminModuleService.GetGenres();
            return Ok(genres);
        }

        [HttpPost("genres")]
        public IActionResult AddGenre([FromBody] GenreDto dto)
        {
            string error = adminModuleService.AddGenre(dto.GenreName);

            if (error != null)
                return BadRequest(error);

            return Ok("Жанр успішно додано.");
        }

        [HttpPut("genres")]
        public IActionResult UpdateGenre([FromBody] UpdateGenreDto dto)
        {
            string error = adminModuleService.UpdateGenre(dto.OldGenreName, dto.NewGenreName);

            if (error != null)
                return BadRequest(error);

            return Ok("Жанр успішно оновлено.");
        }

        [HttpDelete("genres/{genreName}")]
        public IActionResult DeleteGenre(string genreName)
        {
            string error = adminModuleService.DeleteGenre(genreName);

            if (error != null)
                return BadRequest(error);

            return Ok("Жанр успішно видалено.");
        }

        [HttpGet("publishers")]
        public IActionResult GetPublishers()
        {
            var publishers = adminModuleService.GetPublishers();
            return Ok(publishers);
        }

        [HttpPost("publishers")]
        public IActionResult AddPublisher([FromBody] PublisherDto dto)
        {
            string error = adminModuleService.AddPublisher(dto.PublisherName);

            if (error != null)
                return BadRequest(error);

            return Ok("Видавництво успішно додано.");
        }

        [HttpPut("publishers")]
        public IActionResult UpdatePublisher([FromBody] UpdatePublisherDto dto)
        {
            string error = adminModuleService.UpdatePublisher(dto.OldPublisherName, dto.NewPublisherName);

            if (error != null)
                return BadRequest(error);

            return Ok("Видавництво успішно оновлено.");
        }

        [HttpDelete("publishers/{publisherName}")]
        public IActionResult DeletePublisher(string publisherName)
        {
            string error = adminModuleService.DeletePublisher(publisherName);

            if (error != null)
                return BadRequest(error);

            return Ok("Видавництво успішно видалено.");
        }

        [HttpGet("books/view")]
        public IActionResult GetBooksForView()
        {
            var books = adminModuleService.GetBooksForView();
            return Ok(books);
        }

        [HttpGet("books/{id}")]
        public IActionResult GetBookDetails(int id)
        {
            var book = adminModuleService.GetBookDetails(id);

            if (book == null)
                return NotFound("Книгу не знайдено.");

            return Ok(book);
        }

        [HttpPost("books")]
        public IActionResult AddBook([FromBody] BookDto dto)
        {
            string error = adminModuleService.AddBook(dto);

            if (error != null)
                return BadRequest(error);

            return Ok("Книгу успішно додано.");
        }

        [HttpPut("books/{id}")]
        public IActionResult UpdateBook(int id, [FromBody] BookDto dto)
        {
            string error = adminModuleService.UpdateBook(id, dto);

            if (error != null)
                return BadRequest(error);

            return Ok("Книгу успішно оновлено.");
        }

        [HttpDelete("books/{id}")]
        public IActionResult DeleteBook(int id)
        {
            string error = adminModuleService.DeleteBook(id);

            if (error != null)
                return BadRequest(error);

            return Ok("Книгу успішно видалено.");
        }
    }
}