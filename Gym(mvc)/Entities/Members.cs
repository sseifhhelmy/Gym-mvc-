namespace Gym_mvc_.Entities
{
    public class Members:GymUser

    {

        public string? Photo {  get; set; }

        public ICollection<Membership> Memberships { get; set; } = new HashSet<Membership>(); 
    }
}
