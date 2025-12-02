using Application.DTOs.Books;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Application.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepo;
        private readonly IAuthorRepository _authorRepo;
        private readonly IIsbnValidator _isbnValidator;
        private readonly ICoverService _coverService;

        public BookService(
            IBookRepository bookRepo,
            IAuthorRepository authorRepo,
            IIsbnValidator isbnValidator,
            ICoverService coverService)
        {
            _bookRepo = bookRepo;
            _authorRepo = authorRepo;
            _isbnValidator = isbnValidator;
            _coverService = coverService;
        }

        // GET ALL
        public async Task<IEnumerable<BookResponseDto>> GetAllAsync(string? title, string? author, int page, int size)
        {
            var books = await _bookRepo.GetAllAsync(title, author, page, size);

            return books.Select(b => new BookResponseDto
            {
                Id = b.Id,
                Isbn = b.Isbn,
                Title = b.Title,
                CoverUrl = b.CoverUrl,
                PublicationYear = b.PublicationYear,
                AuthorId = b.AuthorId,
                AuthorName = b.Author!.Name
            });
        }

        // GET BY ID
        public async Task<BookResponseDto?> GetByIdAsync(Guid id)
        {
            var book = await _bookRepo.GetByIdAsync(id);

            if (book == null) return null;

            return new BookResponseDto
            {
                Id = book.Id,
                Isbn = book.Isbn,
                Title = book.Title,
                CoverUrl = book.CoverUrl,
                PublicationYear = book.PublicationYear,
                AuthorId = book.AuthorId,
                AuthorName = book.Author!.Name
            };
        }

        // CREATE
        public async Task<BookResponseDto> CreateAsync(CreateBookDto dto)
        {
            bool isValid = await _isbnValidator.ValidateAsync(dto.Isbn);
            if (!isValid)
                throw new Exception("Invalid ISBN.");

            var coverUrl = await _coverService.GetCoverUrlAsync(dto.Isbn);

            var book = new Book
            {
                Isbn = dto.Isbn,
                Title = dto.Title,
                PublicationYear = dto.PublicationYear,
                CoverUrl = coverUrl,
                AuthorId = dto.AuthorId
            };

            await _bookRepo.CreateAsync(book);

            return await GetByIdAsync(book.Id);
        }

        // UPDATE
        public async Task<BookResponseDto?> UpdateAsync(Guid id, UpdateBookDto dto)
        {
            var book = await _bookRepo.GetByIdAsync(id);

            if (book == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.Title))
                book.Title = dto.Title!;

            if (dto.PublicationYear is not null)
                book.PublicationYear = dto.PublicationYear.Value;

            if (dto.AuthorId is not null)
                book.AuthorId = dto.AuthorId.Value;

            await _bookRepo.UpdateAsync(book);

            return await GetByIdAsync(book.Id);
        }

        // DELETE
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _bookRepo.DeleteAsync(id);
        }

        // VALIDATE ISBN
        public async Task<bool> ValidateIsbnAsync(string isbn)
        {
            return await _isbnValidator.ValidateAsync(isbn);
        }

        // MASSIVE CSV UPLOAD
        public async Task<IEnumerable<BookResponseDto>> MassiveUploadAsync(IFormFile csvFile)
        {
            var result = new List<BookResponseDto>();

            using var reader = new StreamReader(csvFile.OpenReadStream());

            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                var parts = line.Split(',');

                var isbn = parts[0];
                var title = parts[1];
                var year = int.Parse(parts[2]);
                var authorName = parts[3];

                // Find or create author
                var author = await _authorRepo.GetByNameAsync(authorName)
                           ?? await _authorRepo.CreateAsync(new Author { Name = authorName });

                // Create book
                var dto = new CreateBookDto
                {
                    Isbn = isbn,
                    Title = title,
                    PublicationYear = year,
                    AuthorId = author.Id
                };

                var created = await CreateAsync(dto);
                result.Add(created);
            }

            return result;
        }
    }
}
