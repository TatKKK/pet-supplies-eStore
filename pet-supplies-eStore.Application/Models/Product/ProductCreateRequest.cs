using pet_supplies_eStore.Application.Models.Enums;
using pet_supplies_eStore.Application.Models.Image;
using pet_supplies_eStore.Application.Models.ProductVariant;
using pet_supplies_eStore.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Product
{
    public sealed class ProductCreateRequest
    {
        public Guid BrandId { get; init; }
        public Guid CategoryId { get; init; }
        public TargetSpecies TargetSpecies { get; init; }
        public ProductTranslationsRequest Translations { get; init; } = new();

        public List<ProductVariantCreateRequest> Variants { get; init; } = new();
        public List<ImageCreateRequest> Images { get; init; } = new();
    }

    public sealed class ProductTranslationsRequest
    {
        public ProductTextRequest En { get; init; } = new();
        public ProductTextRequest Ka { get; init; } = new();
    }

    public sealed class ProductTextRequest
    {
        public string Name { get; init; } = default!;
        public string? ShortDescription { get; init; }
        public string? Description { get; init; }
    }
}
