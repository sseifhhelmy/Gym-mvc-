using System.ComponentModel.DataAnnotations;

namespace Gym_mvc_.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {

        [Display(Name = "Plan Name")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 200 characters.")]

        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        [Display(Name = "Duration (in days)")]
        public int DurationInDays { get; set; } = default!;

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        [Display(Name = "Price")]
        public decimal Price { get; set; }

        
    }
}
