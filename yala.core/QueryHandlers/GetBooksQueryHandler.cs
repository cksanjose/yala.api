using MediatR;
using Microsoft.EntityFrameworkCore;
using yala.core.Data;
using yala.core.Models;
using yala.core.Queries;

namespace yala.core.QueryHandlers
{
    public class GetBooksQueryHandler : IRequestHandler<GetBooksQuery, List<Book>>
    {
        private readonly LibraryDbContext _db;

        public GetBooksQueryHandler(LibraryDbContext db)
        {
            _db = db;
        }

        public async Task<List<Book>> Handle(GetBooksQuery request, CancellationToken cancellationToken)
        {
            return await _db.Books
                .Include(b => b.Author)
                .ToListAsync(cancellationToken);
        }
    }
}
