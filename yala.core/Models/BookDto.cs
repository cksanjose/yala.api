using System;
using System.Collections.Generic;
using System.Text;

namespace yala.core.Models
{
    public class BookDto
    {
        public Guid Id { get; set; }
        public int? CoverId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        public int? PublicationYear { get; set; }
        public string? CoverUrl { get; set; } = string.Empty;
        public string? Genre { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int AuthorId { get; set; }
        public string? AuthorName { get; set; } = string.Empty;
    }
}
