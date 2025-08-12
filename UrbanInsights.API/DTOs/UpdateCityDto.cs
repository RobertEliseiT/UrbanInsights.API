using System.ComponentModel.DataAnnotations;

namespace UrbanInsights.API.DTOs
{
    public class UpdateCityDto
    {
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