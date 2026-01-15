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
    public sealed class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.ToTable("product_images");

            builder.HasKey(i => i.Id);

            builder.HasIndex(i => i.ProductId);
            builder.HasIndex(i => i.IsMain);

            builder.Property(i => i.Url)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(i => i.AltText)
                .HasMaxLength(300);

            builder.Property(i => i.DisplayOrder)
                .HasDefaultValue(0);

            builder.Property(i => i.IsMain)
                .HasDefaultValue(false);
        }
    }
}
