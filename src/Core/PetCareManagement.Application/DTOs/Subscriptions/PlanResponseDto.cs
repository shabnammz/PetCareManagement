using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class PlanResponseDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public string Currency { get; set; } = null!;
        public string Interval { get; set; } = null!;
        public ICollection<ServiceResponseDto> Services { get; set; } = new List<ServiceResponseDto>();
    }
}
