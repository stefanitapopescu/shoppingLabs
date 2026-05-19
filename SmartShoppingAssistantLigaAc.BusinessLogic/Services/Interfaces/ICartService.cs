using SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;
using SmartShoppingAssistantLigaAc.BusinessLogic.Models;

namespace SmartShoppingAssistantLigaAc.BusinessLogic.Services.Interfaces;

public interface ICartService
{
    Task<CartGetDTO> GetCurrentCartAsync();
    Task<CartGetDTO> AddItemAsync(CartItemCreateDTO cartItem);
    Task<CartGetDTO> UpdateItemAsync(int itemId, CartItemUpdateDTO cartItem);
    Task<CartGetDTO> DeleteItemAsync(int itemId);
    Task<AnalysisResponse> AnalyzeCartAsync();
    Task ClearCartAsync();
}
