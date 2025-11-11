namespace DomianLayer.Exceptions
{
    public sealed class DeliveryMethodNotFoundException(int id) : NotFoundException($"No Delivery Method Was Found For This Id")
    {
    }
}
