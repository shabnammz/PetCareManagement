using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs.AdoptionRequests
{
    public class GetAdoptionRequestInPetDto
    {
        public long Id { get; set; }
        public DateTime RequestDate { get; set; }
        public AdoptionStatus Status { get; set; }
        public GetCustomerInAdoptionRequestDto Customer { get; set; }
    }
}
