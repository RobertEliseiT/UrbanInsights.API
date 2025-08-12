using UrbanInsights.API.Models;

namespace UrbanInsights.API.Interfaces
{
    public interface ICityRepository
    {
        Task<City?> GetByIdAsync(int id);
        Task<City?> GetByNameAsync(string name);
        Task<List<City>> GetByNameContainsAsync(string name);
        Task<City> AddAsync(City city);
        Task UpdateAsync(City city);
        Task DeleteAsync(int id);
    }
}