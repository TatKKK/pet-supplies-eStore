using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Identity
{
    public class UpdateUserRequest
    {
        public string Email { get; set; } = default!;
        public string? FullName { get; set; }
    }
}
