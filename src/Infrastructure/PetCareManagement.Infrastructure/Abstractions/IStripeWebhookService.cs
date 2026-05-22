using PetCareManagement.Domain.Entities.Enums;
using StripeSubscription = Stripe.Subscription;

namespace PetCareManagement.Infrastructure.Abstractions
{
    public interface IStripeWebhookService
    {
        Task UpsertSubscriptionAsync(StripeSubscription stripeSub);
        Task CancelSubscriptionAsync(StripeSubscription stripeSub);
        Task UpdateStatusAsync(string stripeSubId, SubscriptionStatus status);
    }
}
