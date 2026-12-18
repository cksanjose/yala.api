using Ardalis.GuardClauses;
using MediatR;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using yala.core.Commands;
using yala.core.Data;
using yala.core.Models;
using yala.core.Services;

namespace yala.core.CommandHandlers
{
    public class SearchCommandHandler : IRequestHandler<SearchCommand, IEnumerable<BookDto>>
    {
        private readonly IOpenLibraryService _openLibraryService;
        private readonly LibraryDbContext _db;

        public SearchCommandHandler(IOpenLibraryService openLibraryService, LibraryDbContext db)
        {
            _openLibraryService = openLibraryService;
            _db = db;
        }

        public async Task<IEnumerable<BookDto>> Handle(SearchCommand request, CancellationToken cancellationToken)
        {
            Guard.Against.Null(request, nameof(request));
            Guard.Against.NullOrEmpty(request.SearchText, nameof(request.SearchText));

            var result = await _openLibraryService.SearchAsync(request.SearchText, cancellationToken);

            var savedBooks = await _db.Books
                .Include(b => b.Author)
                .ToDictionaryAsync(s => s.CoverId, cancellationToken);

            var books = new List<BookDto>();
            foreach (var bookDoc in result.Docs)
            {
                var book = new BookDto
                {
                    Id = Guid.NewGuid(),
                    CoverId = bookDoc.CoverId,
                    Title = bookDoc.Title?.Trim() ?? "",
                    Isbn = (bookDoc.Isbn != null ? bookDoc.Isbn.FirstOrDefault() : string.Empty) ?? "",
                    PublicationYear = bookDoc.FirstPublishYear.HasValue ? bookDoc.FirstPublishYear.Value : (int?)null,
                    AuthorName = bookDoc.AuthorName != null ? string.Join(", ", bookDoc.AuthorName) : string.Empty,
                    Price =  savedBooks.Values.Count > 0  && bookDoc.CoverId != null && savedBooks.TryGetValue(bookDoc.CoverId.Value, out var savedBook) ? savedBook.Price : 0,
                    Stock = savedBooks.Values.Count > 0 && bookDoc.CoverId != null && savedBooks.TryGetValue(bookDoc.CoverId.Value, out var savedBookStock) ? savedBookStock.Stock : 0,
                };

                books.Add(book);
            }

            return books;
        }
    }
}