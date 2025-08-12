using UrbanInsights.API.DTOs;
using UrbanInsights.API.Interfaces;

namespace UrbanInsights.API.Services
{
    //mock data because the real API is paid and requires an API key
    public class MockWeatherService : IWeatherService
    {
        private readonly ILogger<MockWeatherService> _logger;
        private readonly Random _random = new();

        public MockWeatherService(ILogger<MockWeatherService> logger)
        {
            _logger = logger;
        }

        public async Task<WeatherDto?> GetWeatherDataAsync(string cityName, string countryCode)
        {
            _logger.LogInformation("Using MOCK weather data for {City}", cityName);

            await Task.Delay(100);

            var seed = cityName.GetHashCode();
            var random = new Random(seed);

            var weatherDescriptions = new[]
            {
                "clear sky",
                "few clouds",
                "scattered clouds",
                "broken clouds",
                "shower rain",
                "light rain",
                "thunderstorm",
                "snow",
                "mist"
            };

            return new WeatherDto
            {
                Description = weatherDescriptions[Math.Abs(seed) % weatherDescriptions.Length],
                Temperature = Math.Round(random.Next(-10, 35) + random.NextDouble(), 1),
                FeelsLike = Math.Round(random.Next(-10, 35) + random.NextDouble(), 1),
                Humidity = random.Next(30, 95)
            };
        }
    }
}