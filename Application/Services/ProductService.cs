using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Application.Specifications;
using ECommerce.Shared.Dtos;

namespace ECommerce.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<ProductBrand> _brandRepo;
        private readonly IGenericRepository<ProductType> _typeRepo;
        private readonly IMapper _mapper;

        public ProductService(IGenericRepository<Product> productRepo,
                              IGenericRepository<ProductBrand> brandRepo,
                              IGenericRepository<ProductType> typeRepo,
                              IMapper mapper)
        {
            _productRepo = productRepo;
            _brandRepo = brandRepo;
            _typeRepo = typeRepo;
            _mapper = mapper;
        }

        public async Task<Pagination<ProductDto>> GetProductsAsync(ProductSpecParams specParams)
        {
            var spec = new ProductWithBrandAndTypeSpec(specParams);
            var countSpec = new ProductWithBrandAndTypeSpec(new ProductSpecParams
            {
                BrandId = specParams.BrandId,
                TypeId = specParams.TypeId,
                Search = specParams.Search
            });

            var totalItems = await _productRepo.CountAsync(countSpec);
            var products = await _productRepo.ListAsync(spec);
            var data = products.Select(p => _mapper.Map<ProductDto>(p)).ToList();

            return new Pagination<ProductDto>(specParams.PageIndex, specParams.PageSize, totalItems, data);
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var spec = new ProductByIdWithBrandAndTypeSpec(id);
            var product = await _productRepo.GetEntityWithSpec(spec);
            return product == null ? null : _mapper.Map<ProductDto>(product);
        }

        public async Task<IReadOnlyList<string>> GetBrandsAsync()
        {
            var brands = await _brandRepo.GetAllAsync();
            return brands.Select(b => b is ECommerce.Domain.Entities.ProductBrand pb ? pb.Name : string.Empty).ToList();
        }

        public async Task<IReadOnlyList<string>> GetTypesAsync()
        {
            var types = await _typeRepo.GetAllAsync();
            return types.Select(t => t is ECommerce.Domain.Entities.ProductType pt ? pt.Name : string.Empty).ToList();
        }
    }
}
