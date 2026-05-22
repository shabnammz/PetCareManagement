using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class GetPetItemDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public bool Gender { get; set; }
        public string? Image { get; set; }
        public double Weight { get; set; }
        public PetStatus PetStatus { get; set; }
        public string PetSpeciesName { get; set; }
        public string? PetBreedName { get; set; }
        public bool IsVaccinated { get; set; }
        public bool IsNeutered { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
