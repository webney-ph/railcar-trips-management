using System.Net.Http.Json;
using RailCar.Core.Models.DTOs;

namespace RailCar.Web.Services;

public class TripApiService
{
    private readonly HttpClient _httpClient;

    public TripApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TripDto>> GetAllTripsAsync()
    {
        try
        {
            var trips = await _httpClient.GetFromJsonAsync<List<TripDto>>("api/trips");
            return trips ?? new List<TripDto>();
        }
        catch
        {
            return new List<TripDto>();
        }
    }

    public async Task<TripDto?> GetTripByIdAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<TripDto>($"api/trips/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<UploadResultDto> UploadEventsFileAsync(Stream fileStream, string fileName)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(fileStream);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            content.Add(fileContent, "file", fileName);

            var response = await _httpClient.PostAsync("api/trips/upload", content);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<UploadResultDto>();
                return result ?? new UploadResultDto { Success = false, Message = "Failed to parse response" };
            }
            else
            {
                // Try to get the detailed error message from the response
                var errorContent = await response.Content.ReadAsStringAsync();
                var message = $"Upload failed: {response.ReasonPhrase}";
                
                if (!string.IsNullOrWhiteSpace(errorContent))
                {
                    try
                    {
                        var errorResult = await response.Content.ReadFromJsonAsync<UploadResultDto>();
                        if (errorResult != null && !string.IsNullOrWhiteSpace(errorResult.Message))
                        {
                            message = errorResult.Message;
                        }
                        else
                        {
                            message = $"{message} - {errorContent}";
                        }
                    }
                    catch
                    {
                        message = $"{message} - {errorContent}";
                    }
                }
                
                return new UploadResultDto { Success = false, Message = message };
            }
        }
        catch (Exception ex)
        {
            return new UploadResultDto { Success = false, Message = $"Error: {ex.Message}" };
        }
    }
}
