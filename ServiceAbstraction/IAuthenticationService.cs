using Shared.Dtos.IdentityModule;
using Shared.Dtos.OrderModule;


namespace ServiceAbstraction
{
    public interface IAuthenticationService
    {
        Task<UserResultDto> LoginAsync(LoginDto loginDto);
        Task<UserResultDto> RegisterAsync(RegisterDto registerDto);
        Task<bool> CheckEmailAsync(string Email);
        Task<AddressDto> GetCurrentUserAddress(string Email);
        Task<AddressDto> UpdateCurrentUserAddress(AddressDto addressDto, string Email);
        Task<UserResultDto> GetCurrentUser(string Email);
    }
}
