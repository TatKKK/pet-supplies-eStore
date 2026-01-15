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
    public class ProductVariantRepository : Repository<ProductVariant>, IProductVariantRepository
    {
        public ProductVariantRepository(StoreDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<ProductVariant?> GetBySkuAsync(string sku, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(sku))
                return null;

            var normalizedSku = sku.Trim();

            return await _dbSet
                .Include(v => v.Product)
                .ThenInclude(p => p.Translations)
                .Include(v => v.Product)
                .ThenInclude(p => p.Brand)
                .FirstOrDefaultAsync(v => v.Sku == normalizedSku, ct);
        }

        public async Task<PagedList<ProductVariant>> GetLowStockAsync(
            int threshold,
            int page,
            int size,
            CancellationToken ct = default)
        {
            var query = _dbSet.AsQueryable();

            query = query.Where(v => v.StockQuantity <= threshold);

            query = query
                .Include(v => v.Product)
                .ThenInclude(p => p.Translations)
                .Include(v => v.Product)
                .ThenInclude(p => p.Brand);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(v => v.StockQuantity)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(ct);

            return new PagedList<ProductVariant>(items, totalCount, page, size);
        }

        public async Task<bool> SkuExistsAsync(string sku, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(sku))
                return false;

            var normalizedSku = sku.Trim();

            return await _dbSet.AnyAsync(v => v.Sku == normalizedSku, ct);
        }
    }
}
    