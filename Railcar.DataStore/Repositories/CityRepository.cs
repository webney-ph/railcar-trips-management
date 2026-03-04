using Microsoft.EntityFrameworkCore;
using RailCar.Core.Interfaces;
using RailCar.Core.Models.Entities;

namespace RailCar.DataStore.Repositories;

public class CityRepository : ICityRepository
{
    private readonly RailCarDbContext _context;

    public CityRepository(RailCarDbContext context)
    {
        _context = context;
    }

    public async Task<List<City>> GetAllCitiesAsync()
    {
        return await _context.Cities.ToListAsync();
    }

    public async Task<City?> GetCityByIdAsync(int id)
    {
        return await _context.Cities.FindAsync(id);
    }

    public async Task<City?> GetCityByNameAsync(string name)
    {
        return await _context.Cities.FirstOrDefaultAsync(c => c.Name == name);
    }

    public async Task<City?> GetOrCreateCityAsync(int id, string defaultName = "Unknown")
    {
        var city = await GetCityByIdAsync(id);
        
        if (city == null)
        {
            city = new City 
            { 
                Id = id,
                Name = $"{defaultName} ({id})",
                Province = "Unknown",
                TimeZone = "America/Toronto" // Default timezone
            };
            
            // Use raw SQL to insert with explicit ID and reload from database
            await _context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Cities (Id, Name, Province, TimeZone) VALUES ({0}, {1}, {2}, {3})",
                city.Id, city.Name, city.Province, city.TimeZone);
            
            // Reload the city from the database to attach it to the context
            city = await GetCityByIdAsync(id);
        }

        return city;
    }

    public async Task AddCityAsync(City city)
    {
        await _context.Cities.AddAsync(city);
    }

    public async Task AddCitiesAsync(IEnumerable<City> cities)
    {
        await _context.Cities.AddRangeAsync(cities);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
