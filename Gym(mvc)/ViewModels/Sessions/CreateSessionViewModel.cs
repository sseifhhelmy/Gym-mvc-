using System.ComponentModel.DataAnnotations;

namespace Gym_mvc_.ViewModels.Sessions
{
    public class CreateSessionViewModel
    {
        [Required, StringLength(250, MinimumLength = 2)]
        public string Description { get; set; } = default!;
        [Range(1, 25)]
        public int Capacity { get; set; }
        [Display(Name = "Start Date & Time")]
        public DateTime StartDate { get; set; }
        [Display(Name = "End Date & Time")]
        public DateTime EndDate { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please choose a trainer")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }
    }
}
