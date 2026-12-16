namespace Gym_mvc_.ViewModels.Plans
{
    public class PlanViewModel
    {

        public int Id { get; set; }

        public string Name { get; set; } = default!;

        public string Description { get; set; } = default!;

        public int DurationInDays { get; set; } = default!;

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

    }
}
