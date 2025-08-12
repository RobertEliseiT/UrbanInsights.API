namespace UrbanInsights.API.DTOs
{
    public class CityDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? State { get; set; }
        public string Country { get; set; } = string.Empty;
        public int TouristRating { get; set; }
        public int? YearEstablished { get; set; }
        public long EstimatedPopulation { get; set; }
    }
}
