using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using StripePayment.Domain.Interfaces;
using StripePaymentAPI.Security;
using System.Text;

namespace StripePaymentAPI.WebApi.Configurations
{
    public static class JWTConfiguration
    {
        public static IServiceCollection AddAuthenticationAndAuthorization(this IServiceCollection services, IAppSettings settings)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false; // pentru localhost
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(settings.Jwt.Key!)
                    ),
                    ClockSkew = TimeSpan.Zero
                };
            });

            services.AddAuthorization(options =>
            {
                for (int i = 1; i <= 10; i++) // Presupunem maxim 10 nivele
                {
                    options.AddPolicy($"SubscriptionLevel_{i}", policy =>
                    {
                        policy.Requirements.Add(new SubscriptionLevelRequirement(i));
                    });
                }
            });

            services.AddSingleton<IAuthorizationHandler, SubscriptionLevelHandler>();

            return services;
        }
    }
}
