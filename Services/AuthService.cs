
namespace DriveNow.Services;

/// <summary>
/// Validates staff credentials and manages login and logout operations.
/// </summary>
public class AuthService
{
    private readonly CustomAuthStateProvider _authStateProvider;

    // Demo credentials required by the CA3 assignment.
    private const string ValidUsername = "admin";
    private const string ValidPassword = "@admin123";

    public AuthService(CustomAuthStateProvider authStateProvider)
    {
        _authStateProvider = authStateProvider;
    }

    /// <summary>
    /// Checks the supplied credentials and starts an authenticated session.
    /// </summary>
    public Task<bool> LoginAsync(string username, string password)
    {
        if (username != ValidUsername || password != ValidPassword)
        {
            return Task.FromResult(false);
        }

        _authStateProvider.MarkUserAsAuthenticated(username);

        return Task.FromResult(true);
    }

    /// <summary>
    /// Ends the current authenticated session.
    /// </summary>
    public Task LogoutAsync()
    {
        _authStateProvider.MarkUserAsLoggedOut();

        return Task.CompletedTask;
    }
}
