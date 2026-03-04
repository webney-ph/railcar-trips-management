using Microsoft.EntityFrameworkCore;
using RailCar.Core.Interfaces;
using RailCar.Core.Models.Entities;

namespace RailCar.DataStore.Repositories;

public class EquipmentRepository : IEquipmentRepository
{
    private readonly RailCarDbContext _context;

    public EquipmentRepository(RailCarDbContext context)
    {
        _context = context;
    }

    public async Task<Equipment?> GetEquipmentByEquipmentIdAsync(string equipmentId)
    {
        return await _context.Equipments
            .FirstOrDefaultAsync(e => e.EquipmentId == equipmentId);
    }

    public async Task<Equipment?> GetOrCreateEquipmentAsync(string equipmentId)
    {
        var equipment = await GetEquipmentByEquipmentIdAsync(equipmentId);
        
        if (equipment == null)
        {
            equipment = new Equipment { EquipmentId = equipmentId };
            await _context.Equipments.AddAsync(equipment);
            // Don't save here - let the caller batch save to avoid N+1
        }

        return equipment;
    }

    public async Task AddEquipmentAsync(Equipment equipment)
    {
        await _context.Equipments.AddAsync(equipment);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
