using pet_supplies_eStore.Application.Models.Enums;
using pet_supplies_eStore.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Category
{
    public sealed class CategoryTreeDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = default!;
        public string Slug { get; init; } = default!;
        public string Code { get; init; } = default!;

        public TargetSpecies TargetSpecies { get; init; }
        public string PetTypeLabel { get; init; } = default!;
        public int DisplayOrder { get; init; }
        public bool IsActive { get; init; }

        public IReadOnlyList<CategoryTreeDto> Children { get; init; } = Array.Empty<CategoryTreeDto>();
    }
}
