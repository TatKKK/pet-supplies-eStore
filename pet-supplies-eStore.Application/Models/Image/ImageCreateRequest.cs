using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Image
{
    public class ImageCreateRequest
    {
        public Guid? ProductId { get; set; }
        public string Url { get; init; } = default!;
        public string? AltText { get; init; }
        public int DisplayOrder { get; init; }

        public bool IsMain { get; init; }
    }
}
