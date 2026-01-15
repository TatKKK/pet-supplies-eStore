using pet_supplies_eStore.Application.Models.Enums;
using System;

namespace pet_supplies_eStore.Application.Models.Category
{
    public sealed class CategoryDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = default!;
        public string Slug { get; init; } = default!;
        public string Code { get; init; } = default!;
        public Guid? ParentId { get; init; }

        // Unified Localized Property
        public LocalizedEnumDto Species { get; init; } = default!;

        public int DisplayOrder { get; init; }
        public bool IsActive { get; init; }
    }
}
