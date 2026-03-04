using RailCar.Core.Models.DTOs;
using RailCar.Core.Models.Entities;

namespace RailCar.Core.Interfaces;

public interface ITripService
{
    Task<List<TripDto>> GetAllTripsAsync();
    Task<TripDto?> GetTripByIdAsync(int id);
    Task<UploadResultDto> ProcessEventsFileAsync(Stream fileStream, string fileName);
}
