namespace DomianLayer.Exceptions
{
    public class BasketNotFoundException(string Id) : NotFoundException($"Basket With Id ={Id} is not Found")
    {
    }
}
