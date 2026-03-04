using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using RailCar.Core.Constants;
using RailCar.Core.Interfaces;
using RailCar.Core.Models.DTOs;
using RailCar.Core.Models.Entities;

namespace RailCar.Service;

public class TripService : ITripService
{
    private readonly ITripRepository _tripRepository;
    private readonly ICityRepository _cityRepository;
    private readonly IEquipmentRepository _equipmentRepository;
    private readonly ILogger<TripService> _logger;

    public TripService(
        ITripRepository tripRepository,
        ICityRepository cityRepository,
        IEquipmentRepository equipmentRepository,
        ILogger<TripService> logger)
    {
        _tripRepository = tripRepository;
        _cityRepository = cityRepository;
        _equipmentRepository = equipmentRepository;
        _logger = logger;
    }

    public async Task<List<TripDto>> GetAllTripsAsync()
    {
        var trips = await _tripRepository.GetAllTripsAsync();
        return trips.Select(MapTripToDto).ToList();
    }

    public async Task<TripDto?> GetTripByIdAsync(int id)
    {
        var trip = await _tripRepository.GetTripByIdAsync(id);
        return trip != null ? MapTripToDto(trip) : null;
    }

    public async Task<UploadResultDto> ProcessEventsFileAsync(Stream fileStream, string fileName)
    {
        try
        {
            // Set EPPlus license context
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var events = new List<RawEvent>();
            var skippedRows = new List<string>();

            using (var package = new ExcelPackage(fileStream))
            {
                var worksheet = package.Workbook.Worksheets[0];
                var rowCount = worksheet.Dimension?.Rows ?? 0;

                // Read events from Excel (assuming headers in row 1)
                // Column structure: Equipment Id, Event Code, Event Time, City Id
                for (int row = 2; row <= rowCount; row++)
                {
                    var equipmentId = worksheet.Cells[row, 1].Text;
                    var eventCode = worksheet.Cells[row, 2].Text;
                    var eventTimeCell = worksheet.Cells[row, 3];
                    var cityName = worksheet.Cells[row, 4].Text;

                    if (string.IsNullOrWhiteSpace(equipmentId) || string.IsNullOrWhiteSpace(cityName))
                    {
                        skippedRows.Add($"Row {row}: Missing equipment ID or city ID");
                        continue;
                    }

                    // Parse the datetime - Excel stores dates as numeric values or DateTime objects
                    DateTime eventLocalTime;
                    if (eventTimeCell.Value is DateTime dt)
                    {
                        eventLocalTime = dt;
                    }
                    else if (eventTimeCell.Value is double numericDate)
                    {
                        // Excel stores dates as days since 1900-01-01
                        eventLocalTime = DateTime.FromOADate(numericDate);
                    }
                    else if (!DateTime.TryParse(eventTimeCell.Text, out eventLocalTime))
                    {
                        skippedRows.Add($"Row {row}: Invalid date/time format '{eventTimeCell.Text}' (Value type: {eventTimeCell.Value?.GetType().Name ?? "null"})");
                        continue;
                    }

                    events.Add(new RawEvent
                    {
                        EquipmentId = equipmentId.Trim(),
                        CityId = cityName.Trim(),
                        EventCode = eventCode.Trim(),
                        EventLocalTime = eventLocalTime
                    });
                }
            }

            if (events.Count == 0)
            {
                var message = "No valid events found in file.";
                if (skippedRows.Any())
                {
                    message += $"\nSkipped {skippedRows.Count} rows:\n" + string.Join("\n", skippedRows.Take(5));
                    if (skippedRows.Count > 5)
                        message += $"\n... and {skippedRows.Count - 5} more";
                }
                return new UploadResultDto
                {
                    Success = false,
                    Message = message,
                    TripsProcessed = 0
                };
            }

            // Pre-create all cities that are referenced in the events
            var cityIds = events.Select(e => e.CityId).Distinct().ToList();
            foreach (var cityIdStr in cityIds)
            {
                if (int.TryParse(cityIdStr, out var cityId))
                {
                    await _cityRepository.GetOrCreateCityAsync(cityId, "City");
                }
            }

            // Process events into trips
            var (trips, unknownCities) = await ProcessEventsIntoTrips(events);

            // Save to database
            await _tripRepository.AddTripsAsync(trips);
            await _tripRepository.SaveChangesAsync();

            var resultMessage = $"Successfully processed {trips.Count} trips from {events.Count} events";
            if (unknownCities.Any())
            {
                resultMessage += $"\nWarning: {unknownCities.Count} events skipped due to unknown cities: {string.Join(", ", unknownCities.Distinct().Take(5))}";
                if (unknownCities.Distinct().Count() > 5)
                    resultMessage += $" and {unknownCities.Distinct().Count() - 5} more";
            }

            return new UploadResultDto
            {
                Success = true,
                Message = resultMessage,
                TripsProcessed = trips.Count
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing events file: {FileName}", fileName);
            return new UploadResultDto
            {
                Success = false,
                Message = $"Error processing file: {ex.Message}",
                TripsProcessed = 0
            };
        }
    }

    private async Task<(List<Trip> trips, List<string> unknownCities)> ProcessEventsIntoTrips(List<RawEvent> events)
    {
        var trips = new List<Trip>();
        var unknownCities = new List<string>();
        var cities = await _cityRepository.GetAllCitiesAsync();
        var cityDict = cities.ToDictionary(c => c.Id, c => c);

        // Group events by equipment
        var eventsByEquipment = events.GroupBy(e => e.EquipmentId);

        // Pre-create all equipment and save in batch to avoid N+1
        var equipmentDict = new Dictionary<string, Equipment>();
        foreach (var equipmentGroup in eventsByEquipment)
        {
            var equipment = await _equipmentRepository.GetOrCreateEquipmentAsync(equipmentGroup.Key);
            if (equipment != null)
            {
                equipmentDict[equipmentGroup.Key] = equipment;
            }
        }
        await _equipmentRepository.SaveChangesAsync();

        foreach (var equipmentGroup in eventsByEquipment)
        {
            var equipmentId = equipmentGroup.Key;
            if (!equipmentDict.TryGetValue(equipmentId, out var equipment)) continue;

            // Sort events by local time (as specified in requirements)
            var sortedEvents = equipmentGroup.OrderBy(e => e.EventLocalTime).ToList();

            Trip? currentTrip = null;
            var eventSequence = 0;

            foreach (var rawEvent in sortedEvents)
            {
                // Parse city ID from string to int
                if (!int.TryParse(rawEvent.CityId, out var cityId))
                {
                    unknownCities.Add(rawEvent.CityId);
                    continue;
                }
                
                // Get or create city if it doesn't exist
                var city = await _cityRepository.GetOrCreateCityAsync(cityId, "City");
                if (city == null) 
                {
                    unknownCities.Add(rawEvent.CityId);
                    continue;
                }

                // Convert local time to UTC based on city timezone
                var eventUtc = ConvertToUtc(rawEvent.EventLocalTime, city.TimeZone);

                if (rawEvent.EventCode == "W") // Released - starts a new trip
                {
                    if (currentTrip != null)
                    {
                        // Previous trip wasn't closed - close it now
                        trips.Add(currentTrip);
                    }

                    currentTrip = new Trip
                    {
                        EquipmentId = equipment.Id,
                        OriginCityId = city.Id,
                        StartUtc = eventUtc,
                        Events = new List<Event>()
                    };

                    eventSequence = 1;
                    currentTrip.Events.Add(new Event
                    {
                        EquipmentId = equipmentId,
                        CityId = city.Id,
                        EventCode = rawEvent.EventCode,
                        EventDescription = EventCodes.GetDescription(rawEvent.EventCode),
                        EventLocalTime = rawEvent.EventLocalTime,
                        EventUtc = eventUtc,
                        SequenceOrder = eventSequence
                    });
                }
                else if (rawEvent.EventCode == "Z" && currentTrip != null) // Placed - ends a trip
                {
                    currentTrip.DestinationCityId = city.Id;
                    currentTrip.EndUtc = eventUtc;
                    currentTrip.TotalTripHours = (currentTrip.EndUtc - currentTrip.StartUtc).TotalHours;

                    eventSequence++;
                    currentTrip.Events.Add(new Event
                    {
                        EquipmentId = equipmentId,
                        CityId = city.Id,
                        EventCode = rawEvent.EventCode,
                        EventDescription = EventCodes.GetDescription(rawEvent.EventCode),
                        EventLocalTime = rawEvent.EventLocalTime,
                        EventUtc = eventUtc,
                        SequenceOrder = eventSequence
                    });

                    trips.Add(currentTrip);
                    currentTrip = null;
                    eventSequence = 0;
                }
                else if (currentTrip != null) // Other events during the trip
                {
                    eventSequence++;
                    currentTrip.Events.Add(new Event
                    {
                        EquipmentId = equipmentId,
                        CityId = city.Id,
                        EventCode = rawEvent.EventCode,
                        EventDescription = EventCodes.GetDescription(rawEvent.EventCode),
                        EventLocalTime = rawEvent.EventLocalTime,
                        EventUtc = eventUtc,
                        SequenceOrder = eventSequence
                    });
                }
            }

            // If there's an unclosed trip, add it
            if (currentTrip != null)
            {
                trips.Add(currentTrip);
            }
        }

        return (trips, unknownCities);
    }

    private DateTime ConvertToUtc(DateTime localTime, string timeZone)
    {
        try
        {
            var tzInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
            
            // Check if the time is invalid (during DST spring forward)
            if (tzInfo.IsInvalidTime(localTime))
            {
                // Add an hour to skip past the invalid period
                localTime = localTime.AddHours(1);
            }
            
            return TimeZoneInfo.ConvertTimeToUtc(localTime, tzInfo);
        }
        catch (TimeZoneNotFoundException)
        {
            // Default to Eastern Time if timezone not found
            var estTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            
            if (estTimeZone.IsInvalidTime(localTime))
            {
                localTime = localTime.AddHours(1);
            }
            
            return TimeZoneInfo.ConvertTimeToUtc(localTime, estTimeZone);
        }
        catch (ArgumentException)
        {
            // Fallback: treat as already UTC or use a simple offset
            _logger.LogWarning("Unable to convert time {LocalTime} with timezone {TimeZone}, treating as UTC", localTime, timeZone);
            return DateTime.SpecifyKind(localTime, DateTimeKind.Utc);
        }
    }

    private TripDto MapTripToDto(Trip trip)
    {
        return new TripDto
        {
            Id = trip.Id,
            EquipmentId = trip.Equipment.EquipmentId,
            Origin = trip.OriginCity.Name,
            Destination = trip.DestinationCity?.Name ?? "In Transit",
            StartDateTime = trip.StartUtc,
            EndDateTime = trip.EndUtc,
            TotalTripHours = trip.TotalTripHours,
            Events = trip.Events
                .OrderBy(e => e.SequenceOrder)
                .Select(e => new EventDto
                {
                    Id = e.Id,
                    EquipmentId = e.EquipmentId,
                    City = e.City.Name,
                    EventCode = e.EventCode,
                    EventDescription = e.EventDescription,
                    EventLocalTime = e.EventLocalTime,
                    EventUtc = e.EventUtc,
                    SequenceOrder = e.SequenceOrder
                })
                .ToList()
        };
    }

    private class RawEvent
    {
        public string EquipmentId { get; set; } = string.Empty;
        public string CityId { get; set; } = string.Empty;
        public string EventCode { get; set; } = string.Empty;
        public DateTime EventLocalTime { get; set; }
    }
}
