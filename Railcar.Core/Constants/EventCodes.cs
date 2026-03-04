namespace RailCar.Core.Constants;

public static class EventCodes
{
    public const string Released = "W";
    public const string Placed = "Z";
    public const string Arrival = "A";
    public const string Departure = "D";
    public const string Interchange = "I";
    public const string Empty = "E";
    public const string Loaded = "L";
    public const string HeldForOrders = "H";
    public const string BadOrder = "B";
    public const string Repair = "R";

    public static string GetDescription(string eventCode)
    {
        return eventCode?.ToUpper() switch
        {
            Released => "Released (Waybilled)",
            Placed => "Placed (Delivered)",
            Arrival => "Arrival",
            Departure => "Departure",
            Interchange => "Interchange",
            Empty => "Empty",
            Loaded => "Loaded",
            HeldForOrders => "Held for Orders",
            BadOrder => "Bad Order",
            Repair => "Repair",
            _ => eventCode ?? "Unknown"
        };
    }
}
