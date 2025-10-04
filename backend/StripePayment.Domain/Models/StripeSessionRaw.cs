using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace StripePaymentAPI.Models
{
    public class StripeSessionRaw
    {
        [BsonId]
        public string Id { get; set; }
        public string UserId { get; set; }
        public string SessionId { get; set; }
        public string Type { get; set; }
        public BsonDocument RawJson { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
