namespace SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;

public class CartGetDTO
{
    public List<CartItemGetDTO> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public List<AppliedPromotionGetDTO> AppliedPromotions { get; set; } = new();
    public decimal TotalDiscount { get; set; }
    public decimal Total { get; set; }
}
