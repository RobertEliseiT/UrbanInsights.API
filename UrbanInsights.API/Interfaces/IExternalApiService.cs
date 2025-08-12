using UrbanInsights.API.DTOs;

namespace UrbanInsights.API.Interfaces
{
    public interface IExternalApiService
    {
        Task<(string Code2, string Code3, string Currency)?> GetCountryDataAsync(string countryName);
        Task<WeatherDto?> GetWeatherDataAsync(string cityName, string countryCode);
    }
}