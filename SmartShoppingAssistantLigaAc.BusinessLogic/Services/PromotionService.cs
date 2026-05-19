using SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;
using SmartShoppingAssistantLigaAc.BusinessLogic.Services.Interfaces;
using SmartShoppingAssistantLigaAc.DataAccess.Entities;
using SmartShoppingAssistantLigaAc.DataAccess.Repositories;

namespace SmartShoppingAssistantLigaAc.BusinessLogic.Services;

public class PromotionService(
    IRepository<Promotion> promotionRepository,
    IProductRepository productRepository,
    IRepository<Category> categoryRepository) : IPromotionService
{
    public async Task<List<PromotionGetDTO>> GetAllAsync(bool activeOnly)
    {
        var promotions = await promotionRepository.GetAllAsync();

        if (activeOnly)
        {
            promotions = promotions
                .Where(promotion => promotion.IsActive)
                .ToList();
        }

        return promotions.Select(MapToGetDTO).ToList();
    }

    public async Task<PromotionGetDTO> GetByIdAsync(int id)
    {
        var promotion = await promotionRepository.GetByIdAsync(id);

        return MapToGetDTO(promotion);
    }

    public async Task<PromotionGetDTO> CreateAsync(PromotionCreateDTO promotion)
    {
        await ValidatePromotionScopeAsync(promotion.ProductId, promotion.CategoryId);

        var entity = new Promotion
        {
            Name = promotion.Name,
            Type = promotion.Type,
            Threshold = promotion.Threshold,
            Reward = promotion.Reward,
            RewardValue = promotion.RewardValue,
            ProductId = promotion.ProductId,
            CategoryId = promotion.CategoryId,
            IsActive = promotion.IsActive
        };

        var createdPromotion = await promotionRepository.AddAsync(entity);

        return MapToGetDTO(createdPromotion);
    }

    public async Task<PromotionGetDTO> UpdateAsync(int id, PromotionUpdateDTO promotion)
    {
        await ValidatePromotionScopeAsync(promotion.ProductId, promotion.CategoryId);

        var entity = await promotionRepository.GetByIdAsync(id);

        entity.Name = promotion.Name;
        entity.Type = promotion.Type;
        entity.Threshold = promotion.Threshold;
        entity.Reward = promotion.Reward;
        entity.RewardValue = promotion.RewardValue;
        entity.ProductId = promotion.ProductId;
        entity.CategoryId = promotion.CategoryId;
        entity.IsActive = promotion.IsActive;

        var updatedPromotion = await promotionRepository.UpdateAsync(entity);

        return MapToGetDTO(updatedPromotion);
    }

    public async Task DeleteAsync(int id)
    {
        await promotionRepository.DeleteAsync(id);
    }

    public async Task<List<PromotionGetDTO>> GetForProductAsync(int productId)
    {
        var product = await productRepository.GetByIdWithCategoriesAsync(productId);
        var categoryIds = product.Categories
            .Select(category => category.Id)
            .ToHashSet();

        var promotions = await promotionRepository.GetAllAsync();

        return promotions
            .Where(promotion => promotion.IsActive &&
                (promotion.ProductId == productId ||
                 (promotion.CategoryId.HasValue && categoryIds.Contains(promotion.CategoryId.Value))))
            .Select(MapToGetDTO)
            .ToList();
    }

    private async Task ValidatePromotionScopeAsync(int? productId, int? categoryId)
    {
        if (productId.HasValue)
        {
            await productRepository.GetByIdAsync(productId.Value);
        }

        if (categoryId.HasValue)
        {
            await categoryRepository.GetByIdAsync(categoryId.Value);
        }
    }

    private static PromotionGetDTO MapToGetDTO(Promotion promotion)
    {
        return new PromotionGetDTO
        {
            Id = promotion.Id,
            Name = promotion.Name,
            Type = promotion.Type,
            Threshold = promotion.Threshold,
            Reward = promotion.Reward,
            RewardValue = promotion.RewardValue,
            ProductId = promotion.ProductId,
            CategoryId = promotion.CategoryId,
            IsActive = promotion.IsActive
        };
    }
}
