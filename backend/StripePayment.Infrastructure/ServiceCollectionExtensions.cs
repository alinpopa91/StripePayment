using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using StripePayment.Core.Services;
using StripePayment.Domain.Interfaces;
using StripePayment.Domain.Interfaces.Repositories;
using StripePayment.Domain.Interfaces.Repositories.Files;
using StripePayment.Infrastructure.Repositories;
using StripePayment.Infrastructure.Repositories.Files;
using StripePaymentAPI.Domain.Interfaces.Repositories;
using StripePaymentAPI.Interfaces;
using StripePaymentAPI.Services;

namespace StripePaymentAPI.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IAppSettings settings)
        {
            services.AddRepositories();
            services.AddExternalServices();
            services.AddMongoDatabase(settings);

            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IActivityLogRepository, MongoActivityLogRepository>();
            services.AddScoped<IUserRepository, MongoUserRepository>();
            services.AddScoped<IInvoiceRepository, MongoInvoiceRepository>();
            services.AddScoped<ISubscriptionPlanRepository, MongoSubscriptionPlanRepository>();

            services.AddScoped<IPaidFileRepository, PaidFileRepository>();
            services.AddScoped<IPaidFileDownloadRepository, PaidFileDownloadRepository>();

            return services;
        }

        public static IServiceCollection AddExternalServices(this IServiceCollection services)
        {
            services.AddScoped<IBlobStorageService, BlobStorageService>();
            services.AddScoped<IFilePurchaseService, FilePurchaseService>();
            services.AddScoped<IStripeService, StripeService>();
            services.AddHttpClient<IBillingService, SmartBillService>();
            
            return services;
        }

        public static IServiceCollection AddMongoDatabase(this IServiceCollection services, IAppSettings settings)
        {
            // === MongoDB ===
            services.AddSingleton<IMongoClient>(sp =>
                new MongoClient(settings.MongoDb.ConnectionString));

            return services;
        }
    }
}
