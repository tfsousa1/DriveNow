
namespace DriveNow.Models;

/// <summary>
/// Stores the summary statistics displayed on the DriveNow dashboard.
/// </summary>
public class DashboardStats
{
    public int TotalCars { get; set; }

    public int AvailableCars { get; set; }

    public int ActiveBookings { get; set; }

    public int TotalLocations { get; set; }
}
