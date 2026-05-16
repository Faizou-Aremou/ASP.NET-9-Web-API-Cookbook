using CountBy.Data;
using CountBy.Models;
using CountBy.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ProductsService(AppDbContext context) : IProductsService
{
    public async Task<IReadOnlyCollection<CategoryDTO>> GetCategoryInfoAsync()
    {
        var products = await context.Products.AsNoTracking().ToListAsync();
        var productsByCategory = products.CountBy(p => p.CategoryId).OrderBy(x => x.Key);
        return productsByCategory.Select(categoryGroup => new
        CategoryDTO
        {
            CategoryId = categoryGroup.Key,
            ProductCount = categoryGroup.Value
        }).ToList();
    }

}