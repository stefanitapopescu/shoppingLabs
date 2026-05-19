using SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;

namespace SmartShoppingAssistantLigaAc.BusinessLogic.Services.Interfaces;

public interface IProductService
{
    Task<List<ProductGetDTO>> GetAllAsync(string? name, decimal? minPrice, decimal? maxPrice, int? categoryId);
    Task<ProductGetDTO> GetByIdAsync(int id);
    Task<ProductGetDTO> CreateAsync(ProductCreateDTO product);
    Task<ProductGetDTO> UpdateAsync(int id, ProductUpdateDTO product);
    Task DeleteAsync(int id);
    Task<List<ProductGetDTO>> SearchAsync(string query);
    Task<List<ProductGetDTO>> GetByCategoryAsync(int categoryId);
}