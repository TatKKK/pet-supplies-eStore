using pet_supplies_eStore.Application.Models.Enums;
using pet_supplies_eStore.Application.Models.ProductVariant;
using pet_supplies_eStore.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Product
{
    public sealed class ProductDetailsDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = default!;
        public string Slug { get; init; } = default!;

        public Guid BrandId { get; init; }
        public string BrandName { get; init; } = default!;

        public Guid CategoryId { get; init; }
        public string CategoryName { get; init; } = default!;

        public TargetSpecies TargetSpecies { get; init; }
        public string PetTypeLabel { get; init; } = default!;

        public string? ShortDescription { get; init; }
        public string? Description { get; init; }
        public string? ProductCode { get; init; }

        public string? ThumbnailUrl { get; init; }
        public IReadOnlyList<string> ImageUrls { get; init; } = Array.Empty<string>();

        public decimal PriceFrom { get; init; }
        public decimal? PriceOldFrom { get; init; }
        public bool HasDiscount { get; init; }

        public IReadOnlyList<ProductVariantDto> Variants { get; init; } = Array.Empty<ProductVariantDto>();
    }
}
