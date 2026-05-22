using PetCareManagement.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class Subscription:BaseEntity
    {
        
        public string StripeCustomerId { get; set; } = null!;
        public string StripeSubscriptionId { get; set; } = null!;
        public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
        public DateTime CurrentPeriodStart { get; set; }
        public DateTime CurrentPeriodEnd { get; set; }
        public DateTime? CanceledAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //relational
        public string UserId { get; set; } = null!;
        public AppUser User { get; set; } = null!;
        public long PlanId { get; set; }
        public Plan Plan { get; set; } = null!;
    }
}
