using MongoDB.Driver;
using StripePayment.Domain.Entities;
using StripePayment.Domain.Interfaces;
using StripePayment.Domain.Interfaces.Repositories;

namespace StripePayment.Infrastructure.Repositories
{
    public class MongoSubscriptionPlanRepository : ISubscriptionPlanRepository
    {
        private readonly IMongoCollection<SubscriptionPlan> _collection;


        public MongoSubscriptionPlanRepository(IMongoClient client, IAppSettings appSettings)
        {
            var db = client.GetDatabase(appSettings.MongoDb.Database);
            _collection = db.GetCollection<SubscriptionPlan>("SubscriptionPlans");
        }

        public async Task<SubscriptionPlan> GetByPriceIdAsync(string priceId)
        {
            return await _collection
                .Find(x => x.PriceId == priceId)
                .FirstOrDefaultAsync();
        }

        public async Task<List<SubscriptionPlan>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }
    }

}
