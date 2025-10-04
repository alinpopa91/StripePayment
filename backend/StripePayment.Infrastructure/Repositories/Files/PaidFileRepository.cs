using MongoDB.Driver;
using StripePayment.Domain.Entities;
using StripePayment.Domain.Interfaces;
using StripePayment.Domain.Interfaces.Repositories.Files;

namespace StripePayment.Infrastructure.Repositories.Files
{
    public class PaidFileRepository : IPaidFileRepository
    {
        private readonly IMongoCollection<PaidFile> _collection;

        public PaidFileRepository(IMongoClient client, IAppSettings appSettings)
        {
            var db = client.GetDatabase(appSettings.MongoDb.Database);
            _collection = db.GetCollection<PaidFile>("PaidFiles");
        }

        public async Task AddAsync(PaidFile file)
        {
            await _collection.InsertOneAsync(file);
        }

        public async Task<PaidFile?> GetByIdAsync(string id)
        {
            return await _collection.Find(f => f.DocumentId == id).FirstOrDefaultAsync();
        }

        public async Task<List<PaidFile>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }
    }
}
