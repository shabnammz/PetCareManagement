using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.Application.DTOs.AuthDto
{
    public class ConfirmEmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Token { get; set; }
    }
}
