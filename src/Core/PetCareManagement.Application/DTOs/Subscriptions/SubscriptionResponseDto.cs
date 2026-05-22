using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class SubscriptionResponseDto
    {
        public long Id { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CurrentPeriodStart { get; set; }
        public DateTime CurrentPeriodEnd { get; set; }
        public DateTime? CanceledAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public PlanResponseDto Plan { get; set; } = null!;
    }
}
