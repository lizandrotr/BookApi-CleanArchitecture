using Application.DTOs.Authors;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repo;

        public AuthorService(IAuthorRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<AuthorResponseDto>> GetAllAsync()
        {
            var authors = await _repo.GetAllAsync();

            return authors.Select(a => new AuthorResponseDto
            {
                Id = a.Id,
                Name = a.Name
            });
        }

        public async Task<AuthorResponseDto> CreateAsync(CreateAuthorDto dto)
        {
            var author = new Author { Name = dto.Name };
            await _repo.CreateAsync(author);

            return new AuthorResponseDto
            {
                Id = author.Id,
                Name = author.Name
            };
        }

        public async Task<AuthorResponseDto?> UpdateAsync(Guid id, UpdateAuthorDto dto)
        {
            var author = await _repo.GetByIdAsync(id);
            if (author == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.Name))
                author.Name = dto.Name;

            await _repo.UpdateAsync(author);

            return new AuthorResponseDto
            {
                Id = author.Id,
                Name = author.Name
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
