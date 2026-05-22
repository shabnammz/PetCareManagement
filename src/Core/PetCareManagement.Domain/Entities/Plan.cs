using PetCareManagement.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = null!;
        public string StripeProductId { get; set; } = null!;
        public string StripePriceId { get; set; } = null!;
        public decimal Price { get; set; }
        public Currency Currency { get; set; } = Currency.Usd;
        public BillingInterval Interval { get; set; } = BillingInterval.Monthly;
        public bool IsActive { get; set; } = true;

        // relational
        public ICollection<PlanService> PlanServices { get; set; } = new List<PlanService>();
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
