using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Brand
{
    public class BrandUpdateRequest
    {
        public string Name { get; set; } = null!;
        public string? Country { get; set; }
        public string? Website { get; set; }
    }
}
