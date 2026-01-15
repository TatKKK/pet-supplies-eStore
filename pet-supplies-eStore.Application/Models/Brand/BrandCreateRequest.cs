using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Brand
{
    public class BrandCreateRequest
    {
        public string Name { get; set; } = null!;
        public string Country { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
