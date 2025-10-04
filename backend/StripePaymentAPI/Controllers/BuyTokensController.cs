using Microsoft.AspNetCore.Mvc;
using StripePaymentAPI.Domain.Interfaces.Repositories;
using StripePaymentAPI.Interfaces;
using StripePaymentAPI.Models;
using System.Security.Claims;

namespace StripePaymentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuyTokensController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IStripeService _stripeService;

        public BuyTokensController(IUserRepository userRepository, IStripeService stripeService)
        {
            _stripeService = stripeService;
            _userRepository = userRepository;
        }

        [HttpGet("get-onetime-payments")]
        public async Task<IActionResult> GetOneTimePayments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.StripeCustomerId)) return NotFound("User or Stripe ID missing.");

            var invoices = await _stripeService.GetOneTimePaymentsAsync(user.StripeCustomerId);
            return Ok(invoices);
        }


        [HttpPost("pay-onetime")]
        public async Task<IActionResult> CreateOneTimePayment([FromBody] PaymentRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var url = await _stripeService.CreateOneTimePaymentAsync(userId, request.Amount, request.Currency);
            return Ok(new { url });
        }
    }
}
