using SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartShoppingAssistantLigaAc.BusinessLogic.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryGetDTO>> GetAllAsync(string? name);
    Task<CategoryGetDTO> GetByIdAsync(int id);
    Task<CategoryGetDTO> CreateAsync(CategoryCreateDTO category);
    Task<CategoryGetDTO> UpdateAsync(int id, CategoryUpdateDTO category );
    Task DeleteAsync(int id);
}
