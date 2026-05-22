using Microsoft.AspNetCore.Mvc.Rendering;
using PetCareManagement.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace PetCareManagement.MVC.ViewModels
{
    public class PetEditVM
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Pet name cannot be null.")]
        [MaxLength(50, ErrorMessage = "Pet name cannot more than 50 characters.")]
        public string Name { get; set; }

        [Required]
        [Range(0, 50, ErrorMessage = "Age must be between 0 and 50.")]
        public int Age { get; set; }

        [Required]
        public bool Gender { get; set; }

        [MaxLength(1024, ErrorMessage = "Description cannot be more than 1024 characters.")]
        public string Description { get; set; }

        public IFormFile? Image { get; set; }
        public string? CurrentImage { get; set; }

        [Required]
        [Range(0.01, 500, ErrorMessage = "Weight must be between 0 and 500.")]
        public double Weight { get; set; }

        public bool IsVaccinated { get; set; }
        public bool IsNeutered { get; set; }

        [Required]
        public PetStatus PetStatus { get; set; }

        [Required(ErrorMessage = "Pet species must be chosen.")]
        [Range(1, long.MaxValue, ErrorMessage = "Pet species must be chosen.")]
        public long PetSpeciesId { get; set; }

        [Range(1, long.MaxValue, ErrorMessage = "Wrong pet breed id.")]
        public long? PetBreedId { get; set; }

        [Range(1, long.MaxValue, ErrorMessage = "Wrong owner id.")]
        public long? CurrentOwnerId { get; set; }

        public IEnumerable<SelectListItem> Species { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Breeds { get; set; } = new List<SelectListItem>();
    }
}
