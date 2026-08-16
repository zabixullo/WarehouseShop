using WSS.Domain;
using WSS.Domain.Enums;

namespace WSS.Service;

public sealed class SessionContext : ISessionContext
{
    public AppUser? CurrentUser { get; private set; }

    public UserRole Role => CurrentUser?.Role ?? UserRole.User;

    public bool IsAdmin => Role == UserRole.Admin;

    public void SignIn(AppUser user)
    {
        CurrentUser = user ?? throw new ArgumentNullException(nameof(user));
    }
}
