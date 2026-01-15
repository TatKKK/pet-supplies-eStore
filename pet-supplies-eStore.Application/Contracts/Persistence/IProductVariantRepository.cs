using pet_supplies_eStore.Application.Common;
using pet_supplies_eStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Contracts.Persistence
{
    public interface IProductVariantRepository : IRepository<ProductVariant>
    {
        Task<ProductVariant?> GetBySkuAsync(string sku, CancellationToken ct = default);

        Task<PagedList<ProductVariant>> GetLowStockAsync(int threshold, int page, int size, CancellationToken ct = default);

        Task<bool> SkuExistsAsync(string sku, CancellationToken ct = default);
    }
}
