using pet_supplies_eStore.Application.Models.Enums;
using System;

namespace pet_supplies_eStore.Application.Models.Product
{
    public sealed class ProductListItemDto
    {
        public Guid Id { get; init; }
        public Guid BrandId {  get; init; }
        public string? BrandName { get; init; }
        public string Name { get; init; } = default!;
        public string Slug { get; init; } = default!;
        public string CategoryName { get; init; } = default!;

        // Unified Localized Property
        public LocalizedEnumDto Species { get; init; } = default!;

        public decimal PriceFrom { get; init; }
        public decimal? PriceOldFrom { get; init; }
        public bool HasDiscount { get; init; }
        public string? ThumbnailUrl { get; init; }

    }
}
