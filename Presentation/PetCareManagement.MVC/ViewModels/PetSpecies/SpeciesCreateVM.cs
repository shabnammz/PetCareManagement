using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.MVC.ViewModels
{
    public class SpeciesCreateVM
    {
        [Required(ErrorMessage = "Name is required.")]
        [MinLength(2, ErrorMessage = "Name must be greater than 2 characters.")]
        [MaxLength(35, ErrorMessage = "Name can not more than 35 characters.")]
        [RegularExpression(@"^[a-zA-ZəƏıİöÖüÜşŞçÇğĞ\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
        public string Name { get; set; }
        public IFormFile? PetIcon { get; set; }
    }
}
