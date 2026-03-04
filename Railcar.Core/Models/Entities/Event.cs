namespace RailCar.Core.Models.Entities;

public class Event
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public Trip Trip { get; set; } = null!;
    
    public string EquipmentId { get; set; } = string.Empty;
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    
    public string EventCode { get; set; } = string.Empty;
    public string EventDescription { get; set; } = string.Empty;
    public DateTime EventLocalTime { get; set; }
    public DateTime EventUtc { get; set; }
    public int SequenceOrder { get; set; }
}
