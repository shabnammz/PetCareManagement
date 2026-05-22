using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.MVC.ViewModels
{
    public class TimeSlotCreateVM
    {
        [Required(ErrorMessage = "Start time can not be empty.")]
        public TimeOnly StartTime { get; set; }

        [Required(ErrorMessage = "End time can not be empty.")]
        public TimeOnly EndTime { get; set; }
    }
}
