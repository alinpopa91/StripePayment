using Microsoft.AspNetCore.Mvc;
using StripePayment.Core.Models;
using StripePayment.Domain.Entities;
using StripePayment.Domain.Interfaces.Repositories;
using StripePaymentAPI.Domain.Interfaces.Repositories;
using StripePaymentAPI.Interfaces;
using System.Security.Claims;

namespace StripePaymentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StripeController : ControllerBase
    {
        private readonly IStripeService _stripeService;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IUserRepository _userRepository;
        private readonly ISubscriptionPlanRepository _repo;

        public StripeController(
            IStripeService stripeService,
            IInvoiceRepository invoiceRepository,
            IUserRepository userRepository,
            ISubscriptionPlanRepository repo)
        {
            _stripeService = stripeService;
            _invoiceRepository = invoiceRepository;
            _userRepository = userRepository;
            _repo = repo;
        }


        [HttpPost("verify-session")]
        public async Task<IActionResult> VerifySession([FromBody] VerifySessionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SessionId))
                return BadRequest(new { error = "Session ID is required." });

            var success = await _stripeService.VerifyCheckoutSessionAsync(request.SessionId);
            if (!success)
                return BadRequest(new { error = "Checkout session could not be verified or was not paid." });

            return Ok(new { message = "Session verified and saved successfully." });
        }


        [HttpPost("subscribe")]
        public async Task<IActionResult> CreateSubscription([FromQuery] string priceId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var url = await _stripeService.CreateSubscriptionAsync(userId, priceId);

            return Ok(new { url });
        }

        [HttpPost("cancel-subscription")]
        public async Task<IActionResult> CancelSubscription()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.StripeSubscriptionId))
                return BadRequest("Nu există un abonament activ de anulat.");

            await _stripeService.CancelSubscriptionAsync(user.StripeSubscriptionId, user.Id);

            user.StripeSubscriptionId = null;
            await _userRepository.UpdateAsync(user);

            return Ok(new { message = "Abonament anulat cu succes." });
        }

        [HttpGet("subscription")]
        public async Task<IActionResult> GetSubscription()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var subscription = await _stripeService.GetSubscriptionAsync(userId);
            return Ok(subscription);
        }

        [HttpGet("invoices")]
        public async Task<IActionResult> GetInvoices()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.StripeCustomerId)) return NotFound("User or Stripe ID missing.");

            var invoices = await _stripeService.GetUserInvoicesAsync(user.StripeCustomerId);
            return Ok(invoices);
        }


        [HttpGet("get-all-subscriptions")]
        public async Task<ActionResult<List<SubscriptionPlan>>> Get()
        {
            var plans = await _repo.GetAllAsync();
            return Ok(plans.OrderBy(p => p.DisplayOrder).ToList());
        }


        [HttpPost("subscribe-trial")]
        public async Task<IActionResult> CreateTrialSubscription([FromQuery] string priceId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var url = await _stripeService.CreateSubscriptionWithTrialAsync(userId, priceId);
            return Ok(new { url });
        }




    }
}
