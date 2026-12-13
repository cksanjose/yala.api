using yala.core.Models;

namespace yala.core.Services
{
    public interface IOpenLibraryService
    {
        Task<SearchResult> SearchAsync(string query, CancellationToken cancellationToken = default);
    }
}
