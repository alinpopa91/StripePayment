using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StripePaymentAPI.Domain.Interfaces.Repositories;
using StripePaymentAPI.Interfaces;

namespace StripePaymentAPI.Controllers
{
    [Route("api/admin/subscriptions")]
    [ApiController]
    [Authorize(Roles = "admin")] // sau filtrezi manual
    public class AdminSubscriptionsController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IStripeService _stripeService;

        public AdminSubscriptionsController(IUserRepository userRepository, IStripeService stripeService)
        {
            _userRepository = userRepository;
            _stripeService = stripeService;
        }


        /// <summary>
        /// Get all active user subscriptions
        /// </summary>
        /// <returns></returns>
        [HttpGet("active")]
        public async Task<IActionResult> GetAllActiveSubscriptions()
        {
            var users = await _userRepository.GetAllAsync();
            var active = users
                .Where(u => !string.IsNullOrEmpty(u.StripeSubscriptionId))
                .Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.Name,
                    SubscriptionId = u.StripeSubscriptionId
                });

            return Ok(active);
        }

        /// <summary>
        /// Cancel user subscription for a given userId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost("cancel/{userId}")]
        public async Task<IActionResult> CancelSubscriptionForUser(string userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.StripeSubscriptionId))
                return NotFound("Utilizatorul nu are abonament activ.");

            await _stripeService.CancelSubscriptionAsync(user.StripeSubscriptionId, userId, "admin_cancel");

            user.StripeSubscriptionId = null;
            await _userRepository.UpdateAsync(user);

            return Ok(new { message = $"Abonamentul utilizatorului {user.Email} a fost anulat." });
        }
    }
}
