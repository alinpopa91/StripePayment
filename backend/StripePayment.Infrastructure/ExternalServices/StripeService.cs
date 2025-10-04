using MongoDB.Bson;
using Stripe;
using Stripe.Checkout;
using StripePayment.Domain.Entities;
using StripePayment.Domain.Interfaces;
using StripePayment.Domain.Interfaces.Repositories.Files;
using StripePayment.Domain.Models.External.SmartBill;
using StripePaymentAPI.Domain.Interfaces.Repositories;
using StripePaymentAPI.Interfaces;
using StripePaymentAPI.Models;

namespace StripePaymentAPI.Services
{
    public class StripeService : IStripeService
    {
        private readonly IUserRepository _userRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IActivityLogRepository _activityLogRepository;
        private readonly IBillingService _billingService;
        private readonly IAppSettings _appSettings;

        private readonly IPaidFileRepository _fileRepo;
        private readonly IBlobStorageService _blobStorage;
        private readonly IPaidFileDownloadRepository _downloadRepo;


        public StripeService(IAppSettings appSettings, IUserRepository userRepository, IInvoiceRepository invoiceRepository, IActivityLogRepository activityLogRepository, IBillingService billingService, IPaidFileRepository fileRepo, IBlobStorageService blobStorage, IPaidFileDownloadRepository downloadRepo)
        {
            StripeConfiguration.ApiKey = appSettings.Stripe.SecretKey;
            _appSettings = appSettings;
            _userRepository = userRepository;
            _invoiceRepository = invoiceRepository;
            _activityLogRepository = activityLogRepository;
            _billingService = billingService;
            
            _fileRepo = fileRepo;
            _blobStorage = blobStorage;
            _downloadRepo = downloadRepo;
        }

        public async Task<string> CreateOneTimePaymentAsync(string userId, decimal amount, string currency, int tokens = 0)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) throw new Exception("User not found");

            if (string.IsNullOrWhiteSpace(user.StripeCustomerId))
            {
                var customerService = new CustomerService();
                var customer = await customerService.CreateAsync(new CustomerCreateOptions
                {
                    Email = user.Email,
                    Name = user.Name,
                    Phone = user.Phone
                });

                user.StripeCustomerId = customer.Id;
                await _userRepository.UpdateAsync(user);
            }

            var sessionOptions = new SessionCreateOptions
            {
                Customer = user.StripeCustomerId,
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = currency,
                            UnitAmountDecimal = amount * 100,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"Token Package ({tokens})"
                            }
                        },
                        Quantity = 1
                    }
                },
                Mode = "payment",
                Metadata = new Dictionary<string, string>
                {
                    { "type", "tokens" },
                    { "tokens", tokens.ToString() },
                    { "userId", userId }
                },
                SuccessUrl = _appSettings.GeneralSettings.ClientUrl + "/success?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = _appSettings.GeneralSettings.ClientUrl + "/cancel"
            };

            var sessionService = new SessionService();
            var session = await sessionService.CreateAsync(sessionOptions);

            return session.Url;
        }
        public async Task<bool> VerifyCheckoutSessionAsync(string sessionId)
        {
            var sessionService = new SessionService();
            var session = await sessionService.GetAsync(sessionId);

            if (session.PaymentStatus != "paid")
                return false;

            var metadata = session.Metadata;
            var userId = metadata.ContainsKey("userId") ? metadata["userId"] : null;
            if (string.IsNullOrEmpty(userId))
                return false;

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return false;

            // 🧾 Salvează sesiunea brută pentru audit
            var bson = BsonDocument.Parse(session.ToJson());
            var rawSession = new StripeSessionRaw
            {
                Id = Guid.NewGuid().ToString(),
                SessionId = session.Id,
                UserId = userId,
                Type = session.Mode,
                RawJson = bson,
                CreatedAt = DateTime.UtcNow
            };
            await _invoiceRepository.AddRawSessionAsync(rawSession);

            // 🧾 Dacă este one-time payment (ex: cumpărare tokeni)
            if (session.Mode == "payment" && metadata.ContainsKey("tokens"))
            {
                var tokens = int.Parse(metadata["tokens"]);

                // Ai putea adăuga tokenii aici:
                // user.TokenBalance += tokens;
                // await _userRepository.UpdateAsync(user);

                var invoice = new StripeInvoice
                {
                    Id = Guid.NewGuid().ToString(),
                    InvoiceId = session.PaymentIntentId,
                    CustomerId = session.CustomerId,
                    SubscriptionId = "-",
                    AmountPaid = session.AmountTotal ?? 0,
                    Currency = session.Currency,
                    Paid = true,
                    Status = "paid",
                    CreatedAt = DateTime.UtcNow,
                    PaidAt = DateTime.UtcNow,
                    HostedInvoiceUrl = session.Url,
                    InvoicePdf = ""
                };

                await _invoiceRepository.AddAsync(invoice);
            }

            // 🧾 Dacă este sesiune de abonament
            else if (session.Mode == "subscription")
            {
                var subscriptionId = session.SubscriptionId;
                if (!string.IsNullOrEmpty(subscriptionId))
                {
                    user.StripeSubscriptionId = subscriptionId;
                    user.StripePriceId = session.LineItems?.Data?.FirstOrDefault()?.Price?.Id ?? user.StripePriceId;
                    await _userRepository.UpdateAsync(user);
                }

                var invoice = new StripeInvoice
                {
                    Id = Guid.NewGuid().ToString(),
                    InvoiceId = session.PaymentIntentId ?? Guid.NewGuid().ToString(),
                    CustomerId = session.CustomerId,
                    SubscriptionId = subscriptionId ?? "-",
                    AmountPaid = session.AmountTotal ?? 0,
                    Currency = session.Currency,
                    Paid = true,
                    Status = "paid",
                    CreatedAt = DateTime.UtcNow,
                    PaidAt = DateTime.UtcNow,
                    HostedInvoiceUrl = session.Url,
                    InvoicePdf = ""
                };

                await _invoiceRepository.AddAsync(invoice);
            }

            return true;
        }
        public async Task<object> GetSubscriptionAsync(string userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.StripeSubscriptionId))
                return null;

            var subscriptionService = new SubscriptionService();
            return await subscriptionService.GetAsync(user.StripeSubscriptionId);
        }
        public async Task<string> CreateSubscriptionAsync(string userId, string priceId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            // Creează Stripe Customer dacă nu există
            if (string.IsNullOrWhiteSpace(user.StripeCustomerId))
            {
                var customerService = new CustomerService();
                var customer = await customerService.CreateAsync(new CustomerCreateOptions
                {
                    Email = user.Email,
                    Name = user.Name,
                    Phone = user.Phone
                });

                user.StripeCustomerId = customer.Id;
                await _userRepository.UpdateAsync(user);
            }

            // Creează sesiune Stripe Checkout pentru abonament
            var options = new SessionCreateOptions
            {
                Customer = user.StripeCustomerId,
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        Price = priceId, // ID-ul predefinit al planului/abonamentului în Stripe
                        Quantity = 1
                    }
                },
                Mode = "subscription",
                Metadata = new Dictionary<string, string>
                {
                    { "type", "subscription" },
                    { "userId", userId }
                },
                SuccessUrl = _appSettings.GeneralSettings.ClientUrl + "/success?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = _appSettings.GeneralSettings.ClientUrl + "/cancel"
            };

            var sessionService = new SessionService();
            var session = await sessionService.CreateAsync(options);

            // ✅ Log: abonament creat
            await _activityLogRepository.AddAsync(new ActivityLog
            {
                Id = Guid.NewGuid().ToString(),
                UserId = user.Id,
                Type = "subscription.created",
                Details = $"User a inițiat abonament cu priceId={priceId}, session={session.Id}",
                Timestamp = DateTime.UtcNow,
                Context = session.ToBsonDocument()
            });

            // ✅ Salvează PriceId în user
            user.StripePriceId = priceId;
            await _userRepository.UpdateAsync(user);

            return session.Url;
        }
        public async Task<string> CreateSubscriptionWithTrialAsync(string userId, string priceId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            // Creează Stripe Customer dacă nu există
            if (string.IsNullOrWhiteSpace(user.StripeCustomerId))
            {
                var customerService = new CustomerService();
                var customer = await customerService.CreateAsync(new CustomerCreateOptions
                {
                    Email = user.Email,
                    Name = user.Name,
                    Phone = user.Phone
                });

                user.StripeCustomerId = customer.Id;
                await _userRepository.UpdateAsync(user);
            }

            // Creează sesiune Stripe Checkout pentru abonament cu trial
            var options = new SessionCreateOptions
            {
                Customer = user.StripeCustomerId,
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        Price = priceId,
                        Quantity = 1
                    }
                },
                Mode = "subscription",
                Metadata = new Dictionary<string, string>
                {
                    { "type", "subscription_trial" },
                    { "userId", userId }
                },
                SuccessUrl = _appSettings.GeneralSettings.ClientUrl + "/success?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = _appSettings.GeneralSettings.ClientUrl + "/cancel"
            };

            var sessionService = new SessionService();
            var session = await sessionService.CreateAsync(options);

            // Log: abonament cu trial creat
            await _activityLogRepository.AddAsync(new ActivityLog
            {
                Id = Guid.NewGuid().ToString(),
                UserId = user.Id,
                Type = "subscription.trial.created",
                Details = $"User a inițiat abonament cu trial, priceId={priceId}, session={session.Id}",
                Timestamp = DateTime.UtcNow,
                Context = session.ToBsonDocument()
            });

            // Salvează PriceId în user
            user.StripePriceId = priceId;
            await _userRepository.UpdateAsync(user);

            return session.Url;
        }

        public async Task<List<Invoice>> GetUserInvoicesAsync(string stripeCustomerId)
        {
            var options = new InvoiceListOptions { Customer = stripeCustomerId };
            var service = new InvoiceService();
            var invoices = await service.ListAsync(options);
            return invoices.ToList();
        }
        public async Task<List<PaymentIntent>> GetOneTimePaymentsAsync(string stripeCustomerId)
        {
            var paymentService = new PaymentIntentService();
            var options = new PaymentIntentListOptions
            {
                Customer = stripeCustomerId,
                Limit = 100,
            };

            var paymentIntents = await paymentService.ListAsync(options);
            return paymentIntents.Data.ToList();
        }
        public async Task<string> CreateDownloadPaymentSessionAsync(string userId, string customerId)
        {
            var sessionService = new SessionService();

            var session = await sessionService.CreateAsync(new SessionCreateOptions
            {
                Customer = customerId,
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "ron",
                            UnitAmountDecimal = 799,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = "Fișier descărcabil"
                            }
                        },
                        Quantity = 1
                    }
                },
                Metadata = new Dictionary<string, string>
                {
                    { "type", "download" },
                    { "userId", userId }
                },
                Mode = "payment",
                SuccessUrl = _appSettings.GeneralSettings.ClientUrl + "/download-success?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = _appSettings.GeneralSettings.ClientUrl + "/" // to be decided
            });

            return session.Url;
        }
        public async Task CancelSubscriptionAsync(string subscriptionId, string userId, string reason = "user_cancel")
        {
            var service = new SubscriptionService();
            var result = await service.CancelAsync(subscriptionId);

            await _activityLogRepository.AddAsync(new ActivityLog
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                Type = reason == "user_cancel" ? "subscription.cancelled_by_user" : "subscription.auto_cancelled",
                Details = $"Abonament anulat (motivație: {reason}). StripeSubscriptionId: {subscriptionId}",
                Timestamp = DateTime.UtcNow,
                Context = result.ToBsonDocument()
            });

        }
        public async Task<Session> GetCheckoutSessionAsync(string sessionId, string userId)
        {
            var sessionService = new SessionService();
            var session = await sessionService.GetAsync(sessionId);

            var invoice = new StripeInvoice
            {
                Id = Guid.NewGuid().ToString(),
                InvoiceId = session.InvoiceId,
                CustomerId = session.CustomerId,
                SubscriptionId = session.SubscriptionId ?? "-",
                AmountPaid = session.AmountTotal ?? 0,
                Currency = session.Currency,
                Paid = true,
                Status = "paid",
                CreatedAt = DateTime.UtcNow,
                PaidAt = DateTime.UtcNow,
                HostedInvoiceUrl = session.Url,
                InvoicePdf = ""
            };

            await _invoiceRepository.AddAsync(invoice);

            // 🔄 Salvează StripeSubscriptionId dacă există
            var user = await _userRepository.GetByIdAsync(userId);
            if (!string.IsNullOrWhiteSpace(session.SubscriptionId) && user != null)
            {
                user.StripeSubscriptionId = session.SubscriptionId;
                await _userRepository.UpdateAsync(user);
            }

            // ✅ Salvează întreaga sesiune JSON în Mongo
            var rawDoc = session.ToJson();
            var bson = BsonDocument.Parse(rawDoc);

            var type = session.Mode == "subscription" ? "subscription" : "one-time";

            var rawSession = new StripeSessionRaw
            {
                Id = Guid.NewGuid().ToString(),
                SessionId = session.Id,
                UserId = userId,
                Type = type,
                RawJson = bson,
                CreatedAt = DateTime.UtcNow
            };

            await _invoiceRepository.AddRawSessionAsync(rawSession);

            // ✅ Emitere factură SmartBill
            if (user != null && user.BillingDetails != null)
            {
                // Generate test proforma data
                var invoiceRequest = new SmartBillInvoiceRequest
                {
                    CompanyVatCode = "RO12345678",
                    SeriesName = "INV",
                    IssueDate = DateTime.Now.ToString("yyyy-MM-dd"),
                    DueDate = DateTime.Now.AddDays(14).ToString("yyyy-MM-dd"),
                    Client = new SmartBillEstimateRequest.ClientInfo
                    {
                        Name = user.BillingDetails.Name,
                        VatCode = user.BillingDetails.CUI,
                        Address = user.BillingDetails.Address,
                        City = "Bucharest",
                        County = "Bucharest",
                        Country = "Romania",
                        Email = user.BillingDetails.Email,
                        IsTaxPayer = true,
                        SaveToDb = true
                    },
                    Products = new List<SmartBillInvoiceRequest.ProductItem>
                    {
                        new SmartBillInvoiceRequest.ProductItem
                        {
                            Name = type == "subscription" ? "Abonament Stripe" : "Plată One-Time",
                            Code = "TEST_BASIC",
                            Quantity = 1,
                            Price = (session.AmountTotal ?? 0) / 100,
                            TaxName = "Normala",
                            TaxPercentage = 19,
                            MeasuringUnitName = "buc",
                            Currency = session.Currency,
                            IsService = true,
                            SaveToDb = true
                        }
                    }
                };

                await _billingService.CreateInvoiceAsync(invoiceRequest);
            }

            return session;
        }
        public async Task<Subscription?> GetSubscriptionByIdAsync(string subscriptionId)
        {
            try
            {
                var service = new SubscriptionService();
                var subscription = await service.GetAsync(subscriptionId);
                return subscription;
            }
            catch (StripeException ex)
            {
                Console.WriteLine($"[Stripe] Failed to fetch subscription {subscriptionId}: {ex.Message}");
                return null;
            }
        }

        public async Task<string> CreateFileDownloadPaymentAsync(AppUser? user, PaidFile file)
        {
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "payment",
                LineItems = new List<SessionLineItemOptions>
                {
                    new()
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "ron",
                            UnitAmountDecimal = file.Price * 100,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"Descărcare fișier: {file.FileName}"
                            }
                        },
                        Quantity = 1
                    }
                },
                Metadata = new Dictionary<string, string>
                {
                    { "type", "file" },
                    { "fileId", file.DocumentId }
                },
                SuccessUrl = _appSettings.GeneralSettings.ClientUrl + "/success-file?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = _appSettings.GeneralSettings.ClientUrl + "/cancel"
            };

            if (user != null && !string.IsNullOrWhiteSpace(user.StripeCustomerId))
            {
                options.Customer = user.StripeCustomerId;
                options.Metadata["userId"] = user.Id;
            }

            var service = new SessionService();
            var session = await service.CreateAsync(options);
            return session.Url;
        }



        public async Task<(bool Success, byte[] FileContent, string FileName)> VerifyFileDownloadSessionAsync(string sessionId)
        {
            var sessionService = new SessionService();
            var session = await sessionService.GetAsync(sessionId);

            if (session.PaymentStatus != "paid")
                return (false, null, null);

            if (!session.Metadata.TryGetValue("fileId", out var fileId))
                return (false, null, null);

            session.Metadata.TryGetValue("userId", out var userId); // poate fi null

            var file = await _fileRepo.GetByIdAsync(fileId);
            if (file == null) return (false, null, null);

            var stream = await _blobStorage.GetFileAsStreamAsync(file.BlobPath);

            await _downloadRepo.AddAsync(new PaidFileDownload
            {
                Id = Guid.NewGuid().ToString(),
                FileId = fileId,
                UserId = userId,
                SessionId = session.Id,
                CreatedAt = DateTime.UtcNow
            });

            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            return (true, ms.ToArray(), file.FileName);
        }

    }

}
