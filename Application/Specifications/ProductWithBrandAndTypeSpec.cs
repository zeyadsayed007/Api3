using Domain.Entities;
using System;
using System.Linq.Expressions;

namespace ECommerce.Application.Specifications
{
    public class ProductWithBrandAndTypeSpec : BaseSpecification<Product>
    {
        public ProductWithBrandAndTypeSpec(ProductSpecParams specParams)
            : base()
        {
            // Criteria
            if (!string.IsNullOrEmpty(specParams.Search))
            {
                var lowered = specParams.Search.Trim().ToLower();
                SetCriteria(p => p.Name.ToLower().Contains(lowered) || (p.Description != null && p.Description.ToLower().Contains(lowered)));
            }
            if (specParams.BrandId.HasValue)
            {
                var prev = Criteria;
                SetCriteria(p => (prev == null ? true : prev.Compile()(p)) && p.BrandId == specParams.BrandId.Value);
            }
            if (specParams.TypeId.HasValue)
            {
                var prev = Criteria;
                SetCriteria(p => (prev == null ? true : prev.Compile()(p)) && p.TypeId == specParams.TypeId.Value);
            }

            AddInclude(p => p.ProductBrand!);
            AddInclude(p => p.ProductType!);

            // Sorting
            if (!string.IsNullOrEmpty(specParams.Sort))
            {
                switch (specParams.Sort)
                {
                    case "priceAsc":
                        AddOrderBy(p => p.Price);
                        break;
                    case "priceDesc":
                        AddOrderByDescending(p => p.Price);
                        break;
                    default:
                        AddOrderBy(p => p.Name);
                        break;
                }
            }
            else
            {
                AddOrderBy(p => p.Name);
            }

            // Paging
            var skip = (specParams.PageIndex - 1) * specParams.PageSize;
            ApplyPaging(skip, specParams.PageSize);
        }
    }
}
