using pet_supplies_eStore.Application.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Contracts.Identity
{
    public interface IUserService
    {
        Task<UserDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken ct = default);
        Task UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}
