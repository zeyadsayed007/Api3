using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data
{
    public static class StoreContextSeed
    {
        public static async Task SeedAsync(StoreContext context)
        {
            if (!await context.ProductBrands.AnyAsync())
            {
                var brands = new[]
                {
                    new ProductBrand { Name = "Acme" },
                    new ProductBrand { Name = "Contoso" },
                    new ProductBrand { Name = "NorthWind" }
                };
                context.ProductBrands.AddRange(brands);
            }

            if (!await context.ProductTypes.AnyAsync())
            {
                var types = new[]
                {
                    new ProductType { Name = "Shoes" },
                    new ProductType { Name = "Electronics" },
                    new ProductType { Name = "Furniture" }
                };
                context.ProductTypes.AddRange(types);
            }

            if (!await context.Products.AnyAsync())
            {
                var products = new[]
                {
                    new Product { Name = "Running Shoes", Description = "Lightweight running shoe", Price = 79.99m, BrandId = 1, TypeId = 1, PictureUrl = "/images/products/shoe1.png" },
                    new Product { Name = "Smart Watch", Description = "Tracking & notifications", Price = 199.50m, BrandId = 2, TypeId = 2, PictureUrl = "/images/products/watch1.png" },
                    new Product { Name = "Office Chair", Description = "Ergonomic chair", Price = 150.00m, BrandId = 3, TypeId = 3, PictureUrl = "/images/products/chair1.png" }
                };
                context.Products.AddRange(products);
            }

            await context.SaveChangesAsync();
        }
    }
}
