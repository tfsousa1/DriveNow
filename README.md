# DriveNow – Car Rental Management System

## Project Overview

DriveNow is a web-based car rental management system developed with **Blazor Web App and .NET 10**. It provides staff with a central interface to manage rental vehicles and bookings, explore rental locations, and monitor fleet activity through a dashboard.

The application uses a component-based structure, reusable Razor components, dedicated application services, and external REST APIs.

## Features

### Dashboard
- Displays total cars, available cars, active bookings, and rental locations.
- Retrieves data through the application services and calculates fleet statistics.

### Car management
- Retrieves and displays vehicles from the Cars API.
- Creates, edits, and deletes car records.
- Supports vehicle search and availability filtering.
- Displays vehicle details, daily rates, and availability status.

### Booking management
- Retrieves and displays customer bookings.
- Creates and deletes bookings.
- Supports booking search and validation.
- Displays API validation/conflict feedback when a booking cannot be created.

### Rental locations
- Retrieves and displays rental branches.
- Supports searching by branch name, city, or county.
- Displays location details. Locations are read-only, as required by the API.

### Authentication
- Staff login and logout.
- Protected application pages.
- Custom authentication state provider.

## Technologies

- C# and .NET 10
- Blazor Web App and Razor Components
- Bootstrap, HTML5, and CSS3
- REST APIs and `HttpClient`
- xUnit
- Git, GitHub, and GitHub Actions

## External API Integration

**Base URL:** `https://egolance.com/api/`

| API | Endpoint | Supported operations in DriveNow |
|---|---|---|
| Cars | `/cars` | GET, GET by ID, POST, PUT, DELETE |
| Bookings | `/bookings` | GET, GET by ID, POST, DELETE |
| Locations | `/locations` | GET, GET by ID (read-only) |

API communication is separated into `CarService`, `BookingService`, and `LocationService`. JSON responses are mapped to C# model classes.

## Project Structure

```text
DriveNow/
├── .github/workflows/
├── Components/
│   ├── Layout/
│   ├── Pages/
│   └── Shared/
├── Models/
├── Services/
├── tests/DriveNow.Tests/
├── wwwroot/
├── Program.cs
├── DriveNow.csproj
└── DriveNow.slnx
```

## Reusable Components

| Component | Responsibility |
|---|---|
| `AppAlert` | Displays reusable feedback and error messages. |
| `ConfirmDeleteModal` | Displays a reusable deletion confirmation dialog. |
| `DashboardCard` | Displays configurable dashboard statistics and icons. |
| `SearchBox` | Provides a reusable search input with parent-controlled state. |

## Application Services

- `CarService` – communicates with the Cars API.
- `BookingService` – communicates with the Bookings API.
- `LocationService` – communicates with the read-only Locations API.
- `DashboardService` – combines API data and calculates dashboard statistics.
- `AuthService` – validates the demonstration staff credentials and handles login/logout.
- `CustomAuthStateProvider` – maintains the current Blazor authentication state.

Services are registered through dependency injection in `Program.cs`.

## Demo Login

| Field | Value |
|---|---|
| Username | `admin` |
| Password | `@admin123` |

These hardcoded credentials are for academic demonstration only and are not suitable for production use.

## Getting Started

### Requirements

- .NET 10 SDK
- Visual Studio 2022 or another compatible .NET IDE
- Internet access to reach the external APIs

### Run locally

```bash
git clone https://github.com/tfsousa1/DriveNow.git
cd DriveNow
dotnet restore
dotnet build
dotnet run
```

Open the local address displayed in the terminal and sign in with the demo credentials above.

## Tests

Run the xUnit test project with:

```bash
dotnet test tests/DriveNow.Tests/DriveNow.Tests.csproj
```

## Continuous Integration

The GitHub Actions workflow in `.github/workflows/dotnet.yml` is configured to build the application and run the test project on pushes and pull requests to `main`.

## Screenshots

The `screenshots/` directory contains the selected application captures, including validation, confirmation, and loading states. The main workflows are shown below.

### Staff login

![DriveNow staff login](screenshots/login.webp)

### Dashboard

![Dashboard with fleet and booking statistics](screenshots/dashboard.webp)

### Car management

![Car list with search and availability controls](screenshots/cars-management.webp)

![Create car form](screenshots/car-create-form.webp)

![Edit car form](screenshots/car-edit-form.webp)

### Booking management

![Bookings list](screenshots/bookings-management.webp)

![Create booking form](screenshots/booking-create-form.webp)

### Rental locations

![Locations overview](screenshots/locations-overview.webp)

![Location details](screenshots/location-details-cork-airport.webp)

## Author

Tamires Sousa
