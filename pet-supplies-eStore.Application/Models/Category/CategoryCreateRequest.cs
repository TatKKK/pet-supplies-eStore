using pet_supplies_eStore.Application.Models.Enums;
using pet_supplies_eStore.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Category
{
    public sealed class CategoryCreateRequest
    {
        public string Slug { get; init; } = default!;
        public string Code { get; init; } = default!;
        public Guid? ParentId { get; init; }

        public TargetSpecies TargetSpecies { get; init; }
        public int DisplayOrder { get; init; }
        public bool IsActive { get; init; } = true;

        // translations
        public CategoryTranslationsRequest Translations { get; init; } = new();
    }

    public sealed class CategoryTranslationsRequest
    {
        public string En { get; init; } = default!;
        public string Ka { get; init; } = default!;
    }
}
