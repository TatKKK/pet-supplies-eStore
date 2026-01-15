using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using pet_supplies_eStore.Domain.Common.Interfaces;
using pet_supplies_eStore.Domain.Entities;
using pet_supplies_eStore.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Infrastructure.Persistence.Context
{
    public class StoreDbContext
        : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options) { }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly);

            // Global soft-delete filter for all ISoftDeletable entities
            foreach (var (entityType, filter) in builder.Model.GetEntityTypes()
                         .Where(entityType => typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
                         .Select(entityType =>
                         {
                             var parameter = Expression.Parameter(entityType.ClrType, "e");
                             var isDeletedProp = Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted));
                             var filter = Expression.Lambda(
                                 Expression.Equal(isDeletedProp, Expression.Constant(false)),
                                 parameter);
                             return (entityType, filter);
                         }))
            {
                builder.Entity(entityType.ClrType).HasQueryFilter(filter);
            }

            // Global configuration for IAuditable.CreatedAt
            foreach (var entityType in builder.Model.GetEntityTypes()
                         .Where(entityType => typeof(IAuditable).IsAssignableFrom(entityType.ClrType)))
            {
                // CreatedAt is required for all auditable entities
                builder.Entity(entityType.ClrType)
                    .Property<DateTime>(nameof(IAuditable.CreatedAt))
                    .IsRequired();
            }
        }
    }

}
