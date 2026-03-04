namespace RailCar.Core.Models.Entities;

public class Trip
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;
    
    public int OriginCityId { get; set; }
    public City OriginCity { get; set; } = null!;
    
    public int? DestinationCityId { get; set; }
    public City? DestinationCity { get; set; }
    
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public double TotalTripHours { get; set; }
    
    public List<Event> Events { get; set; } = new();
}
