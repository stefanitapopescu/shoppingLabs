using SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;

namespace SmartShoppingAssistantLigaAc.BusinessLogic.Services.Interfaces;

public interface IPromotionService
{
    Task<List<PromotionGetDTO>> GetAllAsync(bool activeOnly);
    Task<PromotionGetDTO> GetByIdAsync(int id);
    Task<PromotionGetDTO> CreateAsync(PromotionCreateDTO promotion);
    Task<PromotionGetDTO> UpdateAsync(int id, PromotionUpdateDTO promotion);
    Task DeleteAsync(int id);
    Task<List<PromotionGetDTO>> GetForProductAsync(int productId);
}
