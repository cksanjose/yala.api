using MediatR;
using yala.core.Models;

namespace yala.core.Commands
{
    public class CreateBookCommand : IRequest<BookDto>
    {
        public Guid Id { get; set; }
        public int CoverId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public string? CoverUrl { get; set; }

        /// <summary>
        /// One of the values of <see cref="Enums.Genre"/>.
        /// </summary>
        public int GenreId { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        /// <summary>
        /// The author's name. An author with this name is created if none exists yet.
        /// </summary>
        public string AuthorName { get; set; } = string.Empty;
    }
}
