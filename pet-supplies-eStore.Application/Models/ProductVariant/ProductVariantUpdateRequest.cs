using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.ProductVariant
{
    public class ProductVariantUpdateRequest
    {
        public Guid ProductId { get; set; }
        public decimal Price { get; init; }
        public decimal? OldPrice { get; init; }
        public int StockQuantity { get; init; }
        public decimal? WeightGrams { get; init; }
        public string? PackSizeLabel { get; init; }
        public string? Flavor { get; init; }
        public string? LifeStage { get; init; }
        public string? BreedSize { get; init; }

    }
}
