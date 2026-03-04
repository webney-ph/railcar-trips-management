namespace RailCar.Core.Models.DTOs;

public class TripDto
{
    public int Id { get; set; }
    public string EquipmentId { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public double TotalTripHours { get; set; }
    public List<EventDto> Events { get; set; } = new();
}

public class EventDto
{
    public int Id { get; set; }
    public string EquipmentId { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string EventCode { get; set; } = string.Empty;
    public string EventDescription { get; set; } = string.Empty;
    public DateTime EventLocalTime { get; set; }
    public DateTime EventUtc { get; set; }
    public int SequenceOrder { get; set; }
}

public class UploadResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int TripsProcessed { get; set; }
}
