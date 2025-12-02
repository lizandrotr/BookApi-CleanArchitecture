using Application.DTOs.Authors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorResponseDto>> GetAllAsync();
        Task<AuthorResponseDto> CreateAsync(CreateAuthorDto dto);
        Task<AuthorResponseDto?> UpdateAsync(Guid id, UpdateAuthorDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
