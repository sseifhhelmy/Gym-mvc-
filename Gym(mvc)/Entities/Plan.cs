namespace Gym_mvc_.Entities
{
    public class Plan:BaseEntity

    {
        public string Name { get; set; } = default!;

        public string Description { get; set; } = default!;
        
        public int DurationInDays { get; set; } = default!;

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        public ICollection<Membership> Memberships { get; set; } = new HashSet<Membership>();



    }
}
