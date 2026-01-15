using pet_supplies_eStore.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Domain.Entities
{
    /// <summary>
    /// Represents a localized translation for a product, supporting multiple cultures.
    /// Includes name, short description, and full description.
    /// </summary>
    public sealed class ProductTranslation : ISoftDeletable, IAuditable
    {
        /// <summary>
        /// Gets or sets the ID of the associated product.
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// Gets or sets the associated product entity.
        /// </summary>
        public Product Product { get; set; } = default!;

        /// <summary>
        /// Gets or sets the culture code for this translation (e.g., "en" for English, "ka" for Georgian).
        /// </summary>
        public string Culture { get; set; } = default!;

        public string Name { get; set; } = default!;  // Obvious: No XML comment needed

        /// <summary>
        /// Gets or sets an optional short description of the product.
        /// </summary>
        public string? ShortDescription { get; set; }

        /// <summary>
        /// Gets or sets an optional full description of the product.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the SEO meta title for the product (used in the HTML <title> tag
        /// </summary>
        public string? MetaTitle { get; set; }

        /// <summary>
        /// Gets or sets the SEO meta description for the product (used in the HTML <meta name="description">
        /// </summary>
        public string? MetaDescription { get; set; }

        // Audit and Soft Delete Properties
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
