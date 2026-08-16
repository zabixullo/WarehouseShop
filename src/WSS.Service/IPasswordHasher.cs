namespace WSS.Service;

public interface IPasswordHasher
{
    /// <summary>Produces a self-contained encoded hash (iterations + salt + hash) safe to store as a single column.</summary>
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
