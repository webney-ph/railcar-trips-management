using RailCar.Core.Models.Entities;

namespace RailCar.Core.Interfaces;

public interface IEquipmentRepository
{
    Task<Equipment?> GetEquipmentByEquipmentIdAsync(string equipmentId);
    Task<Equipment?> GetOrCreateEquipmentAsync(string equipmentId);
    Task AddEquipmentAsync(Equipment equipment);
    Task SaveChangesAsync();
}
