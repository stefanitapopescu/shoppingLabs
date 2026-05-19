using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartShoppingAssistantLigaAc.DataAccess.Entities;

namespace SmartShoppingAssistantLigaAc.DataAccess.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        builder.Property(p => p.Price)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(p => p.ImageUrl)
            .HasMaxLength(500);

        builder.HasData(
            new Product
            {
                Id = 1,
                Name = "Spaghetti",
                Description = "Classic Italian spaghetti, 500g",
                Price = 1.49m,
                ImageUrl = "/images/spaghetti.jpg"
            },
            new Product
            {
                Id = 2,
                Name = "Parmesan Cheese",
                Description = "Aged parmesan, 200g block",
                Price = 4.79m,
                ImageUrl = "/images/parmesan.jpg"
            },
            new Product
            {
                Id = 3,
                Name = "Rice",
                Description = "Long grain rice, 1kg",
                Price = 2.19m,
                ImageUrl = "/images/rice.jpg"
            },
            new Product
            {
                Id = 4,
                Name = "Milk",
                Description = "Fresh whole milk, 1L",
                Price = 1.29m,
                ImageUrl = "/images/milk.jpg"
            },
            new Product
            {
                Id = 5,
                Name = "Yogurt",
                Description = "Natural yogurt, 400g",
                Price = 1.59m,
                ImageUrl = "/images/yogurt.jpg"
            },
            new Product
            {
                Id = 6,
                Name = "Apples",
                Description = "Fresh red apples, 1kg",
                Price = 2.49m,
                ImageUrl = "/images/apples.jpg"
            });
    }
}