using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using pet_supplies_eStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Infrastructure.Persistence.Configurations
{
    public sealed class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.ToTable("product_variants");

            builder.HasKey(v => v.Id);

            builder.HasIndex(v => v.ProductId);
            builder.HasIndex(v => v.Price);

            builder.Property(v => v.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(v => v.OldPrice)
                .HasColumnType("decimal(18,2)");

            builder.Property(v => v.WeightGrams)
                .HasColumnType("decimal(18,2)");

            builder.Property(v => v.PackSizeLabel)
                .HasMaxLength(100);

            builder.Property(v => v.Flavor)
                .HasMaxLength(150);

            builder.Property(v => v.LifeStage)
                 .HasConversion<string>()   // stores "Puppy", "Adult", etc.
                 .HasMaxLength(50);

            builder.Property(v => v.BreedSize)
                .HasConversion<string>()   // stores "Small", "Medium", etc.
                .HasMaxLength(50);

            builder.Property(v => v.Sku)
                .HasMaxLength(100);

            builder.Property(v => v.IsActive)
                .HasDefaultValue(true);

            builder.Property(v => v.StockQuantity)
                .IsRequired();
        }
    }
}
