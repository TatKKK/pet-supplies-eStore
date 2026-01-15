using Microsoft.EntityFrameworkCore;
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
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(StoreDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IReadOnlyList<Category>> GetRootCategoriesAsync(CancellationToken ct = default)
        {
            return await _dbSet
                .Include(c => c.Translations)
                .Where(c => c.ParentId == null)
                .OrderBy(c => c.DisplayOrder)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Category>> GetChildrenAsync(Guid parentId, CancellationToken ct = default)
        {
            return await _dbSet
                .Include(c => c.Translations)
                .Where(c => c.ParentId == parentId)
                .OrderBy(c => c.DisplayOrder)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(slug))
                return null;

            return await _dbSet
                .Include(c => c.Translations)
                .Include(c => c.Children)
                .ThenInclude(child => child.Translations)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Slug == slug, ct);
        }

        public async Task<IReadOnlyList<Category>> GetAllFlatAsync(CancellationToken ct = default)
        {
            return await _dbSet
                .Include(c => c.Translations)
                .AsNoTracking()
                .ToListAsync(ct);
        }
    }
}
