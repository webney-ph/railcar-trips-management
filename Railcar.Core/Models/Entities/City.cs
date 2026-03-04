namespace RailCar.Core.Models.Entities;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string TimeZone { get; set; } = string.Empty;
}
