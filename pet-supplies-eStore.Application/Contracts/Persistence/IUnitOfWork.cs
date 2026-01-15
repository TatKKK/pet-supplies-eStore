using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Contracts.Persistence
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        // Access generic features
        IRepository<T> Repo<T>() where T : class;

        // Access specific features (e.g., _uow.Repository<IProductRepository>().GetDiscountedAsync())
        TRepo Repository<TRepo>() where TRepo : class;
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
