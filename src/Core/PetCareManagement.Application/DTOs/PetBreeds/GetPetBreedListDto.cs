using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class GetPetBreedListDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string PetSpeciesName { get; set; }
    }

}
