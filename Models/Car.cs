
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DriveNow.Models;

/// <summary>
/// Represents a rental car returned by the Cars API.
/// Data annotations define the validation rules required by the CA3 brief.
/// </summary>
public class Car
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    // Registration numbers must contain between 5 and 20 characters.
    [Required]
    [StringLength(20, MinimumLength = 5)]
    [JsonPropertyName("registrationNumber")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [JsonPropertyName("make")]
    public string Make { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    // The accepted manufacturing year range is defined in the assignment.
    [Range(1990, 2035)]
    [JsonPropertyName("year")]
    public int Year { get; set; }

    [Range(1, 1000)]
    [JsonPropertyName("dailyRate")]
    public decimal DailyRate { get; set; }

    [Required]
    [StringLength(20)]
    [JsonPropertyName("fuelType")]
    public string FuelType { get; set; } = string.Empty;

    [JsonPropertyName("available")]
    public bool Available { get; set; }
}
