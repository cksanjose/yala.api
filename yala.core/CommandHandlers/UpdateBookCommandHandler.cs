using Ardalis.GuardClauses;
using MediatR;
using Microsoft.EntityFrameworkCore;
using yala.core.Commands;
using yala.core.Data;
using yala.core.Models;

namespace yala.core.CommandHandlers
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, Book?>
    {
        private readonly LibraryDbContext _db;

        public UpdateBookCommandHandler(LibraryDbContext db)
        {
            _db = db;
        }

        public async Task<Book?> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            Guard.Against.Null(request, nameof(request));
            Guard.Against.NullOrEmpty(request.Isbn, nameof(request.Isbn));

            var book = await _db.Books
                .FirstOrDefaultAsync(b => b.Isbn == request.Isbn, cancellationToken) ?? throw new InvalidOperationException("Book not found");

            book.Price = request.Price;
            book.Stock = request.Stock;

            var genre = await _db.Genres.FindAsync([request.GenreId], cancellationToken);
            if (genre is not null)
                book.Genre = genre;

            await _db.SaveChangesAsync(cancellationToken);

            return book;
        }
    }
}
