using Domain.Entities;
using System;
using System.Linq.Expressions;

namespace ECommerce.Application.Specifications
{
    public class ProductByIdWithBrandAndTypeSpec : BaseSpecification<Product>
    {
        public ProductByIdWithBrandAndTypeSpec(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand!);
            AddInclude(p => p.ProductType!);
        }
    }
}
