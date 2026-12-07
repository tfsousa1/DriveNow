
using System.Net.Http.Json;
using DriveNow.Models;

namespace DriveNow.Services;

/// <summary>
/// Handles read-only HTTP communication with the Locations API.
/// </summary>
public class LocationService
{
    private readonly HttpClient _httpClient;

    public LocationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Retrieves all rental locations from the API.
    /// </summary>
    public async Task<List<Location>> GetLocationsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<Location>>("locations");

        return response?.Value ?? new List<Location>();
    }

    /// <summary>
    /// Retrieves one rental location using its unique ID.
    /// </summary>
    public async Task<Location?> GetLocationByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Location>($"locations/{id}");
    }
}
