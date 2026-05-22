using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Infrastructure.Abstractions
{
    public interface IStripeSubscriptionService
    {
        Task<string> SubscribeAsync(string userId, long planId);
        Task CancelAsync(string userId);
        Task ChangePlanAsync(string userId, long newPlanId);
        Task<Subscription?> GetCurrentAsync(string userId);
    }
}
