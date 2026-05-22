using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class GetPetSpeciesItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? PetIcon { get; set; }
    }
}
