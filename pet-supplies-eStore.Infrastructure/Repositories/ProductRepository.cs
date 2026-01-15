using Microsoft.EntityFrameworkCore;
using pet_supplies_eStore.Application.Common;
using pet_supplies_eStore.Application.Contracts.Persistence;
using pet_supplies_eStore.Domain.Entities;
using pet_supplies_eStore.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Infrastructure.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(StoreDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<PagedList<Product>> GetByCategoryIdAsync(
    Guid categoryId,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default)
        {
            // 1. Build the base query (No database call yet)
            var query = _dbSet
                .AsNoTracking()
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .Include(p => p.Translations)
                .Where(p => p.CategoryId == categoryId);

            // 2. Execute Count (Database call #1)
            var totalCount = await query.CountAsync(ct);

            // 3. Execute Pagination (Database call #2)
            var items = await query
                .OrderByDescending(p => p.CreatedAt) // Ordering is required for Skip/Take
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            // 4. Return your PagedList model
            return new PagedList<Product>(items, totalCount, pageNumber, pageSize);
        }

        public async Task<PagedList<Product>> GetByCategorySlugAsync(string slug,int pageNumber, int pageSize, CancellationToken ct = default)
        {
            var lowerSlug = slug.ToLowerInvariant();

            // 1. Build the base query (No database call yet)
            var query = _dbSet
                .AsNoTracking()
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .Include(p => p.Translations)
                .Where(p => p.Category.Slug == lowerSlug);

            // 2. Execute Count (Database call #1)
            var totalCount = await query.CountAsync(ct);

            // 3. Execute Pagination (Database call #2)
            var items = await query
                .OrderByDescending(p => p.CreatedAt) // Ordering is required for Skip/Take
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            // 4. Return your PagedList model
            return new PagedList<Product>(items, totalCount, pageNumber, pageSize);
        }

        public async Task<IReadOnlyList<Product>> GetLatestAsync(int count, CancellationToken ct = default)
        {
            return await _dbSet
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .Include(p => p.Translations)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync(ct);
        }

        public async Task<PagedList<Product>> GetDiscountedAsync(int pageNumber, int pageSize, CancellationToken ct = default)
        {
            // 1. Build the base query (No database call yet)
            var query = _dbSet
                .AsNoTracking()
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .Include(p => p.Translations)
                .Where(p => p.Variants.Any(v =>
                    v.IsActive &&
                    v.OldPrice != null &&
                    v.OldPrice > v.Price));

            // 2. Execute Count (Database call #1)
            var totalCount = await query.CountAsync(ct);

            // 3. Execute Pagination (Database call #2)
            var items = await query
                .OrderByDescending(p => p.CreatedAt) // Ordering is required for Skip/Take
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            // 4. Return your PagedList model
            return new PagedList<Product>(items, totalCount, pageNumber, pageSize);
            
        }

        public async Task<bool> IsSlugUniqueAsync(string slug, CancellationToken ct = default)
        {
            return !await _dbSet.AnyAsync(p => p.Slug == slug, ct);
        }

        public async Task<bool> IsCodeUniqueAsync(string code, CancellationToken ct = default)
        {
            return !await _dbSet.AnyAsync(p => p.ProductCode == code, ct);
        }

        public async Task<PagedList<Product>> GetByBrandIdAsync(
            Guid brandId,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default)
        {
            var query = _dbSet.AsQueryable();

            query = query
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .Include(p => p.Translations)
                .Where(p => p.BrandId == brandId);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedList<Product>(items, totalCount, pageNumber, pageSize);
        }
    }
}
