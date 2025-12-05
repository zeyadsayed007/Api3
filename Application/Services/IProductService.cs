using ECommerce.Application.Specifications;
using ECommerce.Shared.Dtos;

namespace ECommerce.Application.Services
{
    public interface IProductService
    {
        Task<Pagination<ProductDto>> GetProductsAsync(ProductSpecParams specParams);
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<IReadOnlyList<string>> GetBrandsAsync();
        Task<IReadOnlyList<string>> GetTypesAsync();
    }
}
