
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
    /// The Locations endpoint returns a JSON array directly.
    /// </summary>
    public async Task<List<Location>> GetLocationsAsync()
    {
        var locations = await _httpClient.GetFromJsonAsync<List<Location>>("locations");

        return locations ?? new List<Location>();
    }

    /// <summary>
    /// Retrieves one rental location using its unique ID.
    /// </summary>
    public async Task<Location?> GetLocationByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Location>($"locations/{id}");
    }
}
