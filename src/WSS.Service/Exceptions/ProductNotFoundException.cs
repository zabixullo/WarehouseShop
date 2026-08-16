namespace WSS.Service.Exceptions;

public sealed class ProductNotFoundException : Exception
{
    public ProductNotFoundException(int id) : base($"No product found with Id {id}.")
    {
    }
}
