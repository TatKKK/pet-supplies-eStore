using pet_supplies_eStore.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Domain.Entities
{
    public class Brand : ISoftDeletable, IAuditable
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Country { get; set; }
        public string? Website { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; }

        public Brand() { }

        public Brand(string name, string? country = null, string? website = null, string? imageUrl = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Brand name is required.", nameof(name));

            Id = Guid.NewGuid();
            Name = name.Trim();
            Country = country?.Trim();
            Website = website?.Trim();
            ImageUrl = imageUrl;
            IsActive = true;
        }


        public ICollection<Product> Products { get; set; } = new List<Product>();

        // Soft delete properties
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }

        // Audit properties
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
