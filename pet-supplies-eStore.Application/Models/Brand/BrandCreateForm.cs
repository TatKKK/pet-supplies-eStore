using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Brand
{
    public sealed class BrandCreateForm
    {
        public string Name { get; set; } = default!;
        public string? Country { get; set; }
        public string? Website { get; set; }

        public IFormFile? Image { get; set; }
    }

}
