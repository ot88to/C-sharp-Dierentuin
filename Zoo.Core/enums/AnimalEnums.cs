namespace Zoo.Core.Enums
{
    public enum Size
    {
        Microscopic,
        VerySmall,
        Small,
        Medium,
        Large,
        VeryLarge
    }

    public enum DietaryClass
    {
        Carnivore,
        Herbivore,
        Omnivore,
        Insectivore,
        Piscivore
    }

    public enum ActivityPattern
    {
        Diurnal,   // actief overdag
        Nocturnal, // actief 's nachts
        Cathemeral // actief overdag en nacht
    }

    public enum SecurityRequirement
    {
        Low,
        Medium,
        High
    }
}
