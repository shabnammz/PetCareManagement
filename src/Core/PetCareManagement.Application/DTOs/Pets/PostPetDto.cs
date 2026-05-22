using Microsoft.AspNetCore.Http;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class PostPetDto
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public bool Gender { get; set; }
        public string Description { get; set; }
        public IFormFile? Image { get; set; }
        public double Weight { get; set; }
        public bool IsVaccinated { get; set; }
        public bool IsNeutered { get; set; }
        public PetStatus PetStatus { get; set; }
        public long PetSpeciesId { get; set; }
        public long? PetBreedId { get; set; }
        public long? CurrentOwnerId { get; set; }
    }
}
