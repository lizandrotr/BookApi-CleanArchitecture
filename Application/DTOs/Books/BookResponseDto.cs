using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Books
{
    public class BookResponseDto
    {
        public Guid Id { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? CoverUrl { get; set; }
        public int PublicationYear { get; set; }

        public Guid AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
    }
}
