using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartShoppingAssistantLigaAc.DataAccess.Entities;

namespace SmartShoppingAssistantLigaAc.DataAccess.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Category");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Description).HasMaxLength(500);

        builder.HasMany(c => c.Products)
            .WithMany(p => p.Categories)
            .UsingEntity(
                "ProductCategories",
                joinEntity =>
                {
                    joinEntity.HasData(
                        new { CategoriesId = 1, ProductsId = 1 },
                        new { CategoriesId = 1, ProductsId = 3 },
                        new { CategoriesId = 2, ProductsId = 2 },
                        new { CategoriesId = 2, ProductsId = 4 },
                        new { CategoriesId = 2, ProductsId = 5 },
                        new { CategoriesId = 3, ProductsId = 6 });
                });

        builder.HasData(
            new Category
            {
                Id = 1,
                Name = "Pasta & Grains",
                Description = "Dried pasta, rice, and grain products"
            },
            new Category
            {
                Id = 2,
                Name = "Dairy",
                Description = "Milk, cheese, yogurt"
            },
            new Category
            {
                Id = 3,
                Name = "Fruits",
                Description = "Fresh fruit products"
            });
    }
}