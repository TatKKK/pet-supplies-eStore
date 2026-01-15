using pet_supplies_eStore.Application.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Contracts.Identity
{
    public interface IIdentityService
    {
        Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
        Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken ct = default);
        Task LogoutAsync(CancellationToken ct = default);
        Task<bool> IsInRoleAsync(Guid userId, string role, CancellationToken ct = default);
    }
}
