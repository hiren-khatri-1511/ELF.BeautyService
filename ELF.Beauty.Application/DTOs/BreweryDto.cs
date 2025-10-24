namespace ELF.Beauty.Application.DTOs
{
    public class BreweryDto
    {
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        
    }

    public class EnrichedBrewery
    {
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Phone { get; set; } = "N/A";
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
