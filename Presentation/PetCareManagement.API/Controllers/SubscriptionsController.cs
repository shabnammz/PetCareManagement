using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Infrastructure.Abstractions;
using System.Security.Claims;

namespace PetCareManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IStripeSubscriptionService _subscriptionService;

        public SubscriptionsController(IStripeSubscriptionService subscriptionService, IMapper mapper)
        {
            _subscriptionService = subscriptionService;
            _mapper = mapper;
        }

        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] SubscribeRequestDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var checkoutUrl = await _subscriptionService.SubscribeAsync(userId!, request.PlanId);
            return Ok(new { url = checkoutUrl });
        }

        [HttpPost("cancel")]
        public async Task<IActionResult> Cancel()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _subscriptionService.CancelAsync(userId!);
            return Ok();
        }
        [HttpPost("change-plan")]
        public async Task<IActionResult> ChangePlan([FromBody] ChangePlanRequestDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _subscriptionService.ChangePlanAsync(userId!, request.NewPlanId);
            return Ok();
        }

        [HttpGet("current")]
        public async Task<IActionResult> GetCurrent()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var subscription = await _subscriptionService.GetCurrentAsync(userId!);
            if (subscription is null)
                return NotFound("No active subscription found.");

            return Ok(_mapper.Map<SubscriptionResponseDto>(subscription));
        }
    }
}
