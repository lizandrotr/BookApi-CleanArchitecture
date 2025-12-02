using Application.DTOs.Books;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookResponseDto>> GetAllAsync(string? title, string? author, int page, int size);
        Task<BookResponseDto?> GetByIdAsync(Guid id);
        Task<BookResponseDto> CreateAsync(CreateBookDto dto);
        Task<BookResponseDto?> UpdateAsync(Guid id, UpdateBookDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ValidateIsbnAsync(string isbn);
        Task<IEnumerable<BookResponseDto>> MassiveUploadAsync(IFormFile csvFile);
    }
}
