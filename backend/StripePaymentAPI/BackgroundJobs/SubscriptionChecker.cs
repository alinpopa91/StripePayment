using StripePaymentAPI.Models;
using StripePaymentAPI.Interfaces;
using StripePaymentAPI.Domain.Interfaces.Repositories;
using StripePayment.Domain.Entities;
using StripePayment.Domain.Interfaces.Repositories;

namespace StripePaymentAPI.BackgroundJobs
{
    public class SubscriptionChecker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public SubscriptionChecker(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();

                var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
                var invoiceRepo = scope.ServiceProvider.GetRequiredService<IInvoiceRepository>();
                var stripeService = scope.ServiceProvider.GetRequiredService<IStripeService>();
                var activityLogRepo = scope.ServiceProvider.GetRequiredService<IActivityLogRepository>();
                var planRepo = scope.ServiceProvider.GetRequiredService<ISubscriptionPlanRepository>();

                var users = await userRepo.GetAllAsync();

                foreach (var user in users)
                {
                    if (string.IsNullOrWhiteSpace(user.StripeCustomerId))
                        continue;

                    var invoices = await stripeService.GetUserInvoicesAsync(user.StripeCustomerId);
                    var existingInvoices = await invoiceRepo.GetByCustomerIdAsync(user.StripeCustomerId);

                    // Salvează facturile noi
                    foreach (var invoice in invoices)
                    {
                        var alreadySaved = existingInvoices.Any(i => i.InvoiceId == invoice.Id);
                        if (alreadySaved) continue;

                        var doc = new StripeInvoice
                        {
                            Id = Guid.NewGuid().ToString(),
                            InvoiceId = invoice.Id,
                            CustomerId = invoice.CustomerId,
                            SubscriptionId = "-",
                            AmountDue = invoice.AmountDue,
                            AmountPaid = invoice.AmountPaid,
                            AmountRemaining = invoice.AmountRemaining,
                            Currency = invoice.Currency,
                            Paid = invoice.Status == "paid",
                            Status = invoice.Status,
                            CreatedAt = invoice.Created,
                            PaidAt = invoice.Status == "paid" ? invoice.StatusTransitions?.PaidAt : null,
                            HostedInvoiceUrl = invoice.HostedInvoiceUrl,
                            InvoicePdf = invoice.InvoicePdf
                        };

                        await invoiceRepo.AddAsync(doc);
                    }

                    // Dacă nu are abonament activ, ignoră
                    if (string.IsNullOrWhiteSpace(user.StripeSubscriptionId))
                        continue;

                    // Verifică statusul real al abonamentului
                    var subscription = await stripeService.GetSubscriptionByIdAsync(user.StripeSubscriptionId);
                    if (subscription == null)
                        continue;

                    if (subscription.Status == "past_due" || subscription.Status == "unpaid")
                    {
                        await stripeService.CancelSubscriptionAsync(user.StripeSubscriptionId, user.Id, "auto_cancel_due");

                        await activityLogRepo.AddAsync(new ActivityLog
                        {
                            Id = Guid.NewGuid().ToString(),
                            UserId = user.Id,
                            Type = "subscription.auto_cancelled",
                            Details = $"Abonament anulat automat (status Stripe: {subscription.Status})",
                            Timestamp = DateTime.UtcNow
                        });

                        user.StripeSubscriptionId = null;
                        await userRepo.UpdateAsync(user);

                        continue;
                    }

                    // În funcție de plan, verifică dacă ultima plată e prea veche
                    var plan = await planRepo.GetByPriceIdAsync(user.StripePriceId);
                    if (plan == null)
                        continue;

                    var lastPaidInvoice = invoices
                        .Where(i => i.Status == "paid")
                        .OrderByDescending(i => i.Created)
                        .FirstOrDefault();

                    if (lastPaidInvoice == null)
                        continue;

                    var daysAllowed = plan.Interval switch
                    {
                        "day" => 1,
                        "week" => 7,
                        "month" => 31,
                        "year" => 366,
                        _ => 7
                    };

                    var deadline = lastPaidInvoice.Created.AddDays(daysAllowed);
                    if (DateTime.UtcNow > deadline)
                    {
                        await stripeService.CancelSubscriptionAsync(user.StripeSubscriptionId, user.Id, "auto_cancel_expired");

                        await activityLogRepo.AddAsync(new ActivityLog
                        {
                            Id = Guid.NewGuid().ToString(),
                            UserId = user.Id,
                            Type = "subscription.auto_cancelled",
                            Details = $"Abonament anulat automat (plată neefectuată în intervalul de {daysAllowed} zile)",
                            Timestamp = DateTime.UtcNow
                        });
                    }
                }

                await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
            }
        }
    }
}
