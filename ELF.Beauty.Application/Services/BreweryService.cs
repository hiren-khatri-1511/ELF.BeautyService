using ELF.Beauty.Application.DTOs;
using ELF.Beauty.Application.Requests;
using ELF.Beauty.Application.Responses;
using ELF.Beauty.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;

namespace ELF.Beauty.Application.Services
{
    public class BreweryService : IBreweryService
    {
        private readonly IBreweryClient _breweryClient;
        private readonly ILogger<BreweryService> _logger;

        public BreweryService(IBreweryClient breweryClient, ILogger<BreweryService> logger)
        {
            _breweryClient = breweryClient ?? throw new ArgumentNullException(nameof(breweryClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<GetBreweriesResponse> GetBreweriesAsync(GetBreweriesRequest request)
        {
            if (request == null)
            {
                _logger.LogError("Request to GetBreweriesAsync was null.");
                throw new ArgumentNullException(nameof(request), "GetBreweriesRequest cannot be null.");
            }

            _logger.LogInformation("Getting breweries with request: {@Request}", request);

            var breweries = await _breweryClient.GetOpenBreweriesAsync(request.PageSize);
            if (breweries == null || !breweries.Any())
            {
                _logger.LogWarning("No breweries returned from external API.");
                return new GetBreweriesResponse() { };
            }

            var enriched = breweries.Select(b => new EnrichedBrewery
            {
                Name = b.Name ?? string.Empty,
                City = b.City ?? string.Empty,
                Phone = string.IsNullOrWhiteSpace(b.Phone) ? "N/A" : b.Phone,
                Latitude = b.Latitude,
                Longitude = b.Longitude
            }).ToList();

            var filtered = ApplyFilter(enriched, request.Search);
            var sorted = ApplySorting(filtered, request);
            var paged = ApplyPagination(sorted, request);

            return new GetBreweriesResponse
            {
                TotalResults = filtered.Count(),
                Breweries = paged.Select(Map)
            };
        }

        private static BreweryDto Map(EnrichedBrewery brewery) => new()
        {
            City = brewery.City ?? string.Empty,
            Name = brewery.Name ?? string.Empty,
            Phone = string.IsNullOrWhiteSpace(brewery.Phone) ? "N/A" : brewery.Phone,
        };

        private static IEnumerable<EnrichedBrewery> ApplyFilter(IEnumerable<EnrichedBrewery> breweries, string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return breweries;

            var trimmed = search.Trim();
            return breweries.Where(b =>
                b.Name.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                b.City.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(b.Phone) && b.Phone.Contains(trimmed))
            );
        }

        private static IEnumerable<EnrichedBrewery> ApplySorting(IEnumerable<EnrichedBrewery> breweries, GetBreweriesRequest request)
        {
            bool descending = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

            return request.SortBy?.ToLowerInvariant() switch
            {
                "name" => descending
                    ? breweries.OrderByDescending(b => b.Name, StringComparer.OrdinalIgnoreCase)
                    : breweries.OrderBy(b => b.Name, StringComparer.OrdinalIgnoreCase),

                "city" => descending
                    ? breweries.OrderByDescending(b => b.City, StringComparer.OrdinalIgnoreCase)
                    : breweries.OrderBy(b => b.City, StringComparer.OrdinalIgnoreCase),

                "distance" when request.Latitude.HasValue && request.Longitude.HasValue => descending
                    ? breweries.OrderByDescending(b => GetDistance(
                        request.Latitude.Value,
                        request.Longitude.Value,
                        b.Latitude,
                        b.Longitude))
                    : breweries.OrderBy(b => GetDistance(
                        request.Latitude.Value,
                        request.Longitude.Value,
                        b.Latitude,
                        b.Longitude)),

                _ => breweries
            };
        }

        private static IEnumerable<EnrichedBrewery> ApplyPagination(IEnumerable<EnrichedBrewery> breweries, GetBreweriesRequest request)
        {
            int pageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
            int pageSize = request.PageSize <= 0 ? 50 : request.PageSize;

            return breweries
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize);
        }

        private static double GetDistance(double lat1, double lon1, double? lat2, double? lon2)
        {
            if (!lat2.HasValue || !lon2.HasValue)
                return double.MaxValue;

            const double R = 6371; // Radius of the earth in km
            var dLat = DegreesToRadians(lat2.Value - lat1);
            var dLon = DegreesToRadians(lon2.Value - lon1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2.Value)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private static double DegreesToRadians(double deg) => deg * (Math.PI / 180);
    }
}
