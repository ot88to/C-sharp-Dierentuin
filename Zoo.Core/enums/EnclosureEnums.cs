namespace Zoo.Core.Enums
{
    public enum Climate
    {
        Tropical,
        Temperate,
        Arctic
    }

    [Flags]
    public enum HabitatType
    {
        None = 0,
        Forest = 1,
        Aquatic = 2,
        Desert = 4,
        Grassland = 8
    }

    public enum SecurityLevel
    {
        Low,
        Medium,
        High
    }
}
