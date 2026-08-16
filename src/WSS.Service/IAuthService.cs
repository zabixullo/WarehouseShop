using WSS.Domain;

namespace WSS.Service;

public interface IAuthService
{
    /// <summary>Authenticates and, on success, elevates the current <see cref="ISessionContext"/>. Throws <see cref="Exceptions.AuthenticationFailedException"/> on failure.</summary>
    Task<AppUser> LoginAsync(string username, string password, CancellationToken cancellationToken = default);
}
