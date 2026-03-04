using RailCar.Core.Models.Entities;

namespace RailCar.Core.Interfaces;

public interface ITripRepository
{
    Task<List<Trip>> GetAllTripsAsync();
    Task<Trip?> GetTripByIdAsync(int id);
    Task<List<Trip>> GetTripsByEquipmentIdAsync(string equipmentId);
    Task AddTripAsync(Trip trip);
    Task AddTripsAsync(IEnumerable<Trip> trips);
    Task SaveChangesAsync();
}
