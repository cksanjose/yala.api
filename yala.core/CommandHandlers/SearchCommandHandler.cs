using MediatR;
using yala.core.Commands;
using yala.core.Models;
using yala.core.Services;

namespace yala.core.CommandHandlers
{
    public class SearchCommandHandler : IRequestHandler<SearchCommand, SearchResult>
    {
        private readonly IOpenLibraryService _openLibraryService;

        public SearchCommandHandler(IOpenLibraryService openLibraryService)
        {
            _openLibraryService = openLibraryService;
        }

        public async Task<SearchResult> Handle(SearchCommand request, CancellationToken cancellationToken)
        {
            return await _openLibraryService.SearchAsync(request.SearchText, cancellationToken);
        }
    }
}