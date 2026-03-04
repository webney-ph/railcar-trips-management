using Microsoft.EntityFrameworkCore;
using RailCar.Core.Interfaces;
using RailCar.Core.Models.Entities;

namespace RailCar.DataStore.Repositories;

public class TripRepository : ITripRepository
{
    private readonly RailCarDbContext _context;

    public TripRepository(RailCarDbContext context)
    {
        _context = context;
    }

    public async Task<List<Trip>> GetAllTripsAsync()
    {
        return await _context.Trips
            .Include(t => t.Equipment)
            .Include(t => t.OriginCity)
            .Include(t => t.DestinationCity)
            .Include(t => t.Events)
                .ThenInclude(e => e.City)
            .OrderByDescending(t => t.StartUtc)
            .ToListAsync();
    }

    public async Task<Trip?> GetTripByIdAsync(int id)
    {
        return await _context.Trips
            .Include(t => t.Equipment)
            .Include(t => t.OriginCity)
            .Include(t => t.DestinationCity)
            .Include(t => t.Events)
                .ThenInclude(e => e.City)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<List<Trip>> GetTripsByEquipmentIdAsync(string equipmentId)
    {
        return await _context.Trips
            .Include(t => t.Equipment)
            .Include(t => t.OriginCity)
            .Include(t => t.DestinationCity)
            .Include(t => t.Events)
                .ThenInclude(e => e.City)
            .Where(t => t.Equipment.EquipmentId == equipmentId)
            .OrderByDescending(t => t.StartUtc)
            .ToListAsync();
    }

    public async Task AddTripAsync(Trip trip)
    {
        await _context.Trips.AddAsync(trip);
    }

    public async Task AddTripsAsync(IEnumerable<Trip> trips)
    {
        await _context.Trips.AddRangeAsync(trips);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
