using Microsoft.AspNetCore.Authorization;

namespace StripePaymentAPI.Security
{
    public class SubscriptionLevelRequirement : IAuthorizationRequirement
    {
        public int RequiredLevel { get; }

        public SubscriptionLevelRequirement(int level)
        {
            RequiredLevel = level;
        }
    }

    public class SubscriptionLevelHandler : AuthorizationHandler<SubscriptionLevelRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, SubscriptionLevelRequirement requirement)
        {
            var claim = context.User.FindFirst("SubscriptionLevel");

            if (claim != null && int.TryParse(claim.Value, out var userLevel))
            {
                if (userLevel >= requirement.RequiredLevel)
                {
                    context.Succeed(requirement);
                }
            }

            return Task.CompletedTask;
        }
    }
}
