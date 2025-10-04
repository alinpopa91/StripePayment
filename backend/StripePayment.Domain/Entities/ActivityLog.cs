using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace StripePaymentAPI.Models
{
    public class ActivityLog
    {
        [BsonId]
        public string Id { get; set; }

        public string UserId { get; set; } // optional, null pentru sistem
        public string Type { get; set; } // ex: "subscription.created", "payment.onetime", "subscription.auto_cancelled"
        public string Details { get; set; } // liber, descriere umană
        public DateTime Timestamp { get; set; }

        public BsonDocument Context { get; set; } // optional, orice vrei (raw Stripe session, invoice etc)
    }

}
