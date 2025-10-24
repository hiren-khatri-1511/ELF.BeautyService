using ELF.Beauty.Application.DTOs;

namespace ELF.Beauty.Application.Responses
{
    public class GetBreweriesResponse
    {
        public IEnumerable<BreweryDto> Breweries { get; set; }
        public bool HasError { get; set; }
        public int ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
        public int TotalResults { get; set; }
    }
}
