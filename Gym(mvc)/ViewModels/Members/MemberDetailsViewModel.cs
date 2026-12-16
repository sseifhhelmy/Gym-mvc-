namespace Gym_mvc_.ViewModels.Members
{
    public class MemberDetailsViewModel : MemberViewModel
    {

        public string Address { get; set; } = default!;
        public string DateOfBirth { get; set; } = default!;

        public string? PlanName { get; set; }
        public string? MemberShipStatus { get; set; }
        public string? MemberShipStartDate { get; set; }
        public string? MemberShipEndDate { get; set; }

    }
}
