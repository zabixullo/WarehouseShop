using WSS.Domain;
using WSS.Domain.Enums;

namespace WSS.Service;

/// <summary>
/// Holds the current run's authenticated principal in memory. Registered as a singleton —
/// this console app is single-threaded and single-session, so no per-request scoping is needed.
/// Defaults to an anonymous, read-only <see cref="UserRole.User"/> session.
/// </summary>
public interface ISessionContext
{
    AppUser? CurrentUser { get; }

    UserRole Role { get; }

    bool IsAdmin { get; }

    void SignIn(AppUser user);
}
