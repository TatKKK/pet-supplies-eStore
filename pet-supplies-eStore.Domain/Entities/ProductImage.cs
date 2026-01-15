using pet_supplies_eStore.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Domain.Entities
{
    /// <summary>
    /// Represents an image associated with a product, used for
    /// storefront galleries and thumbnails.
    /// </summary>
    public class ProductImage : ISoftDeletable, IAuditable
    {
        public Guid Id { get; set; }

        public Guid ProductId { get; set; }

        public Product Product { get; set; } = default!;

        public string Url { get; set; } = default!;

        public string? AltText { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsMain { get; set; }

        public ProductImage() { }

        public ProductImage(
            Guid productId,
            string url,
            string? altText = null,
            int displayOrder = 0,
            bool isMain = false)
        {
            if (productId == Guid.Empty)
                throw new ArgumentException("ProductId cannot be empty.", nameof(productId));
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("Image url is required.", nameof(url));
            if (displayOrder < 0)
                throw new ArgumentOutOfRangeException(nameof(displayOrder), "Display order cannot be negative.");

            Id = Guid.NewGuid();
            ProductId = productId;
            Url = url.Trim();
            AltText = altText;
            DisplayOrder = displayOrder;
            IsMain = isMain;
        }

        /// <summary>
        /// Marks this image as the main image for its product.
        /// Does not unset other images; 
        /// The Product aggregate enforces the invariant that only one main image exists.
        /// </summary>
        public void MarkAsMain()
        {
            IsMain = true;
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
