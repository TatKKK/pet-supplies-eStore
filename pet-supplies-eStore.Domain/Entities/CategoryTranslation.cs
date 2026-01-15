using pet_supplies_eStore.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Domain.Entities
{
    /// <summary>
    /// Represents a localized translation for a category, supporting multiple cultures.
    /// </summary>
    public sealed class CategoryTranslation : ISoftDeletable, IAuditable
    {
        /// <summary>
        /// Gets or sets the ID of the associated category.
        /// </summary>
        public Guid CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the associated category entity.
        /// </summary>
        public Category Category { get; set; } = default!;

        /// <summary>
        /// Gets or sets the culture code for this translation (e.g., "en" for English, "ka" for Georgian).
        /// </summary>
        public string? Culture { get; set; }

        /// <summary>
        /// Gets or sets the localized name of the category.
        /// </summary>
        public string Name { get; set; } = default!;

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
