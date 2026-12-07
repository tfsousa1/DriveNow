
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace DriveNow.Services;

/// <summary>
/// Maintains the authentication state for the current Blazor session.
/// </summary>
public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(new AuthenticationState(_currentUser));
    }

    /// <summary>
    /// Marks the current session as authenticated.
    /// </summary>
    public void MarkUserAsAuthenticated(string username)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, username),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, "Staff")
        };

        var identity = new ClaimsIdentity(claims, "DriveNowAuthentication");
        _currentUser = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    /// <summary>
    /// Clears the current user's authentication state.
    /// </summary>
    public void MarkUserAsLoggedOut()
    {
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity());

        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
