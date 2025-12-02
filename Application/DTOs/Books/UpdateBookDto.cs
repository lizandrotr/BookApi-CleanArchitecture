using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Books
{
    public class UpdateBookDto
    {
        public string? Title { get; set; }
        public int? PublicationYear { get; set; }
        public Guid? AuthorId { get; set; }
    }
}
