using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs.AdoptionRequests
{
    public class GetAdoptionRequestDto
    {
        public long Id { get; set; }
        public DateTime RequestDate { get; set; }
        public AdoptionStatus Status { get; set; }
        public string? Message { get; set; }
        public string? AdminNotes { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime? RejectionDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public GetPetInAdoptionRequestDto Pet { get; set; }
        public GetCustomerInAdoptionRequestDto Customer { get; set; }
    }
}
