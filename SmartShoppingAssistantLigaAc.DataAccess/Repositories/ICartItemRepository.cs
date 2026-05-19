using SmartShoppingAssistantLigaAc.DataAccess.Entities;

namespace SmartShoppingAssistantLigaAc.DataAccess.Repositories;

public interface ICartItemRepository : IRepository<CartItem>
{
    Task<List<CartItem>> GetAllWithProductsAsync();
    Task<CartItem> GetByIdWithProductAsync(int id);
    Task<CartItem?> GetByProductIdAsync(int productId);
    Task ClearAsync();
}
