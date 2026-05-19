namespace SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;

public class ProductGetDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public decimal Price { get; set; }
    public ICollection<ProductCategoryGetDTO> Categories { get; set; } = new List<ProductCategoryGetDTO>();
}