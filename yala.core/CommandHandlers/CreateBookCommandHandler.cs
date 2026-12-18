using Ardalis.GuardClauses;
using MediatR;
using Microsoft.EntityFrameworkCore;
using yala.core.Commands;
using yala.core.Data;
using yala.core.Models;

namespace yala.core.CommandHandlers
{
    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, BookDto>
    {
        private readonly LibraryDbContext _db;

        public CreateBookCommandHandler(LibraryDbContext db)
        {
            _db = db;
        }

        public async Task<BookDto> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            Guard.Against.Null(request, nameof(request));
            Guard.Against.NullOrWhiteSpace(request.Title, nameof(request.Title));
            Guard.Against.NullOrWhiteSpace(request.AuthorName, nameof(request.AuthorName));
            Guard.Against.EnumOutOfRange<Enums.Genre>(request.GenreId, nameof(request.GenreId));
            Guard.Against.Negative(request.Price, nameof(request.Price));
            Guard.Against.Negative(request.Stock, nameof(request.Stock));

            var authorName = request.AuthorName.Trim();
            var author = await _db.Authors.FirstOrDefaultAsync(a => a.Name == authorName, cancellationToken)
                ?? _db.Authors.Add(new Author { Name = authorName }).Entity;

            // Genres mirror the Genre enum; add the row the first time a genre is used.
            var genre = await _db.Genres.FindAsync([request.GenreId], cancellationToken)
                ?? _db.Genres.Add(new Genre { Id = request.GenreId, Name = ((Enums.Genre)request.GenreId).ToString() }).Entity;

            var book = new Book
            {
                Id = request.Id == Guid.Empty ? Guid.NewGuid() : request.Id,
                CoverId = request.CoverId,
                Title = request.Title.Trim(),
                Isbn = request.Isbn,
                PublicationYear = request.PublicationYear,
                CoverUrl = request.CoverUrl,
                Genre = genre,
                Price = request.Price,
                Stock = request.Stock,
                Author = author,
            };

            _db.Books.Add(book);
            await _db.SaveChangesAsync(cancellationToken);

            return new BookDto
            {
                Id = book.Id,
                CoverId = book.CoverId,
                Title = book.Title,
                Isbn = book.Isbn,
                PublicationYear = book.PublicationYear,
                CoverUrl = book.CoverUrl,
                Genre = genre.Name,
                Price = book.Price,
                Stock = book.Stock,
                AuthorId = author.Id,
                AuthorName = author.Name,
            };
        }
    }
}
