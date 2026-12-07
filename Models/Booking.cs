
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DriveNow.Models;

/// <summary>
/// Represents a customer booking returned by the Bookings API.
/// Includes the selected car, rental location and booking dates.
/// </summary>
public class Booking
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("carId")]
    public int CarId { get; set; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("locationId")]
    public int LocationId { get; set; }

    [Required]
    [StringLength(100)]
    [JsonPropertyName("customerName")]
    public string CustomerName { get; set; } = string.Empty;

    // The API uses pickupDate and returnDate instead of StartDate and EndDate.
    [JsonPropertyName("pickupDate")]
    public DateTime StartDate { get; set; }

    [JsonPropertyName("returnDate")]
    public DateTime EndDate { get; set; }
}
