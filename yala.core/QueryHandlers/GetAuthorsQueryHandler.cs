using MediatR;
using Microsoft.EntityFrameworkCore;
using yala.core.Data;
using yala.core.Models;
using yala.core.Queries;

namespace yala.core.QueryHandlers
{
    public class GetAuthorsQueryHandler : IRequestHandler<GetAuthorsQuery, List<Author>>
    {
        private readonly LibraryDbContext _db;

        public GetAuthorsQueryHandler(LibraryDbContext db)
        {
            _db = db;
        }

        public async Task<List<Author>> Handle(GetAuthorsQuery request, CancellationToken cancellationToken)
        {
            return await _db.Authors.ToListAsync(cancellationToken);
        }
    }
}
