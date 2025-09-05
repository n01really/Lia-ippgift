using Lia_ippgift.src.Ctaegories;

namespace Lia_ippgift.src.Events
{
    public class Event
    {
        public int Id { get; set; }
        public string EventName { get; set; }

        public DateTime EventDate { get; set; }

        public string Location { get; set; }

        public string Description { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }


    }
}
