using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.MVC.ViewModels
{
    public class TimeSlotEditVM
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Start time can not be empty.")]
        public TimeOnly StartTime { get; set; }

        [Required(ErrorMessage = "End time can not be empty.")]
        public TimeOnly EndTime { get; set; }
    }
}
