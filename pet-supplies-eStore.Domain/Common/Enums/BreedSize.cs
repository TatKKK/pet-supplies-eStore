using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Domain.Common.Enums
{
    public enum BreedSize
    {
        Unspecified = 0,

        XSmall = 1,     // "Toy" breeds (up to 4kg)
        Small = 2,      // (5kg - 10kg)
        Medium = 3,     // (11kg - 25kg)
        Large = 4,      // (26kg - 44kg)
        Giant = 5,      // (45kg+)

        AllBreeds = 6   // "Suitable for all breed sizes"
    }
}
