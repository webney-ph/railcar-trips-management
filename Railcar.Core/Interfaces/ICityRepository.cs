using RailCar.Core.Models.Entities;

namespace RailCar.Core.Interfaces;

public interface ICityRepository
{
    Task<List<City>> GetAllCitiesAsync();
    Task<City?> GetCityByIdAsync(int id);
    Task<City?> GetCityByNameAsync(string name);
    Task<City?> GetOrCreateCityAsync(int id, string defaultName = "Unknown");
    Task AddCityAsync(City city);
    Task AddCitiesAsync(IEnumerable<City> cities);
    Task SaveChangesAsync();
}
