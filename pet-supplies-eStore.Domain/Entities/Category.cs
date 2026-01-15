using pet_supplies_eStore.Domain.Common.Enums;
using pet_supplies_eStore.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Domain.Entities
{
    public sealed class Category : ISoftDeletable, IAuditable
    {
        public Guid Id { get; set; }

        /// <summary>
        /// URL-friendly identifier used in routes and SEO.
        /// Example: "dog-food".
        /// </summary>
        public string Slug { get; set; } = default!;

        /// <summary>
        /// Stable internal code for business logic, imports and mappings.
        /// Example: "DOG_FOOD".
        /// </summary>
        public string Code { get; set; } = default!;

        public Guid? ParentId { get; set; }

        public Category? Parent { get; set; }

        public ICollection<Category> Children { get; set; } = new List<Category>();

        /// <summary>
        /// Used for filtering and building pet-specific navigation.
        /// </summary>
        public TargetSpecies TargetSpecies { get; set; }

        /// <summary>
        /// Determines the ordering when categories are displayed in lists or menus.
        /// Lower values are shown first.
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Indicates whether this category contains sellable products 
        /// and should be visible on the storefront.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Localized names and labels for this category (e.g. "Dog Food" in GE&EN languages).
        /// </summary>
        public ICollection<CategoryTranslation> Translations { get; set; } = new List<CategoryTranslation>();

        // Soft delete properties
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }

        // Audit properties
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public Category() { }
        public Category(
            string slug,
            string code,
            TargetSpecies targetSpecies,
            Guid? parentId = null,
            int displayOrder = 0)
        {
            if (string.IsNullOrWhiteSpace(slug))
                throw new ArgumentException("Slug is required.", nameof(slug));
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Code is required.", nameof(code));

            Id = Guid.NewGuid();
            Slug = slug.Trim().ToLowerInvariant();
            Code = code.Trim().ToUpperInvariant();
            TargetSpecies = targetSpecies;
            ParentId = parentId;
            DisplayOrder = displayOrder;
            IsActive = true;
        }

        /// <summary>
        /// Deactivates this category so it is no longer shown on the storefront
        /// or used for new product assignments
        /// </summary>
        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
