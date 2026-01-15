using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Identity
{
    public class RegisterRequest
    {
        public string Email { get; set; } = default!;

        public string Password { get; set; } = default!;

        public string? FullName { get; set; }

        public string? Role { get; set; }  // default to Customer in service if null
    }
}
