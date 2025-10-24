namespace ELF.Beauty.Application.Requests
{
    public class GetBreweriesRequest
    {
        /// <summary>
        /// searching by name, city or phone
        /// </summary>
        public string? Search { get; set; } 
        
        /// <summary>
        /// sorting by distance, name or city
        /// </summary>
        public string? SortBy { get; set; }

        // "asc" or "desc"
        public string? SortDirection { get; set; }

        /// <summary>
        /// page index, defualt 1
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// page size, defualt 50
        /// </summary>
        public int PageSize { get; set; } = 50;

        /// <summary>
        /// Latitude
        /// </summary>
        public double? Latitude { get; set; }

        /// <summary>
        /// Longitude
        /// </summary>
        public double? Longitude { get; set; }  
    }
}
