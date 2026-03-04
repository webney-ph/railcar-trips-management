namespace RailCar.Core.Models.Entities;

public class Equipment
{
    public int Id { get; set; }
    public string EquipmentId { get; set; } = string.Empty;
    public List<Trip> Trips { get; set; } = new();
}
