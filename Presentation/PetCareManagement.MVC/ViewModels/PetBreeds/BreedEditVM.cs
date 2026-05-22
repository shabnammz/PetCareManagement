using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PetCareManagement.MVC.ViewModels
{
    public class BreedEditVM
    {
        public long Id { get; set; }
        [Required(ErrorMessage = "Breed name is required.")]
        [MaxLength(100, ErrorMessage = "Breed name cannot be more than 100 characters.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Correct pet species must be selected.")]
        [Range(1, long.MaxValue, ErrorMessage = "Correct pet species must be selected.")]
        public long PetSpeciesId { get; set; }
        [JsonIgnore]
        public IEnumerable<SelectListItem> Species { get; set; } = new List<SelectListItem>();
    }
}
