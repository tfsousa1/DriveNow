
using DriveNow.Components;
using DriveNow.Services;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Register Blazor components and enable interactive server rendering.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure component-level authorization and make authentication state
// available to components through cascading parameters.
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

// Register the custom authentication provider and authentication service.
// Scoped lifetime keeps the authentication state associated with the user circuit.
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(serviceProvider =>
    serviceProvider.GetRequiredService<CustomAuthStateProvider>());
builder.Services.AddScoped<AuthService>();

// Register the dashboard service responsible for combining API data
// and calculating the statistics displayed on the dashboard.
builder.Services.AddScoped<DashboardService>();

// Configure the shared API base address used by all application services.
const string apiBaseAddress = "https://egolance.com/api/";

// Register a typed HttpClient for each API service.
builder.Services.AddHttpClient<CarService>(client =>
{
    client.BaseAddress = new Uri(apiBaseAddress);
});

builder.Services.AddHttpClient<BookingService>(client =>
{
    client.BaseAddress = new Uri(apiBaseAddress);
});

builder.Services.AddHttpClient<LocationService>(client =>
{
    client.BaseAddress = new Uri(apiBaseAddress);
});

var app = builder.Build();

// Configure error handling and security middleware for production.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// Configure the HTTP request pipeline.
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

// Map static resources and the root Blazor component.
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Start the web application.
app.Run();
