using System;

namespace pet_supplies_eStore.Domain.Common.Enums
{
    [Flags]
    public enum TargetSpecies
    {
        None = 0,           // 0
        Dog = 1,            // 1
        Cat = 2,            // 10
        Bird = 4,           // 100
        SmallAnimal = 8,    // 1000 (Hamsters, Rabbits, etc.)
        Fish = 16,          // 10000 
        Reptile = 32,       // 100000 (Not relevant for now)

        // Helper Combinations
        DogAndCat = Dog | Cat,
        All = Dog | Cat | Bird | SmallAnimal | Fish | Reptile
    }
}
