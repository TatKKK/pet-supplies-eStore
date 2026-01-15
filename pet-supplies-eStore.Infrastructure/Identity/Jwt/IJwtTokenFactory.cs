using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Infrastructure.Identity.Jwt
{
    public interface IJwtTokenFactory
    {
        Task<string> CreateTokenAsync(ApplicationUser user, CancellationToken ct = default);
    }
}
