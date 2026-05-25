using LibraryServer.Dtos;
using LibraryServer.RoleServices;
using Microsoft.AspNetCore.Mvc;
using System;

namespace LibraryServer.Controllers
{
    [ApiController]
    [Route("api/reader")]
    public class ReaderController : ControllerBase
    {
        private readonly ReaderModuleService readerModuleService = new ReaderModuleService();

        [HttpGet("catalog")]
        public IActionResult GetCatalog()
        {
            var catalog = readerModuleService.GetCatalog();
            return Ok(catalog);
        }

        [HttpGet("catalog/search")]
        public IActionResult SearchCatalog([FromQuery] string searchText)
        {
            var catalog = readerModuleService.SearchCatalog(searchText ?? "");
            return Ok(catalog);
        }

        [HttpGet("catalog/sort-by-author")]
        public IActionResult GetCatalogSortedByAuthor()
        {
            var catalog = readerModuleService.GetCatalogSortedByAuthor();
            return Ok(catalog);
        }

        [HttpGet("catalog/sort-by-genre")]
        public IActionResult GetCatalogSortedByGenre()
        {
            var catalog = readerModuleService.GetCatalogSortedByGenre();
            return Ok(catalog);
        }

        [HttpPost("bookrequests")]
        public IActionResult CreateBookRequest([FromBody] CreateBookRequestDto dto)
        {
            string error = readerModuleService.CreateBookRequest(dto, out var createdRequest);

            if (error != null)
                return BadRequest(error);

            return Ok(createdRequest);
        }

        [HttpGet("availability/genres")]
        public IActionResult GetGenresForAvailability()
        {
            var data = readerModuleService.GetGenresForAvailability();
            return Ok(data);
        }

        [HttpGet("availability/publishers")]
        public IActionResult GetPublishersForAvailability()
        {
            var data = readerModuleService.GetPublishersForAvailability();
            return Ok(data);
        }

        [HttpGet("availability/authors")]
        public IActionResult GetAuthorsForAvailability()
        {
            var data = readerModuleService.GetAuthorsForAvailability();
            return Ok(data);
        }

        [HttpGet("availability/books")]
        public IActionResult GetFilteredBooks([FromQuery] string filterType, [FromQuery] string filterValue)
        {
            var data = readerModuleService.GetFilteredBooks(filterType, filterValue);
            return Ok(data);
        }

        [HttpGet("statistics/book-popularity")]
        public IActionResult GetBookPopularity([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var data = readerModuleService.GetBookPopularity(startDate, endDate);
            return Ok(data);
        }
    }
}