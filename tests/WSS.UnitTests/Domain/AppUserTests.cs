using WSS.Domain;
using WSS.Domain.Enums;
using WSS.Domain.Exceptions;

namespace WSS.UnitTests.Domain;

public class AppUserTests
{
    [Fact]
    public void Constructor_WithValidData_SetsAllProperties()
    {
        var user = new AppUser(1, "admin", "100.salt.hash", UserRole.Admin);

        Assert.Equal(1, user.Id);
        Assert.Equal("admin", user.Username);
        Assert.Equal("100.salt.hash", user.PasswordHash);
        Assert.Equal(UserRole.Admin, user.Role);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithNonPositiveId_Throws(int id)
    {
        Assert.Throws<DomainValidationException>(() => new AppUser(id, "admin", "hash", UserRole.Admin));
    }

    [Fact]
    public void Constructor_WithEmptyUsername_Throws()
    {
        Assert.Throws<DomainValidationException>(() => new AppUser(1, "   ", "hash", UserRole.User));
    }

    [Fact]
    public void Constructor_WithEmptyPasswordHash_Throws()
    {
        Assert.Throws<DomainValidationException>(() => new AppUser(1, "admin", "  ", UserRole.User));
    }
}
