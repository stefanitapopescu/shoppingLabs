using Microsoft.EntityFrameworkCore;
using SmartShoppingAssistantLigaAc.DataAccess.Entities;

namespace SmartShoppingAssistantLigaAc.DataAccess.Repositories;

public class ProductRepository(SmartShoppingAssistantDbContext context)
    : BaseRepository<Product>(context), IProductRepository
{
    public async Task<List<Product>> GetAllWithCategoriesAsync()
    {
        return await Context.Products
            .Include(p => p.Categories)
            .ToListAsync();
    }

    public async Task<Product> GetByIdWithCategoriesAsync(int id)
    {
        var product = await Context.Products
            .Include(p => p.Categories)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            throw new Exception($"Product with id {id} not found");
        }

        return product;
    }

    public async Task<List<Product>> SearchAsync(string query)
    {
        return await Context.Products
            .Include(product => product.Categories)
            .Where(product => product.Name.Contains(query) || product.Description.Contains(query))
            .Take(10)
            .ToListAsync();
    }

    public async Task<List<Product>> GetByCategoryAsync(int categoryId)
    {
        return await Context.Products
            .Include(product => product.Categories)
            .Where(product => product.Categories.Any(category => category.Id == categoryId))
            .Take(10)
            .ToListAsync();
    }
}
