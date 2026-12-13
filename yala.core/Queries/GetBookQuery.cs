using MediatR;
using yala.core.Models;

namespace yala.core.Queries
{
    public class GetBookQuery : IRequest<Book?>
    {
        public Guid Id { get; set; }
    }
}
