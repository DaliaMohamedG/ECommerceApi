using Shared;
using Shared.Dtos.ProductModule;


namespace ServiceAbstraction
{
    public interface IProductService
    {
        Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductQueryParams queryParams);
        Task<ProductResultDto?> GetProductByIdAsync(int Id);
        Task<IEnumerable<TypeResultDto>> GetAllTypesAsync();
        Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync();
    }
}
