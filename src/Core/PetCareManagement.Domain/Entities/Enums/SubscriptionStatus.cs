using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities.Enums
{
    public enum SubscriptionStatus
    {
        Active,
        Canceled,
        PastDue,
        Incomplete,
        Unpaid
    }
    //public enum SubscriptionType
    //{
    //    Pro,
    //    Premium,
    //    Plan
    //}
    //public class Subscription : BaseEntity
    //{
    //    public string UserId { get; set; } = default!;
    //    public long PlanId { get; set; }
    //    public Plan Plan { get; set; } = null!;
    //    public SubscriptionType Type { get; set; }  // əlavə edildi
    //    public decimal Amount { get; set; }
    //    public string Currency { get; set; } = "usd";
    //    public DateTime StartDate { get; set; }
    //    public DateTime EndDate { get; set; }
    //    public bool IsActive => Status == PaymentStatus.Confirmed && EndDate > DateTime.UtcNow;
    //    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    //    public string? StripeSessionId { get; set; }
    //}
    //// ISubscriptionRepository
    //public interface ISubscriptionRepository : IRepository<Subscription>
    //{
    //}

    //// SubscriptionRepository
    //internal class SubscriptionRepository : Repository<Subscription>, ISubscriptionRepository
    //{
    //    public SubscriptionRepository(AppDbContext context) : base(context)
    //    {
    //    }
    //}

    //// IPlanRepository
    //public interface IPlanRepository : IRepository<Plan>
    //{
    //}

    //// PlanRepository
    //internal class PlanRepository : Repository<Plan>, IPlanRepository
    //{
    //    public PlanRepository(AppDbContext context) : base(context)
    //    {
    //    }
    //}
    //// SubscriptionService
    //internal class SubscriptionService : ISubscriptionService
    //{
    //    private readonly StripeSetting _stripeSetting;
    //    private readonly ISubscriptionRepository _subscriptionRepository;
    //    private readonly IPlanRepository _planRepository;

    //    public SubscriptionService(
    //        IOptions<StripeSetting> stripeOptions,
    //        ISubscriptionRepository subscriptionRepository,
    //        IPlanRepository planRepository)
    //    {
    //        _stripeSetting = stripeOptions.Value;
    //        _subscriptionRepository = subscriptionRepository;
    //        _planRepository = planRepository;
    //        StripeConfiguration.ApiKey = _stripeSetting.SecretKey;
    //    }

    //    public async Task<(Subscription subscription, string sessionUrl)> InitiateSubscriptionAsync(string userId, long planId)
    //    {
    //        var plan = await _planRepository.GetByIdAsync(planId);
    //        if (plan == null) throw new Exception("Plan tapılmadı.");
    //        if (!plan.IsActive) throw new Exception("Bu plan aktiv deyil.");

    //        var existing = await _subscriptionRepository.GetAll(
    //            func: s => s.UserId == userId &&
    //                       s.PlanId == planId &&
    //                       s.Status == PaymentStatus.Pending
    //        ).FirstOrDefaultAsync();

    //        Subscription subscription;
    //        if (existing != null)
    //        {
    //            subscription = existing;
    //        }
    //        else
    //        {
    //            subscription = new Subscription
    //            {
    //                UserId = userId,
    //                PlanId = planId,
    //                Type = plan.Type,
    //                Amount = plan.Price,
    //                Currency = plan.Currency.ToString().ToLower(),
    //                StartDate = DateTime.UtcNow,
    //                EndDate = plan.Interval == BillingInterval.Month
    //                    ? DateTime.UtcNow.AddMonths(1)
    //                    : DateTime.UtcNow.AddYears(1),
    //                Status = PaymentStatus.Pending
    //            };
    //            _subscriptionRepository.Add(subscription);
    //            await _subscriptionRepository.SaveChangesAsync();
    //        }

    //        var sessionOptions = new SessionCreateOptions
    //        {
    //            PaymentMethodTypes = new List<string> { "card" },
    //            Mode = "payment",
    //            LineItems = new List<SessionLineItemOptions>
    //        {
    //            new SessionLineItemOptions
    //            {
    //                PriceData = new SessionLineItemPriceDataOptions
    //                {
    //                    UnitAmount = (long)(subscription.Amount * 100),
    //                    Currency = subscription.Currency,
    //                    ProductData = new SessionLineItemPriceDataProductDataOptions
    //                    {
    //                        Name = plan.Name
    //                    }
    //                },
    //                Quantity = 1,
    //            }
    //        },
    //            SuccessUrl = $"{_stripeSetting.SuccessUrl}?subscriptionId={subscription.Id}",
    //            CancelUrl = _stripeSetting.CancelUrl,
    //            Metadata = new Dictionary<string, string>
    //        {
    //            { "subscriptionId", subscription.Id.ToString() }
    //        }
    //        };

    //        var stripeSessionService = new SessionService();
    //        var stripeSession = stripeSessionService.Create(sessionOptions);

    //        subscription.StripeSessionId = stripeSession.Id;
    //        _subscriptionRepository.Update(subscription);
    //        await _subscriptionRepository.SaveChangesAsync();

    //        return (subscription, stripeSession.Url);
    //    }

    //    public async Task<bool> ValidateAndApproveAsync(long subscriptionId)
    //    {
    //        var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId, "Plan");
    //        if (subscription == null) return false;
    //        if (string.IsNullOrEmpty(subscription.StripeSessionId)) return false;

    //        var stripeSessionService = new SessionService();
    //        var stripeSession = stripeSessionService.Get(subscription.StripeSessionId);

    //        if (stripeSession.PaymentStatus != "paid") return false;

    //        subscription.Status = PaymentStatus.Confirmed;
    //        subscription.StartDate = DateTime.UtcNow;
    //        subscription.EndDate = subscription.Plan.Interval == BillingInterval.Month
    //            ? DateTime.UtcNow.AddMonths(1)
    //            : DateTime.UtcNow.AddYears(1);

    //        _subscriptionRepository.Update(subscription);
    //        await _subscriptionRepository.SaveChangesAsync();

    //        return true;
    //    }

    //    public async Task<bool> HasActiveSubscriptionAsync(string userId, long planId)
    //    {
    //        return await _subscriptionRepository.AnyAsync(
    //            s => s.UserId == userId &&
    //                 s.PlanId == planId &&
    //                 s.Status == PaymentStatus.Confirmed &&
    //                 s.EndDate > DateTime.UtcNow
    //        );
    //    }

    //    public async Task<List<Subscription>> GetUserSubscriptionsAsync(string userId)
    //        => await _subscriptionRepository.GetAll(
    //            func: s => s.UserId == userId,
    //            sort: s => s.Id,
    //            isDesc: true
    //        ).ToListAsync();

    //    public async Task<List<Subscription>> GetAllSubscriptionsAsync()
    //        => await _subscriptionRepository.GetAll(
    //            sort: s => s.Id,
    //            isDesc: true
    //        ).ToListAsync();
    //}
    // SubscriptionsController
    //[Route("api/[controller]")]
    //[ApiController]
    //[Authorize]
    //public class SubscriptionsController : ControllerBase
    //{
    //    private readonly ISubscriptionService _subscriptionService;

    //    public SubscriptionsController(ISubscriptionService subscriptionService)
    //    {
    //        _subscriptionService = subscriptionService;
    //    }

        //    [HttpPost("{planId}")]
        //    public async Task<IActionResult> Subscribe(long planId)
        //    {
        //        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //        var (subscription, sessionUrl) = await _subscriptionService.InitiateSubscriptionAsync(userId, planId);
        //        return Ok(new { subscriptionId = subscription.Id, sessionUrl });
        //    }

        //    [HttpGet("success")]
        //    [AllowAnonymous]
        //    public async Task<IActionResult> SubscriptionSuccess([FromQuery] long subscriptionId)
        //    {
        //        var result = await _subscriptionService.ValidateAndApproveAsync(subscriptionId);
        //        if (!result) return BadRequest("Abunəlik təsdiqlənmədi.");
        //        return Ok("Abunəlik uğurla aktivləşdirildi.");
        //    }

        //    [HttpGet("cancel")]
        //    [AllowAnonymous]
        //    public IActionResult SubscriptionCancel()
        //    {
        //        return Ok("Abunəlik ləğv edildi.");
        //    }

        //    [HttpGet("check/{planId}")]
        //    public async Task<IActionResult> CheckSubscription(long planId)
        //    {
        //        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //        var isActive = await _subscriptionService.HasActiveSubscriptionAsync(userId, planId);
        //        return Ok(new { isActive });
        //    }

        //    [HttpGet("my")]
        //    public async Task<IActionResult> GetMySubscriptions()
        //    {
        //        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //        var subscriptions = await _subscriptionService.GetUserSubscriptionsAsync(userId);
        //        return Ok(subscriptions);
        //    }

        //    [HttpGet("all")]
        //    [Authorize(Roles = "Admin")]
        //    public async Task<IActionResult> GetAllSubscriptions()
        //    {
        //        var subscriptions = await _subscriptionService.GetAllSubscriptionsAsync();
        //        return Ok(subscriptions);
        //    }
    //}
}
