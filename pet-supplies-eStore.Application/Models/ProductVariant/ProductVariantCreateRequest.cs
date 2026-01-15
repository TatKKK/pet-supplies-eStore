using pet_supplies_eStore.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.ProductVariant
{
    public sealed class ProductVariantCreateRequest
    {
        public decimal Price { get; init; }
        public decimal? OldPrice { get; init; }
        public int StockQuantity { get; init; }
        public decimal? WeightGrams { get; init; }
        public string? PackSizeLabel { get; init; }
        public string? Flavor { get; init; }

        public LifeStage? LifeStage { get; init; }
        public BreedSize? BreedSize { get; init; }
        public string? Sku { get; init; }

    }
}
