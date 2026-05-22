using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs.AdoptionRequests
{
    public class GetAdoptionRequestInCustomerDto
    {
        public long Id { get; set; }
        public DateTime RequestDate { get; set; }
        public AdoptionStatus Status { get; set; }
        public string? Message { get; set; }
        public string? RejectionReason { get; set; }
        public GetPetInAdoptionRequestDto Pet { get; set; }
    }
}
