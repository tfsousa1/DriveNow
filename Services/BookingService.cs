
using System.Net.Http.Json;
using DriveNow.Models;

namespace DriveNow.Services;

/// <summary>
/// Handles HTTP communication with the Bookings API.
/// </summary>
public class BookingService
{
    private readonly HttpClient _httpClient;

    public BookingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Retrieves all bookings from the API.
    /// The Bookings endpoint returns a JSON array directly.
    /// </summary>
    public async Task<List<Booking>> GetBookingsAsync()
    {
        var bookings = await _httpClient.GetFromJsonAsync<List<Booking>>("bookings");

        return bookings ?? new List<Booking>();
    }

    /// <summary>
    /// Retrieves a booking using its unique ID.
    /// </summary>
    public async Task<Booking?> GetBookingByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Booking>($"bookings/{id}");
    }

    /// <summary>
    /// Sends a new booking to the API.
    /// </summary>
    public async Task CreateBookingAsync(Booking booking)
    {
        var response = await _httpClient.PostAsJsonAsync("bookings", booking);

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Deletes a booking using its unique ID.
    /// </summary>
    public async Task DeleteBookingAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"bookings/{id}");

        response.EnsureSuccessStatusCode();
    }
}
