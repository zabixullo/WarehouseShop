using WSS.Domain.Enums;
using WSS.Domain.Exceptions;

namespace WSS.Domain;

/// <summary>
/// An authenticated principal (Admin or read-only User). Immutable once constructed —
/// all invariants are enforced in the constructor, same pattern as <see cref="Product"/>.
/// </summary>
public sealed class AppUser
{
    public int Id { get; }
    public string Username { get; }

    /// <summary>Self-contained encoded hash: "{iterations}.{saltBase64}.{hashBase64}".</summary>
    public string PasswordHash { get; }

    public UserRole Role { get; }

    public AppUser(int id, string username, string passwordHash, UserRole role)
    {
        if (id <= 0)
            throw new DomainValidationException("Id must be a positive integer.");
        if (string.IsNullOrWhiteSpace(username))
            throw new DomainValidationException("Username cannot be empty.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainValidationException("PasswordHash cannot be empty.");

        Id = id;
        Username = username.Trim();
        PasswordHash = passwordHash;
        Role = role;
    }
}
