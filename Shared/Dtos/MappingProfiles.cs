using AutoMapper;
using ECommerce.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ECommerce.Shared.Dtos
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(d => d.BrandName, o => o.MapFrom(s => s.ProductBrand != null ? s.ProductBrand.Name : string.Empty))
                .ForMember(d => d.TypeName, o => o.MapFrom(s => s.ProductType != null ? s.ProductType.Name : string.Empty));
        }
    }
}
