
using DriveNow.Models;

namespace DriveNow.Services;

/// <summary>
/// Collects data from the application services and calculates dashboard statistics.
/// </summary>
public class DashboardService
{
    private readonly CarService _carService;
    private readonly BookingService _bookingService;
    private readonly LocationService _locationService;

    public DashboardService(
        CarService carService,
        BookingService bookingService,
        LocationService locationService)
    {
        _carService = carService;
        _bookingService = bookingService;
        _locationService = locationService;
    }

    /// <summary>
    /// Retrieves the data required by the dashboard and calculates its statistics.
    /// </summary>
    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var cars = await _carService.GetCarsAsync();
        var bookings = await _bookingService.GetBookingsAsync();
        var locations = await _locationService.GetLocationsAsync();

        return CalculateStats(cars, bookings, locations, DateTime.Today);
    }

    /// <summary>
    /// Calculates dashboard totals using the supplied data and reference date.
    /// A booking is active when today falls between its pickup and return dates.
    /// </summary>
    public static DashboardStats CalculateStats(
        List<Car> cars,
        List<Booking> bookings,
        List<Location> locations,
        DateTime referenceDate)
    {
        return new DashboardStats
        {
            TotalCars = cars.Count,
            AvailableCars = cars.Count(car => car.Available),

            // Both the pickup date and return date are included in this calculation.
            ActiveBookings = bookings.Count(booking =>
                booking.StartDate.Date <= referenceDate.Date &&
                booking.EndDate.Date >= referenceDate.Date),

            TotalLocations = locations.Count
        };
    }
}
