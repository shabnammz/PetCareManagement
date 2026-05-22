using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs.AdoptionRequests
{
    public class PostAdoptionRequestDto
    {
        public long PetId { get; set; }
        public string? Message { get; set; }
    }
}
