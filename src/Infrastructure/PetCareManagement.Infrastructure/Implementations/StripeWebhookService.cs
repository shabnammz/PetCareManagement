using Microsoft.EntityFrameworkCore;
using PetCareManagement.Domain.Entities.Enums;
using PetCareManagement.Infrastructure.Abstractions;
using PetCareManagement.Persistence.Contexts;
using StripeSubscription = Stripe.Subscription;

namespace PetCareManagement.Infrastructure.Implementations
{
    public class StripeWebhookService : IStripeWebhookService
    {
        private readonly AppDbContext _context;

        public StripeWebhookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CancelSubscriptionAsync(StripeSubscription stripeSub)
        {
            var existing = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.StripeSubscriptionId == stripeSub.Id);

            if (existing is null)
                return;

            existing.Status = SubscriptionStatus.Canceled;
            existing.CanceledAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(string stripeSubId, SubscriptionStatus status)
        {
            var existing = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.StripeSubscriptionId == stripeSubId);

            if (existing is null)
                return;

            existing.Status = status;
            await _context.SaveChangesAsync();
        }
        private static SubscriptionStatus ParseStatus(string status) => status switch
        {
            "active" => SubscriptionStatus.Active,
            "canceled" => SubscriptionStatus.Canceled,
            "past_due" => SubscriptionStatus.PastDue,
            "incomplete" => SubscriptionStatus.Incomplete,
            "unpaid" => SubscriptionStatus.Unpaid,
            _ => SubscriptionStatus.Active
        };
        

        public async Task UpsertSubscriptionAsync(StripeSubscription stripeSub)
        {
            var priceId = stripeSub.Items.Data[0].Price.Id;

            var plan = await _context.Plans
                .FirstOrDefaultAsync(p => p.StripePriceId == priceId);

            if (plan is null)
                return;

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.StripeCustomerId == stripeSub.CustomerId);

            if (user is null)
                return;

            var status = ParseStatus(stripeSub.Status);

            var existing = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.StripeSubscriptionId == stripeSub.Id);

            if (existing is null)
            {
                _context.Subscriptions.Add(new Domain.Entities.Subscription
                {
                    UserId = user.Id,
                    PlanId = plan.Id,
                    StripeCustomerId = stripeSub.CustomerId,
                    StripeSubscriptionId = stripeSub.Id,
                    Status = status,
                    CurrentPeriodStart = stripeSub.Items.Data[0].CurrentPeriodStart,
                    CurrentPeriodEnd = stripeSub.Items.Data[0].CurrentPeriodEnd
                });
            }
            else
            {
                existing.Status = status;
                existing.PlanId = plan.Id;
                existing.CurrentPeriodStart = stripeSub.Items.Data[0].CurrentPeriodStart;
                existing.CurrentPeriodEnd = stripeSub.Items.Data[0].CurrentPeriodEnd;
            }

            await _context.SaveChangesAsync();
        }

    }
}
