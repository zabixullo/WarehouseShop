namespace WSS.DAL.Exceptions;

/// <summary>Thrown when the configured inventory data file cannot be located on disk.</summary>
public sealed class DataFileNotFoundException : Exception
{
    public DataFileNotFoundException(string filePath)
        : base($"Inventory data file not found: '{filePath}'.")
    {
    }
}
