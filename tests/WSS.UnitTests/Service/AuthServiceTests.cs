using Moq;
using WSS.Domain;
using WSS.Domain.Enums;
using WSS.Infrastructure.Repositories;
using WSS.Service;
using WSS.Service.Exceptions;

namespace WSS.UnitTests.Service;

public class AuthServiceTests
{
    private static readonly AppUser Admin = new(1, "admin", "hashed-value", UserRole.Admin);

    private static AuthService CreateService(
        out Mock<IUserRepository> userRepository, out Mock<IPasswordHasher> passwordHasher, out ISessionContext sessionContext)
    {
        userRepository = new Mock<IUserRepository>();
        userRepository.Setup(r => r.GetByUsernameAsync("admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Admin);
        userRepository.Setup(r => r.GetByUsernameAsync("nobody", It.IsAny<CancellationToken>()))
            .ReturnsAsync((AppUser?)null);

        passwordHasher = new Mock<IPasswordHasher>();
        sessionContext = new SessionContext();

        return new AuthService(userRepository.Object, passwordHasher.Object, sessionContext);
    }

    [Fact]
    public async Task LoginAsync_WithCorrectPassword_SignsIntoSessionAndReturnsUser()
    {
        var service = CreateService(out _, out var passwordHasher, out var sessionContext);
        passwordHasher.Setup(h => h.Verify("correct-password", Admin.PasswordHash)).Returns(true);

        var user = await service.LoginAsync("admin", "correct-password");

        Assert.Equal(Admin, user);
        Assert.True(sessionContext.IsAdmin);
        Assert.Equal(UserRole.Admin, sessionContext.Role);
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ThrowsAndLeavesSessionAnonymous()
    {
        var service = CreateService(out _, out var passwordHasher, out var sessionContext);
        passwordHasher.Setup(h => h.Verify("wrong-password", Admin.PasswordHash)).Returns(false);

        await Assert.ThrowsAsync<AuthenticationFailedException>(() => service.LoginAsync("admin", "wrong-password"));

        Assert.False(sessionContext.IsAdmin);
    }

    [Fact]
    public async Task LoginAsync_WithUnknownUsername_Throws()
    {
        var service = CreateService(out _, out _, out _);

        await Assert.ThrowsAsync<AuthenticationFailedException>(() => service.LoginAsync("nobody", "anything"));
    }

    [Theory]
    [InlineData("", "password")]
    [InlineData("admin", "")]
    [InlineData(" ", " ")]
    public async Task LoginAsync_WithBlankCredentials_Throws(string username, string password)
    {
        var service = CreateService(out _, out _, out _);

        await Assert.ThrowsAsync<AuthenticationFailedException>(() => service.LoginAsync(username, password));
    }
}
