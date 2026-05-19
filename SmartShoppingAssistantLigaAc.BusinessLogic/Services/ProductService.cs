using SmartShoppingAssistantLigaAc.BusinessLogic.DTOs;
using SmartShoppingAssistantLigaAc.BusinessLogic.Services.Interfaces;
using SmartShoppingAssistantLigaAc.DataAccess.Entities;
using SmartShoppingAssistantLigaAc.DataAccess.Repositories;

namespace SmartShoppingAssistantLigaAc.BusinessLogic.Services;

public class ProductService(IProductRepository productRepository, IRepository<Category> categoryRepository) : IProductService
{
    public async Task<List<ProductGetDTO>> GetAllAsync(string? name, decimal? minPrice, decimal? maxPrice, int? categoryId)
    {
        var products = await productRepository.GetAllWithCategoriesAsync();

        if (!string.IsNullOrWhiteSpace(name))
        {
            products = products
                .Where(product => product.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (minPrice.HasValue)
        {
            products = products
                .Where(product => product.Price >= minPrice.Value)
                .ToList();
        }

        if (maxPrice.HasValue)
        {
            products = products
                .Where(product => product.Price <= maxPrice.Value)
                .ToList();
        }

        if (categoryId.HasValue)
        {
            products = products
                .Where(product => product.Categories.Any(category => category.Id == categoryId.Value))
                .ToList();
        }

        return products.Select(MapToGetDTO).ToList();
    }

    public async Task<ProductGetDTO> GetByIdAsync(int id)
    {
        var product = await productRepository.GetByIdWithCategoriesAsync(id);

        return MapToGetDTO(product);
    }

    public async Task<ProductGetDTO> CreateAsync(ProductCreateDTO product)
    {
        var categories = new List<Category>();
        for (int i = 0; i < product.CategoryIds.Count; i++)
        {
            var category = await categoryRepository.GetByIdAsync(product.CategoryIds.ElementAt(i));
            categories.Add(category);
        }

        var entity = new Product
        {
            Name = product.Name,
            Description = product.Description,
            ImageUrl = product.ImageUrl,
            Price = product.Price,
            Categories = categories
        };

        var createdProduct = await productRepository.AddAsync(entity);

        return MapToGetDTO(createdProduct);
    }

    public async Task<ProductGetDTO> UpdateAsync(int id, ProductUpdateDTO product)
    {
        var entity = await productRepository.GetByIdWithCategoriesAsync(id);

        var existingCategoryIds = entity.Categories
            .Select(category => category.Id)
            .ToHashSet();

        var requestedCategoryIds = product.CategoryIds.ToHashSet();

        var categoryIdsToRemove = existingCategoryIds
            .Except(requestedCategoryIds)
            .ToHashSet();

        var categoryIdsToAdd = requestedCategoryIds
            .Except(existingCategoryIds)
            .ToHashSet();

        foreach (var category in entity.Categories.Where(category => categoryIdsToRemove.Contains(category.Id)).ToList())
        {
            entity.Categories.Remove(category);
        }

        foreach (var categoryId in categoryIdsToAdd)
        {
            var category = await categoryRepository.GetByIdAsync(categoryId);
            entity.Categories.Add(category);
        }

        entity.Name = product.Name;
        entity.Description = product.Description;
        entity.ImageUrl = product.ImageUrl;
        entity.Price = product.Price;

        var updatedProduct = await productRepository.UpdateAsync(entity);

        return MapToGetDTO(updatedProduct);
    }

    public async Task DeleteAsync(int id)
    {
        await productRepository.DeleteAsync(id);
    }

    public async Task<List<ProductGetDTO>> SearchAsync(string query)
    {
        var products = await productRepository.SearchAsync(query);

        return products.Select(MapToGetDTO).ToList();
    }

    public async Task<List<ProductGetDTO>> GetByCategoryAsync(int categoryId)
    {
        var products = await productRepository.GetByCategoryAsync(categoryId);

        return products.Select(MapToGetDTO).ToList();
    }

    private static ProductGetDTO MapToGetDTO(Product product)
    {
        return new ProductGetDTO
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            ImageUrl = product.ImageUrl,
            Price = product.Price,
            Categories = product.Categories
                .Select(category => new ProductCategoryGetDTO
                {
                    Id = category.Id,
                    Name = category.Name
                })
                .ToList()
        };
    }
}