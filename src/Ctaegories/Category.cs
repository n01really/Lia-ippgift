using Lia_ippgift.src.Events;

namespace Lia_ippgift.src.Ctaegories
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public List<Event> Events { get; set; } = new();
    }
}
