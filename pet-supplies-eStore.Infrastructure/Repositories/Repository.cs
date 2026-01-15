using Microsoft.EntityFrameworkCore;
using pet_supplies_eStore.Application.Common;
using pet_supplies_eStore.Application.Contracts.Persistence;
using pet_supplies_eStore.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly StoreDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(StoreDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _dbSet.FindAsync(new object[] { id }, ct);
        }

       

        public async Task AddAsync(T entity, CancellationToken ct = default)
        {
            await _dbSet.AddAsync(entity, ct);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task<PagedList<T>> GetPagedReponseAsync(int page, int size, CancellationToken ct = default)
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(ct);

            return new PagedList<T>(items, totalCount, page, size);
        }

    }


}
