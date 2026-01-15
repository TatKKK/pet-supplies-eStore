using pet_supplies_eStore.Application.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Contracts.Identity
{
    public interface IRoleService
    {
        Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken ct = default);
        Task<RoleDto?> GetByIdAsync(Guid id, CancellationToken ct = default);

        Task<RoleDto> CreateAsync(RoleCreateRequest request, CancellationToken ct = default);
        Task<RoleDto> UpdateAsync(Guid id, RoleUpdateRequest request, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default); // soft delete

        Task AssignToUserAsync(RoleAssignRequest request, CancellationToken ct = default);
        Task RemoveFromUserAsync(RoleAssignRequest request, CancellationToken ct = default);
    }
}
