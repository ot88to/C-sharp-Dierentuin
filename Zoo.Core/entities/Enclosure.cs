using System.Collections.Generic;
using Zoo.Core.Enums;

namespace Zoo.Core.Entities
{
    public class Enclosure
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public Climate Climate { get; set; }
        public HabitatType HabitatType { get; set; }
        public SecurityLevel SecurityLevel { get; set; }
        public double Size { get; set; } // in square meters

        public ICollection<Animal>? Animals { get; set; } = new List<Animal>();
    }
}
