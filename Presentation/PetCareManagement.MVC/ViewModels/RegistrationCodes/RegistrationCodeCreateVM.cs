using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.MVC.ViewModels
{
    public class RegistrationCodeCreateVM
    {
        [Required(ErrorMessage = "Code is required.")]
        [MinLength(5, ErrorMessage = "Code must be at least 5 characters.")]
        [MaxLength(50, ErrorMessage = "Code can not be more than 50 characters.")]
        [RegularExpression(@"^[A-Z0-9]+$",
            ErrorMessage = "Code can only contain uppercase letters and numbers.")]
        public string Code { get; set; }
    }
}
