using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartShoppingAssistantLigaAc.DataAccess.Entities;
using SmartShoppingAssistantLigaAc.DataAccess.Entities.Enums;

namespace SmartShoppingAssistantLigaAc.DataAccess.Configurations;

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("Promotions");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);

        builder.Property(p => p.Type).IsRequired();

        builder.Property(p => p.Threshold).IsRequired().HasPrecision(10, 2);

        builder.Property(p => p.Reward).IsRequired();

        builder.Property(p => p.RewardValue).IsRequired();

        builder.HasOne(p => p.Product)
            .WithMany(p => p.Promotions)
            .HasForeignKey(p => p.ProductId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(p => p.Category)
            .WithMany(p => p.Promotions)
            .HasForeignKey(p => p.CategoryId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasData(
            new Promotion
            {
                Id = 1,
                Name = "Buy 5 Get 1 Free Spaghetti",
                Type = PromotionType.Quantity,
                Threshold = 5,
                Reward = PromotionReward.FreeItems,
                RewardValue = 1,
                ProductId = 1,
                CategoryId = null,
                IsActive = true
            },
            new Promotion
            {
                Id = 2,
                Name = "Buy 5 Get 1 Free on all Dairy",
                Type = PromotionType.Quantity,
                Threshold = 5,
                Reward = PromotionReward.FreeItems,
                RewardValue = 1,
                ProductId = null,
                CategoryId = 2,
                IsActive = true
            },
            new Promotion
            {
                Id = 3,
                Name = "10% off orders over 20 EUR",
                Type = PromotionType.CartTotal,
                Threshold = 20,
                Reward = PromotionReward.PercentDiscount,
                RewardValue = 10,
                ProductId = null,
                CategoryId = null,
                IsActive = true
            },
            new Promotion
            {
                Id = 4,
                Name = "15% off fruits over 10 EUR",
                Type = PromotionType.CartTotal,
                Threshold = 10,
                Reward = PromotionReward.PercentDiscount,
                RewardValue = 15,
                ProductId = null,
                CategoryId = 3,
                IsActive = true
            });
    }
}