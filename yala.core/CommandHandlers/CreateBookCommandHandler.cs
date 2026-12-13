using MediatR;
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
            var book = new Book
            {
                Title = request.Title,
                Isbn = request.Isbn,
                PublicationYear = request.PublicationYear,
                CoverUrl = request.CoverUrl,
                Genre = request.Genre,
                Price = request.Price,
                Stock = request.Stock,
                AuthorId = request.AuthorId
            };

            _db.Books.Add(book);
            await _db.SaveChangesAsync(cancellationToken);

            return book;
        }
    }
}
