namespace Gym_mvc_.ViewModels.Members
{
    public class MemberViewModel
    {

        public int Id { get; set; } 
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string Gender { get; set; } =  default!;
        public bool HasPhoto { get; set; }
    }
}
