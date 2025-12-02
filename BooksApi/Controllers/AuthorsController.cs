using Application.DTOs.Authors;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BooksApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _service;

        public AuthorsController(IAuthorService service)
        {
            _service = service;
        }

        // GET api/authors
        [HttpGet(Name = "ObtenerAutores")]
        public async Task<IActionResult> GetAuthors()
        {
            var authors = await _service.GetAllAsync();
            return Ok(authors);
        }

        // POST api/authors
        [HttpPost(Name = "CrearAutor")]
        public async Task<IActionResult> CreateAuthor(CreateAuthorDto dto)
        {
            var createdAuthor = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAuthors), createdAuthor);
        }

        // PATCH api/authors/{id}
        [HttpPatch("{id}", Name = "ActualizarAutor")]
        public async Task<IActionResult> UpdateAuthor(Guid id, UpdateAuthorDto dto)
        {
            var updatedAuthor = await _service.UpdateAsync(id, dto);
            if (updatedAuthor == null)
                return NotFound();

            return Ok(updatedAuthor);
        }

        // DELETE api/authors/{id}
        [HttpDelete("{id}", Name = "EliminarAutor")]
        public async Task<IActionResult> DeleteAuthor(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
