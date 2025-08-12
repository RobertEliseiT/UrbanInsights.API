using FluentValidation;
using UrbanInsights.API.DTOs;
using UrbanInsights.API.Interfaces;
using UrbanInsights.API.Models;
using UrbanInsights.API.Validators.Exceptions;

namespace UrbanInsights.API.Services
{
    public class CityService(
        ICityRepository cityRepository,
        IValidator<CreateCityDto> createValidator,
        IValidator<UpdateCityDto> updateValidator,
        IExternalApiService externalApiService,
        ILogger<CityService> logger) : ICityService
    {
        private readonly ICityRepository _cityRepository = cityRepository;
        private readonly IValidator<CreateCityDto> _createValidator = createValidator;
        private readonly IValidator<UpdateCityDto> _updateValidator = updateValidator;
        private readonly IExternalApiService _externalApiService = externalApiService;
        private readonly ILogger<CityService> _logger = logger;

        public async Task<CityDto> CreateCityAsync(CreateCityDto createCityDto)
        {
            var validationResult = await _createValidator.ValidateAsync(createCityDto);
            if (!validationResult.IsValid)
            {
                _logger.LogWarning("Validation failed for CreateCity: {@Errors}", validationResult.Errors);
                throw new AppValidationException(validationResult.Errors);
            }

            var existingCity = await _cityRepository.GetByNameAsync(createCityDto.Name);
            if (existingCity != null && existingCity.Country.Equals(createCityDto.Country, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("City {CityName} already exists in {Country}", createCityDto.Name, createCityDto.Country);
                throw new AppValidationException($"City '{createCityDto.Name}' already exists in {createCityDto.Country}");
            }

            var city = new City
            {
                Name = createCityDto.Name,
                State = createCityDto.State ?? string.Empty,
                Country = createCityDto.Country,
                TouristRating = createCityDto.TouristRating,
                YearEstablished = createCityDto.YearEstablished,
                EstimatedPopulation = createCityDto.EstimatedPopulation
            };

            var createdCity = await _cityRepository.AddAsync(city);
            _logger.LogInformation("City created successfully with ID: {CityId}, Name: {CityName}", createdCity.Id, createdCity.Name);

            return MapToCityDto(createdCity);
        }

        public async Task<CityDto?> GetCityByIdAsync(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);

            if (city == null)
            {
                _logger.LogWarning("City with ID {CityId} not found", id);
                return null;
            }

            _logger.LogInformation("Retrieved city with ID {CityId}", id);
            return MapToCityDto(city);
        }

        public async Task<bool> UpdateCityAsync(int id, UpdateCityDto updateDto)
        {
            var validationResult = await _updateValidator.ValidateAsync(updateDto);
            if (!validationResult.IsValid)
            {
                _logger.LogWarning("Validation failed for UpdateCity ID {CityId}: {@Errors}", id, validationResult.Errors);
                throw new AppValidationException(validationResult.Errors);
            }

            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null)
            {
                _logger.LogWarning("City with ID {CityId} not found for update", id);
                return false;
            }


            _logger.LogInformation("Updating city {CityId}: Rating {OldRating}->{NewRating}, Year {OldYear}->{NewYear}, Population {OldPop}->{NewPop}",
                id,
                city.TouristRating, updateDto.TouristRating,
                city.YearEstablished, updateDto.YearEstablished,
                city.EstimatedPopulation, updateDto.EstimatedPopulation);

            city.TouristRating = updateDto.TouristRating;
            city.YearEstablished = updateDto.YearEstablished;
            city.EstimatedPopulation = updateDto.EstimatedPopulation;

            await _cityRepository.UpdateAsync(city);
            _logger.LogInformation("City with ID {CityId} updated successfully", id);

            return true;
        }

        public async Task<bool> DeleteCityAsync(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null)
            {
                _logger.LogWarning("City with ID {CityId} not found for deletion", id);
                return false;
            }

            _logger.LogInformation("Deleting city: ID {CityId}, Name {CityName}", id, city.Name);

            await _cityRepository.DeleteAsync(id);
            _logger.LogInformation("City with ID {CityId} deleted successfully", id);

            return true;
        }

        public async Task<List<CitySearchResultDto>> SearchCitiesAsync(string cityName)
        {
            if (string.IsNullOrWhiteSpace(cityName))
            {
                _logger.LogWarning("Search attempted with empty city name");
                return new List<CitySearchResultDto>();
            }

            _logger.LogInformation("Searching for cities with name containing: {SearchTerm}", cityName);

            var cities = await _cityRepository.GetByNameContainsAsync(cityName);

            if (!cities.Any())
            {
                _logger.LogInformation("No cities found matching: {SearchTerm}", cityName);
                return new List<CitySearchResultDto>();
            }

            _logger.LogInformation("Found {Count} cities matching: {SearchTerm}", cities.Count, cityName);

            var results = new List<CitySearchResultDto>();

            var countryDataCache = new Dictionary<string, (string Code2, string Code3, string Currency)?>(StringComparer.OrdinalIgnoreCase);

            foreach (var city in cities)
            {
                var result = new CitySearchResultDto
                {
                    Id = city.Id,
                    Name = city.Name,
                    State = city.State,
                    Country = city.Country,
                    TouristRating = city.TouristRating,
                    YearEstablished = city.YearEstablished,
                    EstimatedPopulation = city.EstimatedPopulation
                };

                if (!countryDataCache.TryGetValue(city.Country, out var countryData))
                {
                    countryData = await _externalApiService.GetCountryDataAsync(city.Country);
                    countryDataCache[city.Country] = countryData;
                }

                if (countryData.HasValue)
                {
                    result.CountryCode2 = countryData.Value.Code2;
                    result.CountryCode3 = countryData.Value.Code3;
                    result.CurrencyCode = countryData.Value.Currency;
                }

                result.Weather = await _externalApiService.GetWeatherDataAsync(
                    city.Name,
                    countryData?.Code2 ?? string.Empty);

                results.Add(result);
            }

            return results;
        }

        private static CityDto MapToCityDto(City city)
        {
            return new CityDto
            {
                Id = city.Id,
                Name = city.Name,
                State = string.IsNullOrEmpty(city.State) ? null : city.State,
                Country = city.Country,
                TouristRating = city.TouristRating,
                YearEstablished = city.YearEstablished,
                EstimatedPopulation = city.EstimatedPopulation
            };
        }
    }
}