using MediatR;
using yala.core.Models;

namespace yala.core.Queries
{
    public class GetBooksQuery : IRequest<List<Book>>
    {
    }
}
