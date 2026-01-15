using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models
{
    public class ProductSearchQuery
    {
        public string? Keyword { get; init; }
        public string? CategorySlug { get; init; }
        public string? PetType { get; init; }

        public int Page { get; init; } = 1;
        public int Size { get; init; } = 20;
    }
}
