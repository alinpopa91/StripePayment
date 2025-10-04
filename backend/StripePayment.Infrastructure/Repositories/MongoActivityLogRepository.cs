using MongoDB.Driver;
using StripePayment.Domain.Interfaces;
using StripePaymentAPI.Domain.Interfaces.Repositories;
using StripePaymentAPI.Models;

namespace StripePayment.Infrastructure.Repositories
{
    public class MongoActivityLogRepository : IActivityLogRepository
    {
        private readonly IMongoCollection<ActivityLog> _collection;
        private readonly IAppSettings _appSettings;

        public MongoActivityLogRepository(IMongoClient client, IAppSettings appSettings)
        {
            _appSettings = appSettings;
            var db = client.GetDatabase(appSettings.MongoDb.Database);
            _collection = db.GetCollection<ActivityLog>("ActivityLogs");
        }

        public Task AddAsync(ActivityLog log)
            => _collection.InsertOneAsync(log);

        public Task<List<ActivityLog>> GetByUserAsync(string userId)
        {
            var filter = Builders<ActivityLog>.Filter.Eq(l => l.UserId, userId);
            return _collection.Find(filter).SortByDescending(l => l.Timestamp).ToListAsync();
        }
    }

}
