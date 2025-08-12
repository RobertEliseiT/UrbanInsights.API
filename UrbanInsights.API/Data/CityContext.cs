using Microsoft.EntityFrameworkCore;
using UrbanInsights.API.Models;

namespace UrbanInsights.API.Data
{
    public class CityContext : DbContext
    {
        public CityContext(DbContextOptions<CityContext> options) : base(options)
        {
        }

        public DbSet<City> Cities { get; set; }
    }
}