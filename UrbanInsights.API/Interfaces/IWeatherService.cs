using UrbanInsights.API.DTOs;

namespace UrbanInsights.API.Interfaces
{
    public interface IWeatherService
    {
        Task<WeatherDto?> GetWeatherDataAsync(string cityName, string countryCode);
    }
}