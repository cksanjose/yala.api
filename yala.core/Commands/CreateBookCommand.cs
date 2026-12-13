using MediatR;
using yala.core.Models;

namespace yala.core.Commands
{
    public class CreateBookCommand : IRequest<Book>
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public string? CoverUrl { get; set; }
        public Genre Genre { get; set; } = null!;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int AuthorId { get; set; }
    }
}
