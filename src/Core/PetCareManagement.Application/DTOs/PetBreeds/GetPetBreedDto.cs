using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class GetPetBreedDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public long PetSpeciesId { get; set; }
        public string PetSpeciesName { get; set; }
    }
}
