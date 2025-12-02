using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Book
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Isbn { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? CoverUrl { get; set; }

        public int PublicationYear { get; set; }

        // Relationship
        public Guid AuthorId { get; set; }

        public Author? Author { get; set; }
    }
}
