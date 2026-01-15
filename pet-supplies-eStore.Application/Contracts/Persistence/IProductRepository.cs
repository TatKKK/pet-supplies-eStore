using pet_supplies_eStore.Application.Common;
using pet_supplies_eStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Contracts.Persistence
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<PagedList<Product>> GetByCategoryIdAsync(Guid categoryId, int pageNumber, int pageSize, CancellationToken ct = default);
        Task<PagedList<Product>> GetByCategorySlugAsync(string slug,int pageNumber, int pageSize, CancellationToken ct = default);
        Task<PagedList<Product>> GetByBrandIdAsync(Guid brandId, int pageNumber, int pageSize, CancellationToken ct = default);
        Task<IReadOnlyList<Product>> GetLatestAsync(int count, CancellationToken ct = default);
        Task<PagedList<Product>> GetDiscountedAsync(int pageNumber, int pageSize,CancellationToken ct = default);
        Task<bool> IsSlugUniqueAsync(string slug, CancellationToken ct = default);
        Task<bool> IsCodeUniqueAsync(string code, CancellationToken ct = default);
    }
}
