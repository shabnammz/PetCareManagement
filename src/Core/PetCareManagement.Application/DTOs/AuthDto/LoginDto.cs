using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.Application.DTOs.AuthDto
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Enter correct email format!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
