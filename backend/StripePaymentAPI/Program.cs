using Stripe;
using StripePaymentAPI.BackgroundJobs;
using StripePaymentAPI.WebApi.Configurations;
using StripePaymentAPI.Infrastructure;
using StripePayment.Domain.Models;
using StripePayment.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

IAppSettings settings = builder.Configuration.GetSection(nameof(AppSettings)).Get<AppSettings>();
CancellationTokenSource cancellationTokenSource = new();

// Add the configured channel factory to services
builder.Services.AddSingleton(settings);
builder.Services.AddSingleton(cancellationTokenSource);

// === Stripe Configuration ===
StripeConfiguration.ApiKey = settings.Stripe.SecretKey;

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(settings.GeneralSettings.ClientUrl)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddInfrastructure(settings);
builder.Services.AddAuthenticationAndAuthorization(settings);

// === Background Worker ===
builder.Services.AddHostedService<SubscriptionChecker>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddMySwagger();

#region App

var app = builder.Build();

app.UseCors("AllowFrontend");

// === Middleware ===
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

#endregion
