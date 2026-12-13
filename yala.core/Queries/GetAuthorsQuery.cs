using MediatR;
using yala.core.Models;

namespace yala.core.Queries
{
    public class GetAuthorsQuery : IRequest<List<Author>>
    {
    }
}
