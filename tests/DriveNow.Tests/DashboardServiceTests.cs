
using DriveNow.Models;
using DriveNow.Services;

namespace DriveNow.Tests;

/// <summary>
/// Tests the dashboard statistics and active booking calculation.
/// </summary>
public class DashboardServiceTests
{
    [Fact]
    public void CalculateStats_ShouldReturnCorrectTotals()
    {
        // Arrange: create sample data for all three API resources.
        var cars = new List<Car>
        {
            new() { Available = true },
            new() { Available = true },
            new() { Available = false }
        };

        var bookings = new List<Booking>
        {
            new()
            {
                StartDate = new DateTime(2026, 12, 6),
                EndDate = new DateTime(2026, 12, 8)
            },
            new()
            {
                StartDate = new DateTime(2026, 12, 9),
                EndDate = new DateTime(2026, 12, 12)
            }
        };

        var locations = new List<Location>
        {
            new(),
            new()
        };

        // Act: calculate statistics for 7 December 2026.
        var result = DashboardService.CalculateStats(
            cars,
            bookings,
            locations,
            new DateTime(2026, 12, 7));

        // Assert: only one booking is active on the reference date.
        Assert.Equal(3, result.TotalCars);
        Assert.Equal(2, result.AvailableCars);
        Assert.Equal(1, result.ActiveBookings);
        Assert.Equal(2, result.TotalLocations);
    }

    [Fact]
    public void CalculateStats_ShouldCountBookingOnReturnDate()
    {
        // Arrange: the booking ends on the reference date.
        var bookings = new List<Booking>
        {
            new()
            {
                StartDate = new DateTime(2026, 12, 5),
                EndDate = new DateTime(2026, 12, 7)
            }
        };

        // Act: calculate statistics on the return date.
        var result = DashboardService.CalculateStats(
            new List<Car>(),
            bookings,
            new List<Location>(),
            new DateTime(2026, 12, 7));

        // Assert: the return date is included in the active period.
        Assert.Equal(1, result.ActiveBookings);
    }
}
