using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using UrbanInsights.API.DTOs;
using UrbanInsights.API.Interfaces;

namespace UrbanInsights.API.Services
{
    public class ExternalApiService : IExternalApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ExternalApiService> _logger;
        private readonly IWeatherService _weatherService;

        public ExternalApiService(
            HttpClient httpClient,
            IMemoryCache cache,
            IWeatherService weatherService,
            ILogger<ExternalApiService> logger)
        {
            _httpClient = httpClient;
            _cache = cache;
            _weatherService = weatherService;
            _logger = logger;
        }

        public async Task<(string Code2, string Code3, string Currency)?> GetCountryDataAsync(string countryName)
        {
            var cacheKey = $"country_{countryName.ToLower()}";

            if (_cache.TryGetValue<(string, string, string)>(cacheKey, out var cached))
            {
                _logger.LogInformation("Country data for {Country} retrieved from cache", countryName);
                return cached;
            }

            try
            {
                var url = $"https://restcountries.com/v3.1/name/{Uri.EscapeDataString(countryName)}?fields=cca2,cca3,currencies";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Country API returned {StatusCode} for {Country}", response.StatusCode, countryName);
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0)
                {
                    _logger.LogWarning("No country data found for {Country}", countryName);
                    return null;
                }

                var country = root[0];
                var code2 = country.GetProperty("cca2").GetString() ?? "";
                var code3 = country.GetProperty("cca3").GetString() ?? "";

                var currency = "";
                if (country.TryGetProperty("currencies", out var currencies))
                {
                    var firstCurrency = currencies.EnumerateObject().FirstOrDefault();
                    currency = firstCurrency.Name;
                }

                var result = (code2, code3, currency);
                _cache.Set(cacheKey, result, TimeSpan.FromHours(1));

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching country data for {Country}", countryName);
                return null;
            }
        }

        public async Task<WeatherDto?> GetWeatherDataAsync(string cityName, string countryCode)
        {
            return await _weatherService.GetWeatherDataAsync(cityName, countryCode);
        }
    }
}