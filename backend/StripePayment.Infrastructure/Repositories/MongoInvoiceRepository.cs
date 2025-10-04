using MongoDB.Bson;
using MongoDB.Driver;
using StripePayment.Domain.Entities;
using StripePayment.Domain.Interfaces;
using StripePaymentAPI.Domain.Entities;
using StripePaymentAPI.Domain.Interfaces.Repositories;
using StripePaymentAPI.Models;

namespace StripePayment.Infrastructure.Repositories
{
    public class MongoInvoiceRepository : IInvoiceRepository
    {
        private readonly IMongoCollection<StripeInvoice> _collection;
        private readonly IMongoCollection<BsonDocument> _rawSessions;

        public MongoInvoiceRepository(IMongoClient client, IAppSettings appSettings)
        {
            var db = client.GetDatabase(appSettings.MongoDb.Database);
            _collection = db.GetCollection<StripeInvoice>("Invoices");
            _rawSessions = db.GetCollection<BsonDocument>("RawSessions");
        }

        public Task AddAsync(StripeInvoice invoice) =>
            _collection.InsertOneAsync(invoice);

        public Task<List<StripeInvoice>> GetByCustomerIdAsync(string customerId) =>
            _collection.Find(x => x.CustomerId == customerId).ToListAsync();

        public Task AddRawSessionAsync(StripeSessionRaw session)
        {
            var doc = new BsonDocument
            {
                { "_id", session.Id },
                { "SessionId", session.SessionId },
                { "UserId", session.UserId },
                { "Type", session.Type },
                { "CreatedAt", session.CreatedAt },
                { "RawJson", new BsonDocument(session.RawJson) }
            };


            return _rawSessions.InsertOneAsync(doc);
        }

        public async Task<List<StripeSessionDto>> GetSessionsByUserAsync(string userId)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("UserId", userId);
            var sessions = await _rawSessions.Find(filter).ToListAsync();

            return sessions.Select(s => new StripeSessionDto
            {
                SessionId = s["SessionId"].AsString,
                Type = s.Contains("Type") ? s["Type"].AsString : "unknown",
                CreatedAt = s["CreatedAt"].ToUniversalTime()
            }).ToList();
        }


    }

}
