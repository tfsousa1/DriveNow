
using System.Net.Http.Json;
using DriveNow.Models;

namespace DriveNow.Services;

/// <summary>
/// Handles all HTTP communication with the Cars API.
/// Keeps API requests separate from the Blazor components.
/// </summary>
public class CarService
{
    private readonly HttpClient _httpClient;

    public CarService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Retrieves all cars from the API.
    /// </summary>
    public async Task<List<Car>> GetCarsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<Car>>("cars");

        return response?.Value ?? new List<Car>();
    }

    /// <summary>
    /// Retrieves one car using its unique ID.
    /// </summary>
    public async Task<Car?> GetCarByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Car>($"cars/{id}");
    }

    /// <summary>
    /// Sends a new car to the API.
    /// </summary>
    public async Task CreateCarAsync(Car car)
    {
        var response = await _httpClient.PostAsJsonAsync("cars", car);

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Updates an existing car.
    /// </summary>
    public async Task UpdateCarAsync(Car car)
    {
        var response = await _httpClient.PutAsJsonAsync($"cars/{car.Id}", car);

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Deletes a car using its unique ID.
    /// </summary>
    public async Task DeleteCarAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"cars/{id}");

        response.EnsureSuccessStatusCode();
    }
}
