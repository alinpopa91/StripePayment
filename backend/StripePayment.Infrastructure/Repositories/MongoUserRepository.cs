using MongoDB.Driver;
using StripePayment.Domain.Entities;
using StripePayment.Domain.Interfaces;
using StripePaymentAPI.Domain.Interfaces.Repositories;

namespace StripePayment.Infrastructure.Repositories
{
    public class MongoUserRepository : IUserRepository
    {
        private readonly IMongoCollection<AppUser> _collection;

        public MongoUserRepository(IMongoClient client, IAppSettings appSettings)
        {
            var db = client.GetDatabase(appSettings.MongoDb.Database);
            _collection = db.GetCollection<AppUser>("Users");
        }

        public Task<AppUser?> GetByIdAsync(string id) =>
            _collection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public Task<List<AppUser>> GetAllAsync() =>
            _collection.Find(_ => true).ToListAsync();

        public Task UpdateAsync(AppUser user)
        {
            return _collection.ReplaceOneAsync(x => x.Id == user.Id, user);
        }

        public Task AddAsync(AppUser user)
        {
            return _collection.InsertOneAsync(user);
        }

    }

}
