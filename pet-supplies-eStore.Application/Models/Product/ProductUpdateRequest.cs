using pet_supplies_eStore.Application.Models.Enums;
using pet_supplies_eStore.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Product
{
    public sealed class ProductUpdateRequest
    {
        public Guid CategoryId { get; init; }
        public Guid BrandId { get; init; }
        public TargetSpecies TargetSpecies { get; init; }
        public bool IsActive { get; init; }
        public string? ProductCode { get; init; }
        public string? Slug { get; init; }

        public ProductTranslationsPatch Translations { get; init; } = new();
    }

    public sealed class ProductTranslationsPatch
    {
        public ProductTextPatch? En { get; init; }
        public ProductTextPatch? Ka { get; init; }
    }

    public sealed class ProductTextPatch
    {
        public string? Name { get; init; }
        public string? ShortDescription { get; init; }
        public string? Description { get; init; }
    }
}
