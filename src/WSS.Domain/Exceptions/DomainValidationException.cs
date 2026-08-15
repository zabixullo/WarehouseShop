namespace WSS.Domain.Exceptions;

/// <summary>Thrown when a domain entity is constructed with data that violates its invariants.</summary>
public sealed class DomainValidationException : Exception
{
    public DomainValidationException(string message) : base(message)
    {
    }
}
