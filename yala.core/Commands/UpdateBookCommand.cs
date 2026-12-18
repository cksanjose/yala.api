using MediatR;
using yala.core.Models;

namespace yala.core.Commands
{
    public class UpdateBookCommand : IRequest<Book?>
    {
        public Guid Id { get; set; }
        public int CoverId { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public string? CoverUrl { get; set; }
        public int GenreId { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int AuthorId { get; set; }
    }
}
