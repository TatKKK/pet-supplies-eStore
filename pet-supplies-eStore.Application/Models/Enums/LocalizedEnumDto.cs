using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Enums
{
    public sealed class LocalizedEnumDto
    {
        public string Code { get; init; } = default!;

        public string Label { get; init; } = default!;
    }
}
