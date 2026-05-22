using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.MVC.ViewModels
{
    public class EditProductVM
    {
        public long Id { get; set; }

        [Required]
        [MinLength(2, ErrorMessage = "Name must be greater than 2 characters.")]
        [MaxLength(200, ErrorMessage = "Name must be less than 200 characters.")]
        [RegularExpression(@"^[0-9a-zA-ZəƏıİöÖüÜşŞçÇğĞ\s.,\-]+$", ErrorMessage = "Name can contain letters, numbers and (,-.) symbols.")]
        public string Name { get; set; }

        [Required]
        [Range(0.01, 999999.98)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Description can not be empty.")]
        [MaxLength(1024, ErrorMessage = "Description cannot exceed 1024 characters.")]
        public string Description { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
        public int Stock { get; set; }

        [Required]
        [MaxLength(12, ErrorMessage = "SKU cannot be greater than 12 characters.")]
        [RegularExpression(@"^[A-Z0-9\-]+$", ErrorMessage = "SKU can only contain uppercase letters, numbers, and hyphens.")]
        public string SKU { get; set; }

        [Required]
        [Range(1, long.MaxValue, ErrorMessage = "Correct category is required.")]
        public long CategoryId { get; set; }

        [Range(1, long.MaxValue, ErrorMessage = "Species id must be correct.")]
        public long? SpeciesId { get; set; }

        public IFormFile? MainPhoto { get; set; }
        public ICollection<IFormFile>? OtherPhotos { get; set; }
        public string? CurrentMainImage { get; set; }
        public ICollection<ProductImageVM>? CurrentOtherImages { get; set; }

        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Species { get; set; } = new List<SelectListItem>();
    }
}
