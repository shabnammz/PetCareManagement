using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PetCareManagement.Domain.Entities.Enums;
using PetCareManagement.Infrastructure.Abstractions;
using PetCareManagement.Infrastructure.Stripe;
using StripeInvoice = Stripe.Invoice;
using StripeSubscription = Stripe.Subscription;
using StripeEvent = Stripe.Event;
using StripeException = Stripe.StripeException;
using EventUtility = Stripe.EventUtility;

namespace PetCareManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StripeWebhooksController : ControllerBase
    {
        private readonly IStripeWebhookService _webhookService;

        private readonly StripeSettings _settings;
        public StripeWebhooksController(IStripeWebhookService webhookService, IOptions<StripeSettings> settings)
        {
            _webhookService = webhookService;
            _settings = settings.Value;
        }

        [HttpPost]
        public async Task<IActionResult> Handle()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

            StripeEvent stripeEvent;
            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    _settings.WebhookSecret
                );
            }
            catch (StripeException)
            {
                return BadRequest("Invalid webhook signature.");
            }

            switch (stripeEvent.Type)
            {
                case "customer.subscription.created":
                case "customer.subscription.updated":
                    var updatedSub = stripeEvent.Data.Object as StripeSubscription;
                    if (updatedSub is not null)
                        await _webhookService.UpsertSubscriptionAsync(updatedSub);
                    break;

                case "customer.subscription.deleted":
                    var deletedSub = stripeEvent.Data.Object as StripeSubscription;
                    if (deletedSub is not null)
                        await _webhookService.CancelSubscriptionAsync(deletedSub);
                    break;
                case "invoice.payment_failed":
                    var failedInvoice = stripeEvent.Data.Object as StripeInvoice;
                    if (failedInvoice?.Parent?.SubscriptionDetails?.SubscriptionId is not null)
                        await _webhookService.UpdateStatusAsync(
                            failedInvoice.Parent.SubscriptionDetails.SubscriptionId,
                            SubscriptionStatus.PastDue);
                    break;

                case "invoice.payment_succeeded":
                    var successInvoice = stripeEvent.Data.Object as StripeInvoice;
                    if (successInvoice?.Parent?.SubscriptionDetails?.SubscriptionId is not null)
                        await _webhookService.UpdateStatusAsync(
                            successInvoice.Parent.SubscriptionDetails.SubscriptionId,
                            SubscriptionStatus.Active);
                    break;
            }

            return Ok();
        }
       
    }
}
