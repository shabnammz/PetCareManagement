using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.MVC.ViewModels.Auth
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Enter correct email format!")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password is required!")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; }
    }
}
