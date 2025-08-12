using System.ComponentModel.DataAnnotations;

namespace UrbanInsights.API.DTOs
{
    public class CreateCityDto
    {
        [Required(ErrorMessage = "City name is required")]
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? State { get; set; }

        [Required(ErrorMessage = "Country is required")]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [Required]
        [Range(1, 5, ErrorMessage = "Tourist rating must be between 1 and 5")]
        public int TouristRating { get; set; }

        [Required]
        public int? YearEstablished { get; set; }

        [Required]
        [Range(1, long.MaxValue, ErrorMessage = "Population must be greater than 0")]
        public long EstimatedPopulation { get; set; }
    }
}