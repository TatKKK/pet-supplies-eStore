using Microsoft.EntityFrameworkCore;
using pet_supplies_eStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Infrastructure.Persisstence.Configurations
{
    public sealed class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Brand> builder)
        {
            builder.ToTable("brands");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasIndex(b => b.Name)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0"); // prevents conflict if brand is archived then recreated

            builder.Property(b => b.Country)
                .HasMaxLength(100);

            builder.Property(b => b.Website)
                .HasMaxLength(300);

            builder.Property(b => b.ImageUrl)
                .HasMaxLength(1000);

            builder.HasMany(b => b.Products)
                .WithOne(p => p.Brand)
                .HasForeignKey(p => p.BrandId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
