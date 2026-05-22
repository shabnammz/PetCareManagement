using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.Application.DTOs.AuthDto
{
    public class ForgotPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
