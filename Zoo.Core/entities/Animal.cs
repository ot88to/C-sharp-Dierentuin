using Zoo.Core.Enums;

namespace Zoo.Core.Entities
{
    public class Animal
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Species { get; set; } = null!;
        public int? CategoryId { get; set; } // nullable
        public Category? Category { get; set; }

        public Size Size { get; set; }
        public DietaryClass DietaryClass { get; set; }
        public ActivityPattern ActivityPattern { get; set; }

        public string? Prey { get; set; }

        public int? EnclosureId { get; set; } // nullable
        public Enclosure? Enclosure { get; set; }

        public double SpaceRequirement { get; set; } // in m²
        public SecurityRequirement SecurityRequirement { get; set; }
    }
}
