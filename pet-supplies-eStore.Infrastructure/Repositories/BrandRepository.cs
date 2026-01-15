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
    public class BrandRepository : Repository<Brand>, IBrandRepository
    {
        public BrandRepository(StoreDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            var normalizedName = name.Trim().ToLower();

            return await _dbSet
                .AnyAsync(b => b.Name.ToLower() == normalizedName, ct);
        }

        public async Task<IReadOnlyList<Brand>> GetAllActiveAsync(CancellationToken ct = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(b => b.IsActive)
                .OrderBy(b => b.Name)
                .ToListAsync(ct);
        }
    }
}
