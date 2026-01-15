using Microsoft.AspNetCore.Identity;
using pet_supplies_eStore.Domain.Common.Interfaces;


namespace pet_supplies_eStore.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<Guid>, ISoftDeletable, IAuditable
    {
        public string FullName { get; set; } = string.Empty;

        // Soft delete
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }

        // Auditing
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
