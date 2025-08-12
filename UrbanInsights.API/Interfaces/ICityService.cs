using UrbanInsights.API.DTOs;
using UrbanInsights.API.Models;

namespace UrbanInsights.API.Interfaces
{
    public interface ICityService
    {
        Task<CityDto> CreateCityAsync(CreateCityDto createCityDto);
        Task<CityDto?> GetCityByIdAsync(int id);
        Task<bool> DeleteCityAsync(int id);
        Task<bool> UpdateCityAsync(int id, UpdateCityDto updateDto);
        Task<List<CitySearchResultDto>> SearchCitiesAsync(string cityName);
    }
}