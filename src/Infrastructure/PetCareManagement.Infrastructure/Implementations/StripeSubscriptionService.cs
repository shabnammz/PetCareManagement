using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Entities.Enums;
using PetCareManagement.Domain.Exceptions;
using PetCareManagement.Infrastructure.Abstractions;
using PetCareManagement.Infrastructure.Stripe;
using PetCareManagement.Persistence.Contexts;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Infrastructure.Implementations
{
    public class StripeSubscriptionService : IStripeSubscriptionService
    {
        private readonly AppDbContext _context;
        private readonly StripeSettings _settings;

        public StripeSubscriptionService(IOptions<StripeSettings> settings, AppDbContext context)
        {
            _settings = settings.Value;
            _context = context;
        }

        public async Task CancelAsync(string userId)
        {
            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.Status == SubscriptionStatus.Active);

            if (subscription is null)
                throw new NotFoundException("Active subscription not found.");

            var subscriptionService = new SubscriptionService();
            await subscriptionService.UpdateAsync(subscription.StripeSubscriptionId,
                new SubscriptionUpdateOptions
                {
                    CancelAtPeriodEnd = true
                });

            subscription.CanceledAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        public async Task ChangePlanAsync(string userId, long newPlanId)
        {
            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.Status == SubscriptionStatus.Active);

            if (subscription is null)
                throw new NotFoundException("Active subscription not found.");

            var newPlan = await _context.Plans.FindAsync(newPlanId);
            if (newPlan is null)
                throw new NotFoundException("Plan not found.");
            var subscriptionService = new SubscriptionService();
            var stripeSubscription = await subscriptionService.GetAsync(
                subscription.StripeSubscriptionId);

            await subscriptionService.UpdateAsync(subscription.StripeSubscriptionId,
                new SubscriptionUpdateOptions
                {
                    Items = new List<SubscriptionItemOptions>
                    {
                        new SubscriptionItemOptions
                        {
                            Id = stripeSubscription.Items.Data[0].Id,
                            Price = newPlan.StripePriceId
                        }
                    },
                    ProrationBehavior = "create_prorations" 
                });

            subscription.PlanId = newPlanId;
            await _context.SaveChangesAsync();
        }

        public async Task<Domain.Entities.Subscription?> GetCurrentAsync(string userId)
        {
            return await _context.Subscriptions
                .Include(s => s.Plan)
                    .ThenInclude(p => p.PlanServices)
                        .ThenInclude(ps => ps.Service)
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.Status == SubscriptionStatus.Active);
        }

        public async Task<string> SubscribeAsync(string userId, long planId)
        {
            var plan = await _context.Plans.FindAsync(planId);
            if (plan is null)
                throw new NotFoundException("Plan not found.");

            var user = await _context.Users.FindAsync(userId);
            if (user is null)
                throw new NotFoundException("User not found.");
            if (string.IsNullOrEmpty(user.StripeCustomerId))
            {
                var customerService = new CustomerService();
                var customer = await customerService.CreateAsync(new CustomerCreateOptions
                {
                    Email = user.Email,
                    Name = user.UserName
                });

                user.StripeCustomerId = customer.Id;
                await _context.SaveChangesAsync();
            }

            var sessionService = new SessionService();
            var session = await sessionService.CreateAsync(new SessionCreateOptions
            {
                Customer = user.StripeCustomerId,
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        Price = plan.StripePriceId,
                        Quantity = 1
                    }
                },
                SuccessUrl = _settings.SuccessUrl,
                CancelUrl = _settings.CancelUrl
            });

            return session.Url;
        }
    }
}
