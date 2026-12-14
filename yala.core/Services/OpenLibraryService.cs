using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using yala.core.Models;

namespace yala.core.Services
{
    public class OpenLibraryService : IOpenLibraryService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<OpenLibraryService> _logger;

        public OpenLibraryService(HttpClient httpClient, ILogger<OpenLibraryService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<SearchResult> SearchAsync(string query, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Searching OpenLibrary for {Query}", query);

            var encodedQuery = Uri.EscapeDataString(query);
            var result = await _httpClient.GetFromJsonAsync<SearchResult>(
                $"search.json?q={encodedQuery}", cancellationToken);

            _logger.LogInformation("OpenLibrary search for {Query} returned {ResultCount} results",
                query, result?.NumFound ?? 0);

            return result ?? new SearchResult();
        }
    }
}
