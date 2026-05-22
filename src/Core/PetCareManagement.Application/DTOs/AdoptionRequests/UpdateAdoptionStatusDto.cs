using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs.AdoptionRequests
{
    public class UpdateAdoptionStatusDto
    {
        public AdoptionStatus Status { get; set; }
        public string? AdminNotes { get; set; }
        public string? RejectionReason { get; set; }
    }
}
