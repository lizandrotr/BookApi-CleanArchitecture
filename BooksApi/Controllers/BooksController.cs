using Application.DTOs.Books;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BooksApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? title,
            [FromQuery] string? author,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            return Ok(await _bookService.GetAllAsync(title, author, page, size));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var book = await _bookService.GetByIdAsync(id);
            return book == null ? NotFound() : Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookDto dto)
        {
            var created = await _bookService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateBookDto dto)
        {
            var updated = await _bookService.UpdateAsync(id, dto);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            return await _bookService.DeleteAsync(id) ? NoContent() : NotFound();
        }

        [HttpGet("validation/{isbn}")]
        public async Task<IActionResult> ValidateIsbn(string isbn)
        {
            return Ok(new { isbn, isValid = await _bookService.ValidateIsbnAsync(isbn) });
        }

        [HttpPost("massive")]
        public async Task<IActionResult> MassiveUpload(IFormFile file)
        {
            return Ok(await _bookService.MassiveUploadAsync(file));
        }
    }
}
