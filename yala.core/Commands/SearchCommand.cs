using MediatR;
using yala.core.Models;

namespace yala.core.Commands
{
    public class SearchCommand : IRequest<SearchResult>
    {
        public string SearchText { get; set; } = string.Empty;
    }
}