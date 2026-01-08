using System.Collections.Generic;

namespace Zoo.Core.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<Animal>? Animals { get; set; } = new List<Animal>();
    }
}
