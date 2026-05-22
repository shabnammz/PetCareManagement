using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs.AdoptionRequests
{
    public class GetAdoptionRequestItemDto
    {
        public long Id { get; set; }
        public DateTime RequestDate { get; set; }
        public AdoptionStatus Status { get; set; }
        public string PetName { get; set; }
        public string CustomerFullName { get; set; }
    }
}
