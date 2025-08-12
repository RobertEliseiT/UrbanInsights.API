namespace UrbanInsights.API.DTOs
{
    public class CitySearchResultDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public int TouristRating { get; set; }
        public int? YearEstablished { get; set; }
        public long EstimatedPopulation { get; set; }

        public string CountryCode2 { get; set; } = string.Empty;
        public string CountryCode3 { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = string.Empty;
        public WeatherDto? Weather { get; set; }
    }

    public class WeatherDto
    {
        public string Description { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
    }
}