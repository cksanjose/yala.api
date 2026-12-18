using MediatR;
using Microsoft.EntityFrameworkCore;
using yala.core.Data;
using yala.core.Models;
using yala.core.Queries;

namespace yala.core.QueryHandlers
{
    public class GetBookQueryHandler : IRequestHandler<GetBookQuery, Book?>
    {
        private readonly LibraryDbContext _db;

        public GetBookQueryHandler(LibraryDbContext db)
        {
            _db = db;
        }

        public async Task<Book?> Handle(GetBookQuery request, CancellationToken cancellationToken)
        {
            return await _db.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .FirstOrDefaultAsync(b => b.CoverId == request.CoverId, cancellationToken);
        }
    }
}
