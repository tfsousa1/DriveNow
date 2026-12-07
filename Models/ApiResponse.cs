
using System.Text.Json.Serialization;

namespace DriveNow.Models;

/// <summary>
/// Represents the standard response returned by the DriveNow APIs.
/// The generic type allows the response to contain different data models.
/// </summary>
public class ApiResponse<T>
{
    // Contains the actual records returned by the API.
    [JsonPropertyName("value")]
    public List<T> Value { get; set; } = new();

    // Indicates how many records are included in the response.
    [JsonPropertyName("Count")]
    public int Count { get; set; }
}
