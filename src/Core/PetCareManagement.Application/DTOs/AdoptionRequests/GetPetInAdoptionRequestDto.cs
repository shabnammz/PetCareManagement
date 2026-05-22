using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs.AdoptionRequests
{
    public class GetPetInAdoptionRequestDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public string? ImageUrl { get; set; }
    }
}
