
using DriveNow.Components;
using DriveNow.Services;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Register the Blazor components and interactive server rendering.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Enable authentication state and authorization for Blazor components.
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

// Register the custom authentication provider and login service.
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(serviceProvider =>
    serviceProvider.GetRequiredService<CustomAuthStateProvider>());
builder.Services.AddScoped<AuthService>();

// Register the API services with their shared base address.
const string apiBaseAddress = "https://egolance.com/api/";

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

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
