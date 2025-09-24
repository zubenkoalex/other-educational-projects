

namespace paul_4.Models
{
    class Bid
    {
        public int ID { get; set; }
        public DateOnly DateAdd { get; set; }

        public TypeAuto TypeAuto { get; set; }

        public string ModelAuto { get; set; }

        public string Description { get; set; }

        public  Status Status {get;set; }

        public User Client { get; set; }

    }
}
