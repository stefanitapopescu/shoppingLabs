using SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;
using SmartShoppingAssistantLigaAc.BusinessLogic.Services.Interfaces;
using SmartShoppingAssistantLigaAc.DataAccess.Entities;
using SmartShoppingAssistantLigaAc.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartShoppingAssistantLigaAc.BusinessLogic.Services;

public class CategoryService(IRepository<Category> categoryRepository) : ICategoryService
{
    public async Task<List<CategoryGetDTO>> GetAllAsync(string? name)
    {
        var categories = await categoryRepository.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(name))
        {
            categories = categories
                .Where(category => category .Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return categories.Select(MapToGetDTO).ToList();
    }

    public async Task<CategoryGetDTO> GetByIdAsync(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id);

        return MapToGetDTO(category);
    }

    public async Task<CategoryGetDTO> CreateAsync(CategoryCreateDTO category)
    {
        var entity = new Category
        {
            Name = category.Name,
            Description = category.Description
        };

        var createdCategory = await categoryRepository.AddAsync(entity);

        return MapToGetDTO(createdCategory);
    }

    public async Task<CategoryGetDTO> UpdateAsync(int id, CategoryUpdateDTO category)
    {
        var entity = await categoryRepository.GetByIdAsync(id);

        entity.Name = category.Name;
        entity.Description = category.Description;

        var updatedCategory = await categoryRepository.UpdateAsync(entity);

        return MapToGetDTO(updatedCategory);
    }

    public async Task DeleteAsync(int id)
    {
        await categoryRepository.DeleteAsync(id);
    }

    private static CategoryGetDTO MapToGetDTO(Category category)
    {
        return new CategoryGetDTO
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };
    }
}
