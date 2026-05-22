using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class GetPetSpeciesDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? PetIcon { get; set; }
        public DateTime CreatedAt { get; set; }
        public int PetCount { get; set; }
        public int BreedCount { get; set; }
        public int ProductCount { get; set; }
    }
}
