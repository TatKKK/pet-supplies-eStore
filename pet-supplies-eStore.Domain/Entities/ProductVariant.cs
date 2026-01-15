using pet_supplies_eStore.Domain.Common.Enums;
using pet_supplies_eStore.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Domain.Entities
{
    /// <summary>
    /// Represents a concrete sellable unit of a product
    /// (e.g. "Cat food, lamb, 2kg retail pack").
    /// </summary>
    public class ProductVariant : ISoftDeletable, IAuditable
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = default!;

        /// <summary>
        /// Weight in grams used for pricing, logistics and shipping.
        /// </summary>
        public decimal? WeightGrams { get; set; }

        /// <summary>
        /// Human-readable label for pack size, e.g. "2 kg", "6 x 400 g".
        /// </summary>
        public string? PackSizeLabel { get; set; }

        public string? Flavor { get; set; }          // "Chicken & Rice"
        public LifeStage? LifeStage { get; set; }    // "Puppy" - "Kitten" - "young", "Adult", "Senior"
        public BreedSize? BreedSize { get; set; }    // "Small", "Medium", "Large"

        public string? Color { get; set; }  
        public string? SizeText { get; set; }   // e.g., "XL", "Neck 30-40cm"
        public string? Material { get; set; }   // e.g., "Leather", "Nylon"

        /// <summary>
        /// Internal SKU used for inventory and integrations.
        /// </summary>
        public string? Sku { get; set; }

        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }     // for discount display
        public int StockQuantity { get; set; }

        /// <summary>
        /// Indicates whether this variant is available for sale
        /// (ignores the parent Product's IsActive flag).
        /// </summary>
        public bool IsActive { get; set; } = true;

        public ProductVariant() { }
        public ProductVariant(
            Guid productId,
            decimal price,
            int stockQuantity,
            decimal? weightGrams = null,
            string? packSizeLabel = null,
            string? flavor = null,
            LifeStage? lifeStage = null,
            BreedSize? breedSize = null,
            string? sku = null)
        {
            if (productId == Guid.Empty)
                throw new ArgumentException("ProductId cannot be empty.", nameof(productId));
            if (price < 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
            if (stockQuantity < 0)
                throw new ArgumentOutOfRangeException(nameof(stockQuantity), "Stock quantity cannot be negative.");

            Id = Guid.NewGuid();
            ProductId = productId;
            Price = price;
            StockQuantity = stockQuantity;
            WeightGrams = weightGrams;
            PackSizeLabel = packSizeLabel;
            Flavor = flavor;
            LifeStage = lifeStage;
            BreedSize = breedSize;
            Sku = sku;
            IsActive = stockQuantity > 0;
        }

        /// <summary>
        /// Changes the current price and optionally updates OldPrice
        /// so discounts can be displayed on the storefront.
        /// </summary>
        public void ChangePrice(decimal price, decimal? oldPrice = null)
        {
            if (price < 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

            OldPrice = oldPrice ?? (Price != price ? Price : OldPrice);
            Price = price;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Sets the stock quantity for this variant.
        /// Does not automatically update the parent Product's active state;
        /// that is handled by the Product aggregate.
        /// </summary>
        public void ChangeStock(int quantity)
        {
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Stock quantity cannot be negative.");

            StockQuantity = quantity;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Marks this variant as inactive so it is no longer sellable,
        /// even if it has stock.
        /// </summary>
        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        // Soft delete properties
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }

        // Audit properties
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
