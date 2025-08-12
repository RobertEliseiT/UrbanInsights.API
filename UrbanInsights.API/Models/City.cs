using System.ComponentModel.DataAnnotations;

namespace UrbanInsights.API.Models
{
    public class City
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string State { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Country { get; set; } = string.Empty;

        [Range(1, 5)]
        public int TouristRating { get; set; }

        public int? YearEstablished { get; set; }

        [Range(0, int.MaxValue)]
        public long EstimatedPopulation { get; set; }
    }
}