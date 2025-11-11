using DomianLayer.Exceptions;

namespace DomainLayer.Exceptions
{
    public sealed class UserNotFoundException(string Email) : NotFoundException($"User With Email {Email} Is Not Found")
    {
    }
}
