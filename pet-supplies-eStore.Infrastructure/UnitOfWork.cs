using Microsoft.Extensions.DependencyInjection;
using pet_supplies_eStore.Application.Contracts.Persistence;
using pet_supplies_eStore.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;
        private readonly Dictionary<Type, object> _cache = new();

        public UnitOfWork(StoreDbContext dbContext, IServiceProvider serviceProvider)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        public IRepository<T> Repo<T>() where T : class
        {
            var type = typeof(T);
            if (_cache.TryGetValue(type, out var repo)) return (IRepository<T>)repo;

            var resolved = _serviceProvider.GetRequiredService<IRepository<T>>();
            _cache[type] = resolved!;
            return resolved;
        }
        // davamate es
        public TRepo Repository<TRepo>() where TRepo : class
           => _serviceProvider.GetRequiredService<TRepo>();
        // --------------------------- 

        public TRepo CustomRepo<TRepo>() where TRepo : class
            => _serviceProvider.GetRequiredService<TRepo>();

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => _dbContext.SaveChangesAsync(ct);

        public async ValueTask DisposeAsync()
        {
            await _dbContext.DisposeAsync();
            GC.SuppressFinalize(this);
        }
    }
}
