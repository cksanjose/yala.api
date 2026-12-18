using Ardalis.GuardClauses;
using MediatR;
using Microsoft.EntityFrameworkCore;
using yala.core.Commands;
using yala.core.Data;

namespace yala.core.CommandHandlers
{
    public class DeleteCommandHandler : IRequestHandler<DeleteCommand, bool>
    {
        private readonly LibraryDbContext _db;

        public DeleteCommandHandler(LibraryDbContext db)
        {
            _db = db;
        }

        public async Task<bool> Handle(DeleteCommand request, CancellationToken cancellationToken)
        {
            Guard.Against.Null(request, nameof(request));
            Guard.Against.Null(request.CoverId, nameof(request.CoverId));

            var book = await _db.Books
                .FirstOrDefaultAsync(b => b.CoverId == request.CoverId, cancellationToken);

            if (book is null)
            {
                throw new InvalidOperationException("Book not found");
            }

            _db.Books.Remove(book);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
