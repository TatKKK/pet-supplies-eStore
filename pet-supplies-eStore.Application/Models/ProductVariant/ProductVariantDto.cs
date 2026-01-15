using pet_supplies_eStore.Application.Models.Enums;
using pet_supplies_eStore.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.ProductVariant
{
    public sealed class ProductVariantDto
    {
        public Guid Id { get; init; }

        public decimal? WeightGrams { get; init; }
        public string? Flavor { get; init; }
        public string? PackSizeLabel { get; init; }
        public LocalizedEnumDto LifeStage { get; init; } = default!;
        public LocalizedEnumDto BreedSize { get; init; } = default!;

        public string? Sku { get; init; }
        public string? Barcode { get; init; }
        public decimal Price { get; init; }
        public decimal? OldPrice { get; init; }
        public int StockQuantity { get; init; }

        public bool IsActive { get; init; }
    }
   
}
