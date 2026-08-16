using WSS.Domain;
using WSS.Infrastructure.Repositories;
using WSS.Service.Exceptions;

namespace WSS.Service;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ISessionContext _sessionContext;

    public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, ISessionContext sessionContext)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
    }

    public async Task<AppUser> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new AuthenticationFailedException();

        var user = await _userRepository.GetByUsernameAsync(username, cancellationToken);
        if (user is null || !_passwordHasher.Verify(password, user.PasswordHash))
            throw new AuthenticationFailedException();

        _sessionContext.SignIn(user);
        return user;
    }
}
