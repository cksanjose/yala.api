using System.Net.Http.Json;
using yala.core.Models;

namespace yala.core.Services
{
    public class OpenLibraryService : IOpenLibraryService
    {
        private readonly HttpClient _httpClient;

        public OpenLibraryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<SearchResult> SearchAsync(string query, CancellationToken cancellationToken = default)
        {
            var encodedQuery = Uri.EscapeDataString(query);
            var result = await _httpClient.GetFromJsonAsync<SearchResult>(
                $"search.json?q={encodedQuery}", cancellationToken);

            return result ?? new SearchResult();
        }
    }
}
