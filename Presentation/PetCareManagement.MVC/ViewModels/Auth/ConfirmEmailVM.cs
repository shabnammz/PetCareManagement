using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.MVC.ViewModels.Auth
{
    public class ConfirmEmailVM
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Token { get; set; } = null!;
    }

}
