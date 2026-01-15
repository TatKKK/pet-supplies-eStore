using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Image
{
    public sealed class ProductImageDto
    {
        public Guid Id { get; init; }
        public string Url { get; init; } = default!;
        public string? AltText { get; init; }
        public int DisplayOrder { get; init; }
        public bool IsMain { get; init; }
    }
}
