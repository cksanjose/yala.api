using MediatR;
using yala.core.Commands;
using yala.core.Data;
using yala.core.Models;

namespace yala.core.CommandHandlers
{
    public class CreateAuthorCommandHandler : IRequestHandler<CreateAuthorCommand, Author>
    {
        private readonly LibraryDbContext _db;

        public CreateAuthorCommandHandler(LibraryDbContext db)
        {
            _db = db;
        }

        public async Task<Author> Handle(CreateAuthorCommand request, CancellationToken cancellationToken)
        {
            var author = new Author
            {
                Name = request.Name
            };

            _db.Authors.Add(author);
            await _db.SaveChangesAsync(cancellationToken);

            return author;
        }
    }
}
