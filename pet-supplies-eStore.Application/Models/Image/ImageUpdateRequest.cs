using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Image
{
    public class ImageUpdateRequest
    {
        public string Url { get; set; } = null!;
        public int SortOrder { get; set; }
        public string? Alt { get; set; }
    }
}
