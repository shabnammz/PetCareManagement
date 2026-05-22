using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class PutPetSpeciesDto
    {
        public string Name { get; set; } = null!;
        public IFormFile? NewPetIcon { get; set; }
    }
}
