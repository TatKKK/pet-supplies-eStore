using pet_supplies_eStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Contracts.Persistence
{
    public interface IBrandRepository : IRepository<Brand>
    {
        Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);

        Task<IReadOnlyList<Brand>> GetAllActiveAsync(CancellationToken ct = default);
    }
}
