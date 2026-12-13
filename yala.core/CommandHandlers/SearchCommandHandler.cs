using System.Diagnostics;
using Ardalis.GuardClauses;
using MediatR;
using yala.core.Commands;
using yala.core.Models;
using yala.core.Services;

namespace yala.core.CommandHandlers
{
    public class SearchCommandHandler : IRequestHandler<SearchCommand, IEnumerable<BookDto>>
    {
        private readonly IOpenLibraryService _openLibraryService;

        public SearchCommandHandler(IOpenLibraryService openLibraryService)
        {
            _openLibraryService = openLibraryService;
        }

        public async Task<IEnumerable<BookDto>> Handle(SearchCommand request, CancellationToken cancellationToken)
        {
            Guard.Against.Null(request, nameof(request));
            Guard.Against.NullOrEmpty(request.SearchText, nameof(request.SearchText));

            var result = await _openLibraryService.SearchAsync(request.SearchText, cancellationToken);

            var books = new List<BookDto>();
            foreach (var bookDoc in result.Docs)
            {
                var book = new BookDto
                {
                    Id = Guid.NewGuid(),
                    Title = bookDoc.Title?.Trim() ?? "",
                    Isbn = (bookDoc.Isbn != null ? bookDoc.Isbn.FirstOrDefault() : string.Empty) ?? "",
                    PublicationYear = bookDoc.FirstPublishYear.HasValue ? bookDoc.FirstPublishYear.Value : (int?)null,
                    AuthorName = bookDoc.AuthorName != null ? string.Join(", ", bookDoc.AuthorName) : string.Empty
                };

                books.Add(book);
            }

            return books;
        }
    }
}