using System.ComponentModel;
using SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;
using SmartShoppingAssistantLigaAc.BusinessLogic.Services.Interfaces;

namespace SmartShoppingAssistantLigaAc.BusinessLogic.Tools;

public static class ShoppingTools
{
    [Description("Get all active promotions that apply to a specific product (by product ID or its category).")]
    public static async Task<List<PromotionGetDTO>> GetPromotionsForProduct(
        [Description("The product ID to check")] int productId,
        IPromotionService promotionService)
    {
        var products= await promotionService.GetForProductAsync(productId);
        return products;
    }

    [Description("Search products by name or description.")]
    public static async Task<List<ProductGetDTO>> SearchProducts(
        [Description("The search text")] string query,
        IProductService productService)
    {
        var products=await productService.SearchAsync(query);
        return products;
    }

    [Description("Get products that belong to a category.")]
    public static async Task<List<ProductGetDTO>> GetProductsByCategory(
        [Description("The category ID")] int categoryId,
        IProductService productService)
    {
        var products= await productService.GetByCategoryAsync(categoryId);
        return products;
    }
}
