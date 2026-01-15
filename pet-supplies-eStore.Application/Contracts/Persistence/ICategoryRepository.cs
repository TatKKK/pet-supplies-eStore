using pet_supplies_eStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Contracts.Persistence
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<IReadOnlyList<Category>> GetRootCategoriesAsync(CancellationToken ct = default);

        Task<IReadOnlyList<Category>> GetChildrenAsync(Guid parentId, CancellationToken ct = default);

        Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default);

        Task<IReadOnlyList<Category>> GetAllFlatAsync(CancellationToken ct = default);
    }
}
