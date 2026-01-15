using pet_supplies_eStore.Domain.Common.Enums;
using pet_supplies_eStore.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Domain.Entities
{
    public class Product : ISoftDeletable, IAuditable
    {
        public Guid Id { get; set; }
        public string Slug { get; set; } = default!;
        public string? ProductCode { get; set; }
        public TargetSpecies TargetSpecies { get; set; }
        public bool IsActive { get; set; }

        public Guid BrandId { get; set; }
        public Guid CategoryId { get; set; }
        public Brand Brand { get; set; } = default!;
        public Category Category { get; set; } = default!;

        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public ICollection<ProductTranslation> Translations { get; set; } = [];

        // Audit and Soft Delete Properties
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public Product() { }

        public Product(
            string slug,
            Guid brandId,
            Guid categoryId,
            TargetSpecies targetSpecies,
            string? productCode = null)
        {
            Id = Guid.NewGuid();
            Slug = slug.Trim().ToLowerInvariant();
            BrandId = brandId;
            CategoryId = categoryId;
            TargetSpecies = targetSpecies;
            ProductCode = productCode;
            IsActive = false;
        }

        public void ChangeCategory(Guid categoryId)
        {
            CategoryId = categoryId;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeBrand(Guid brandId)
        {
            BrandId = brandId;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetMainImage(ProductImage image)
        {
            if (image is null) throw new ArgumentNullException(nameof(image));
            if (image.ProductId != Id)
                throw new InvalidOperationException("Image does not belong to this product.");

            foreach (var img in Images)
            {
                img.IsMain = false;
                img.UpdatedAt = DateTime.UtcNow;
            }

            image.IsMain = true;
            image.UpdatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds a new variant to the product.
        /// Automatically generates the SKU based on ProductCode + Attributes.
        /// </summary>
        public void AddVariant(
            decimal price,
            int stock,
            decimal? weightGrams = null,
            string? flavor = null,
            string? packSizeLabel = null)
        {
            // 1. Validation: Prevent Duplicates
            bool alreadyExists = Variants.Any(v =>
                !v.IsDeleted &&
                string.Equals(v.Flavor, flavor, StringComparison.OrdinalIgnoreCase) &&
                v.WeightGrams == weightGrams &&
                string.Equals(v.PackSizeLabel, packSizeLabel, StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
                throw new InvalidOperationException("A variant with the same attributes already exists for this product.");

            // 2. SKU Generation Logic (Domain Rule)
            // Format: CODE-FLAVOR-WEIGHT-PACK
            var skuParts = new List<string> { this.ProductCode ?? "MISSING" };

            if (!string.IsNullOrWhiteSpace(flavor))
            {
                // Take first 3 letters of flavor (e.g., CHICKEN -> CHI)
                var cleanFlavor = flavor.Trim().ToUpperInvariant();
                skuParts.Add(cleanFlavor.Substring(0, Math.Min(3, cleanFlavor.Length)));
            }

            if (weightGrams.HasValue)
            {
                skuParts.Add($"{weightGrams.Value:0}G");
            }

            if (!string.IsNullOrWhiteSpace(packSizeLabel))
            {
                skuParts.Add(packSizeLabel.Trim().ToUpperInvariant());
            }

            // Fallback if no attributes provided to prevent SKU collision on base product
            if (skuParts.Count == 1)
            {
                skuParts.Add("STD"); // Standard
            }

            string generatedSku = string.Join("-", skuParts);

            // 3. Create the Variant
            // Assuming ProductVariant has a constructor matching these args
            var variant = new ProductVariant
            {
                Id = Guid.NewGuid(),
                ProductId = this.Id,
                Price = price,
                StockQuantity = stock,
                WeightGrams = weightGrams,
                Flavor = flavor,
                PackSizeLabel = packSizeLabel,
                Sku = generatedSku,
                IsActive = true,
            };

            // 4. Update State
            Variants.Add(variant);
            RecalculateActive();
        }

        public void RemoveVariant(ProductVariant variant)
        {
            if (variant is null) return;

            var existing = Variants.FirstOrDefault(v => v.Id == variant.Id);
            if (existing != null)
            {
                existing.IsDeleted = true;
                existing.DeletedAt = DateTime.UtcNow;
                RecalculateActive();
            }
        }

        public void ChangeVariantStock(ProductVariant variant, int quantity)
        {
            if (variant is null) throw new ArgumentNullException(nameof(variant));

            var existing = Variants.FirstOrDefault(v => v.Id == variant.Id);
            if (existing == null)
                throw new InvalidOperationException("Variant does not belong to this product.");

            existing.StockQuantity = quantity;

            RecalculateActive();
        }

        private void RecalculateActive()
        {
            IsActive = Variants.Any(v =>
                !v.IsDeleted &&
                v.IsActive &&
                v.StockQuantity > 0);
        }
    }
}
