using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using SmartShoppingAssistantLigaAc.BusinessLogic.Agents;
using SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;
using SmartShoppingAssistantLigaAc.BusinessLogic.Models;
using SmartShoppingAssistantLigaAc.BusinessLogic.Services.Interfaces;
using SmartShoppingAssistantLigaAc.DataAccess.Entities;
using SmartShoppingAssistantLigaAc.DataAccess.Entities.Enums;
using SmartShoppingAssistantLigaAc.DataAccess.Repositories;
using System.Text.Json;

namespace SmartShoppingAssistantLigaAc.BusinessLogic.Services;

public class CartService(
    ICartItemRepository cartItemRepository,
    IProductRepository productRepository,
    IRepository<Promotion> promotionRepository,
    IRepository<Category> categoryRepository,
    IPromotionCheckerAgent promotionCheckerAgent,
    ISuggestionComposerAgent suggestionComposerAgent) : ICartService
{
    public async Task<CartGetDTO> GetCurrentCartAsync()
    {
        var cartItems = await cartItemRepository.GetAllWithProductsAsync();
        var promotions = await promotionRepository.GetAllAsync();

        return MapToCartGetDTO(cartItems, promotions);
    }

    public async Task<CartGetDTO> AddItemAsync(CartItemCreateDTO cartItem)
    {
        ValidateQuantity(cartItem.Quantity);

        await productRepository.GetByIdAsync(cartItem.ProductId);

        var existingCartItem = await cartItemRepository.GetByProductIdAsync(cartItem.ProductId);
        if (existingCartItem == null)
        {
            await cartItemRepository.AddAsync(new CartItem
            {
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity
            });
        }
        else
        {
            existingCartItem.Quantity += cartItem.Quantity;
            await cartItemRepository.UpdateAsync(existingCartItem);
        }

        return await GetCurrentCartAsync();
    }

    public async Task<CartGetDTO> UpdateItemAsync(int itemId, CartItemUpdateDTO cartItem)
    {
        ValidateQuantity(cartItem.Quantity);

        var entity = await cartItemRepository.GetByIdAsync(itemId);

        entity.Quantity = cartItem.Quantity;
        await cartItemRepository.UpdateAsync(entity);

        return await GetCurrentCartAsync();
    }

    public async Task<CartGetDTO> DeleteItemAsync(int itemId)
    {
        await cartItemRepository.DeleteAsync(itemId);

        return await GetCurrentCartAsync();
    }

    public async Task ClearCartAsync()
    {
        await cartItemRepository.ClearAsync();
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new Exception("Quantity must be greater than 0");
        }
    }

    private static CartGetDTO MapToCartGetDTO(List<CartItem> cartItems, List<Promotion> promotions)
    {
        var subtotal = cartItems.Sum(cartItem => cartItem.Quantity * cartItem.Product.Price);
        var appliedPromotions = CalculateAppliedPromotions(cartItems, promotions);
        var totalDiscount = Math.Min(appliedPromotions.Sum(promotion => promotion.Discount), subtotal);

        return new CartGetDTO
        {
            Items = cartItems.Select(MapToCartItemGetDTO).ToList(),
            Subtotal = subtotal,
            AppliedPromotions = appliedPromotions,
            TotalDiscount = totalDiscount,
            Total = subtotal - totalDiscount
        };
    }

    public async Task<AnalysisResponse> AnalyzeCartAsync()
    { 
        var cart = await cartItemRepository.GetAllWithProductsAsync();
        var categories=await categoryRepository.GetAllAsync();
        var cartJson = JsonSerializer.Serialize(cart.Select(c => new
        {
            c.ProductId,
            c.Product.Name,
            c.Product.Price,
            c.Quantity,
            LineTotal=c.Product.Price*c.Quantity,
            Categories = c.Product.Categories.Select(cat => new {CategoryId = cat.Id, CategoryName=cat.Name }).ToList()
        }));
        var categoryJson = JsonSerializer.Serialize(categories.Select(c => new
        {
            CategoryId=c.Id,
            CategoryName=c.Name
        }));

        var promotionAgent = promotionCheckerAgent.Build(cartJson);
        var suggestionAgent = suggestionComposerAgent.Build(cartJson, categoryJson);
        var workflow=new WorkflowBuilder(promotionAgent).AddEdge(promotionAgent,suggestionAgent).Build();

        var chatMessage = new List<ChatMessage>
        {
            new(ChatRole.User,"Analyze the cart and suggest improvements.")
        };
        var result= await InProcessExecution.RunStreamingAsync(workflow, chatMessage);

        await result.TrySendMessageAsync(new TurnToken(emitEvents: true));

        var jsonBuilder = new System.Text.StringBuilder();
        await foreach (var message in result.WatchStreamAsync())
        {
            if (message is AgentResponseUpdateEvent update && update.ExecutorId.StartsWith("SuggestionComposer"))
            {
                jsonBuilder.Append(update.Update.Text);
            }
            else if (message is WorkflowErrorEvent errorEvent)
            {
                throw new InvalidOperationException(errorEvent.Exception?.Message);
            }
        }

        var json = jsonBuilder.ToString();
        return JsonSerializer.Deserialize<AnalysisResponse>(json) ?? throw new InvalidOperationException("Failed to deserialize analysis response.");
    }
    private static CartItemGetDTO MapToCartItemGetDTO(CartItem cartItem)
    {
        return new CartItemGetDTO
        {
            Id = cartItem.Id,
            ProductId = cartItem.ProductId,
            ProductName = cartItem.Product.Name,
            Price = cartItem.Product.Price,
            Quantity = cartItem.Quantity,
            Subtotal = cartItem.Quantity * cartItem.Product.Price
        };
    }

    private static List<AppliedPromotionGetDTO> CalculateAppliedPromotions(List<CartItem> cartItems, List<Promotion> promotions)
    {
        var appliedPromotions = new List<AppliedPromotionGetDTO>();

        foreach (var promotion in promotions.Where(promotion => promotion.IsActive))
        {
            var discount = CalculatePromotionDiscount(cartItems, promotion);
            if (discount <= 0)
            {
                continue;
            }

            appliedPromotions.Add(new AppliedPromotionGetDTO
            {
                PromotionName = promotion.Name,
                Discount = discount
            });
        }

        return appliedPromotions;
    }

    private static decimal CalculatePromotionDiscount(List<CartItem> cartItems, Promotion promotion)
    {
        var scopedCartItems = GetScopedCartItems(cartItems, promotion).ToList();
        if (scopedCartItems.Count == 0)
        {
            return 0;
        }

        var scopedQuantity = scopedCartItems.Sum(cartItem => cartItem.Quantity);
        var scopedSubtotal = scopedCartItems.Sum(cartItem => cartItem.Quantity * cartItem.Product.Price);
        var thresholdValue = promotion.Type == PromotionType.Quantity
            ? scopedQuantity
            : scopedSubtotal;

        if (thresholdValue < promotion.Threshold)
        {
            return 0;
        }

        return promotion.Reward == PromotionReward.PercentDiscount
            ? CalculatePercentDiscount(scopedSubtotal, promotion.RewardValue)
            : CalculateFreeItemsDiscount(scopedCartItems, promotion);
    }

    private static IEnumerable<CartItem> GetScopedCartItems(List<CartItem> cartItems, Promotion promotion)
    {
        if (promotion.ProductId.HasValue)
        {
            return cartItems.Where(cartItem => cartItem.ProductId == promotion.ProductId.Value);
        }

        if (promotion.CategoryId.HasValue)
        {
            return cartItems.Where(cartItem =>
                cartItem.Product.Categories.Any(category => category.Id == promotion.CategoryId.Value));
        }

        return cartItems;
    }

    private static decimal CalculatePercentDiscount(decimal subtotal, int percent)
    {
        return subtotal * percent / 100;
    }

    private static decimal CalculateFreeItemsDiscount(List<CartItem> scopedCartItems, Promotion promotion)
    {
        var freeItemsCount = promotion.Type == PromotionType.Quantity && promotion.Threshold > 0
            ? (int)(scopedCartItems.Sum(cartItem => cartItem.Quantity) / promotion.Threshold) * promotion.RewardValue
            : promotion.RewardValue;

        if (freeItemsCount <= 0)
        {
            return 0;
        }

        var cheapestUnitPrice = scopedCartItems.Min(cartItem => cartItem.Product.Price);

        return cheapestUnitPrice * freeItemsCount;
    }

}
