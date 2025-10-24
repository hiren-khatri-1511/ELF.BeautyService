using ELF.Beauty.Data.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace ELF.Beauty.Infrastructure.Repositories
{
    public class BreweryClient : IBreweryClient
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly ILogger<BreweryClient> _logger;

        public BreweryClient(HttpClient httpClient, IMemoryCache cache, ILogger<BreweryClient> logger)
        {
            _httpClient = httpClient;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IEnumerable<Brewery>> GetOpenBreweriesAsync(int perPage)
        {
            string cacheKey = $"open_breweries_{perPage}";
            if (_cache.TryGetValue(cacheKey, out List<Brewery>? cached))
            {
                _logger.LogDebug("Returned brewery data from cache with key '{cacheKey}'.", cacheKey);
                return cached!;
            }

            try
            {
                _logger.LogDebug("Cache miss for key '{cacheKey}'. Calling external API: 'breweries'.", cacheKey);
                var endpoint = $"breweries?per_page={perPage}";
                _logger.LogDebug("Calling external API: {endpoint}", endpoint);

                var result = await _httpClient.GetFromJsonAsync<IEnumerable<Brewery>>(endpoint);

                if (result is not null)
                {
                    _cache.Set(cacheKey, result, TimeSpan.FromMinutes(10));
                    _logger.LogDebug("Cached {count} breweries for 10 minutes under key '{cacheKey}'.", result.Count(), cacheKey);
                }

                return result ?? new List<Brewery>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching brewery data from the API.");
                return new List<Brewery>();
            }
        }
    }
}
