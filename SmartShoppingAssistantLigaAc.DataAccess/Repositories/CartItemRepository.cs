using Microsoft.EntityFrameworkCore;
using SmartShoppingAssistantLigaAc.DataAccess.Entities;

namespace SmartShoppingAssistantLigaAc.DataAccess.Repositories;

public class CartItemRepository(SmartShoppingAssistantDbContext context)
    : BaseRepository<CartItem>(context), ICartItemRepository
{
    public async Task<List<CartItem>> GetAllWithProductsAsync()
    {
        return await Context.CartItems
            .Include(cartItem => cartItem.Product)
            .ThenInclude(product => product.Categories)
            .ToListAsync();
    }

    public async Task<CartItem> GetByIdWithProductAsync(int id)
    {
        var cartItem = await Context.CartItems
            .Include(cartItem => cartItem.Product)
            .ThenInclude(product => product.Categories)
            .FirstOrDefaultAsync(cartItem => cartItem.Id == id);

        if (cartItem == null)
        {
            throw new Exception($"Cart item with id {id} not found");
        }

        return cartItem;
    }

    public async Task<CartItem?> GetByProductIdAsync(int productId)
    {
        return await Context.CartItems
            .FirstOrDefaultAsync(cartItem => cartItem.ProductId == productId);
    }

    public async Task ClearAsync()
    {
        var cartItems = await Context.CartItems.ToListAsync();

        Context.CartItems.RemoveRange(cartItems);
        await Context.SaveChangesAsync();
    }
}
