using Microsoft.OpenApi.Models;

namespace StripePaymentAPI.WebApi.Configurations
{
    public static class SwaggerConfiguration
    {
        public static IServiceCollection AddMySwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(swagger =>
            {
                // Swagger UI Metadata
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Stripe Payment API",
                    Description = "Stripe + MongoDB + JWT Auth (.NET 8)"
                });

                // JWT Auth Setup
                swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = @"JWT Authorization header using the Bearer scheme.  
                    Enter 'Bearer' [space] and then your token.  
                    Example: `Bearer eyJhbGciOi...`"
                });

                swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            return services;
        }
    }
}
