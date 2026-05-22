using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.MVC.ViewModels.Auth
{
    public class RegisterServiceProviderVM
    {
        [Required(ErrorMessage = "Name is required.")]
        [MinLength(3), MaxLength(50)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Surname is required.")]
        [MinLength(3), MaxLength(50)]
        public string Surname { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Username is required.")]
        [MinLength(4), MaxLength(256)]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string PhoneNumber { get; set; } = null!;

        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Age is required.")]
        [Range(18, 100, ErrorMessage = "Age must be between 18 and 100.")]
        public int Age { get; set; }

        public IFormFile? Image { get; set; }

        [Required(ErrorMessage = "Registration code is required.")]
        [MaxLength(50, ErrorMessage = "Registration code cannot exceed 50 characters.")]
        public string RegistrationCode { get; set; } = null!;

        [Range(0, 50, ErrorMessage = "Experience years must be between 0 and 50.")]
        public int ExperienceYears { get; set; }

        [Required(ErrorMessage = "Provider type is required.")]
        public ServiceProviderType ProviderType { get; set; }

        [MaxLength(500, ErrorMessage = "Info cannot exceed 500 characters.")]
        public string? Info { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Confirm password is required.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
