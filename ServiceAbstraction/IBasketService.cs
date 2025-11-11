using Shared.Dtos.BasketModule;


namespace ServiceAbstraction
{
    public interface IBasketService
    {
        Task<BasketDto?> GetBasketAsync(string Key);
        Task<BasketDto?> CreatedOrUpdatedBasketAsync(BasketDto basketDto);
        Task<bool> DeleteBasketAsync(string Key);
    }
}
