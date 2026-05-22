using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class GetPetDetailsDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public bool Gender { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; }
        public double Weight { get; set; }
        public bool IsVaccinated { get; set; }
        public bool IsNeutered { get; set; }
        public PetStatus PetStatus { get; set; }
        public long PetSpeciesId { get; set; }
        public string PetSpeciesName { get; set; }
        public long? PetBreedId { get; set; }
        public string? PetBreedName { get; set; }
        public long? CurrentOwnerId { get; set; }
        public string? CurrentOwnerName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
