namespace DomianLayer.Exceptions
{
    public sealed class AddressNotFoundException(string UserName) : NotFoundException($"user:{UserName} has no address")
    {
    }
}
