using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Identity
{
    public class RoleAssignRequest
    {
        public Guid UserId { get; set; }
        public string RoleName { get; set; } = default!;
    }
}
