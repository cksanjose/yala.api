using Ardalis.GuardClauses;
using MediatR;
using Microsoft.EntityFrameworkCore;
using yala.core.Commands;
using yala.core.Data;
using yala.core.Models;

namespace yala.core.CommandHandlers
{
    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, Book>
    {
        private readonly LibraryDbContext _db;

        public CreateBookCommandHandler(LibraryDbContext db)
        {
            _db = db;
        }

        public async Task<Book> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            Guard.Against.Null(request, nameof(request));
            Guard.Against.NullOrEmpty(request.Isbn, nameof(request.Isbn));

            var book = await _db.Books
                .FirstOrDefaultAsync(b => b.Isbn == request.Isbn, cancellationToken) ?? throw new InvalidOperationException("Book not found");

            book.Title = request.Title;
            book.PublicationYear = request.PublicationYear;
            book.CoverUrl = request.CoverUrl;
            book.Price = request.Price;
            book.Stock = request.Stock;
            book.AuthorId = request.AuthorId;

            _db.Books.Add(book);
            await _db.SaveChangesAsync(cancellationToken);

            return book;
        }
    }
}
