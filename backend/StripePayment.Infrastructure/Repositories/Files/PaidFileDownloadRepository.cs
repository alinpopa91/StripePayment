using MongoDB.Driver;
using StripePayment.Domain.Entities;
using StripePayment.Domain.Interfaces;
using StripePayment.Domain.Interfaces.Repositories.Files;

namespace StripePayment.Infrastructure.Repositories.Files
{
    public class PaidFileDownloadRepository : IPaidFileDownloadRepository
    {
        private readonly IMongoCollection<PaidFileDownload> _collection;

        public PaidFileDownloadRepository(IMongoClient client, IAppSettings appSettings)
        {
            var db = client.GetDatabase(appSettings.MongoDb.Database);
            _collection = db.GetCollection<PaidFileDownload>("PaidFileDownloads");
        }

        public async Task AddAsync(PaidFileDownload download)
        {
            await _collection.InsertOneAsync(download);
        }

        public async Task<bool> HasDownloadedAsync(string userId, string fileId)
        {
            var filter = Builders<PaidFileDownload>.Filter.Eq(d => d.UserId, userId) &
                         Builders<PaidFileDownload>.Filter.Eq(d => d.FileId, fileId);
            return await _collection.Find(filter).AnyAsync();
        }
    }
}
