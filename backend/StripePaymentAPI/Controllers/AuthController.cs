using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Stripe;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using StripePaymentAPI.Models;
using Microsoft.AspNetCore.Authorization;
using StripePayment.Domain.Entities;
using StripePaymentAPI.Domain.Interfaces.Repositories;
using StripePayment.Domain.Interfaces.Repositories;
using StripePayment.Domain.Interfaces;

namespace StripePaymentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly ISubscriptionPlanRepository _subscriptionPlanRepository;
        private readonly IAppSettings _appSettings;

        public AuthController(IUserRepository userRepository, IConfiguration configuration, ISubscriptionPlanRepository subscriptionPlanRepository, IAppSettings appSettings)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _subscriptionPlanRepository = subscriptionPlanRepository;
            _appSettings = appSettings;
        }

        /// <summary>
        /// Login endpoint
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] StripePaymentAPI.Models.LoginRequestDTO request)
        {
            var user = (await _userRepository.GetAllAsync())
                .FirstOrDefault(u => u.Email.ToLower() == request.Email.ToLower());

            if (user == null)
            {
                return Unauthorized("User not found.");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name ?? "")
            };

            if (user.Roles != null)
            {
                foreach (var role in user.Roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            // 🔍 Verifică abonamentul în Stripe
            if (!string.IsNullOrEmpty(user.StripeSubscriptionId))
            {
                var subscriptionService = new SubscriptionService();
                var stripeSubscription = await subscriptionService.GetAsync(user.StripeSubscriptionId);

                if (stripeSubscription.Status == "active" &&
                    stripeSubscription.EndedAt == null || stripeSubscription.EndedAt > DateTime.UtcNow)
                {
                    // 🧠 Caută nivelul în Mongo după priceId
                    var userSubscription = await _subscriptionPlanRepository.GetByPriceIdAsync(user.StripePriceId);

                    if (userSubscription != null)
                    {
                        claims.Add(new Claim("SubscriptionLevel", userSubscription.SubscriptionLevel.ToString()));
                        claims.Add(new Claim("SubscriptionPlanName", userSubscription.Name));
                        claims.Add(new Claim("SubscriptionValidUntil",
                            (stripeSubscription.EndedAt ?? DateTime.UtcNow.AddDays(30)).ToString("o")));
                    }
                }
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_appSettings.Jwt.Key!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                expires: DateTime.UtcNow.AddDays(7),
                claims: claims,
                signingCredentials: creds);

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }

        /// <summary>
        /// Register endpoint
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] StripePaymentAPI.Models.RegisterRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                return BadRequest("Emailul este obligatoriu.");

            var existing = (await _userRepository.GetAllAsync())
                .Any(u => u.Email.ToLower() == request.Email.ToLower());

            if (existing)
                return BadRequest("Există deja un utilizator cu acest email.");

            // ✅ Creează Stripe Customer
            var customerService = new CustomerService();
            var customer = await customerService.CreateAsync(new CustomerCreateOptions
            {
                Email = request.Email,
                Name = request.Name,
                Phone = request.Phone
            });

            var user = new AppUser
            {
                Id = Guid.NewGuid().ToString(),
                Email = request.Email,
                Name = request.Name,
                Phone = request.Phone,
                Roles = new List<string> { "user" },
                StripeCustomerId = customer.Id,
                BillingDetails = new BillingDetails
                {
                    Name = request.Name,
                    Email = request.Email,
                    Address = "Strada C",
                    CUI = "CUI"
                }
            };

            await _userRepository.AddAsync(user);
            return Ok(new { message = "Cont creat cu succes." });
        }


        [HttpGet("GetLevel1OnlyContent")]
        [Authorize(Policy = "SubscriptionLevel_1")]
        public async Task<IActionResult> GetAdminOnlyContent()
        {
            return Ok("Acces permis pentru utilizatori cu SubscriptionLevel >= 1");
        }

    }

}
