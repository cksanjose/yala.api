using MediatR;
using yala.core.Models;

namespace yala.core.Commands
{
    public class SearchCommand : IRequest<IEnumerable<BookDto>>, IRequest<SearchResult>
    {
        public string SearchText { get; set; } = string.Empty;
    }
}