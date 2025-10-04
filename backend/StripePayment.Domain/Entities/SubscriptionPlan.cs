using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace StripePayment.Domain.Entities
{
    public class SubscriptionPlan
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("priceId")]
        public string PriceId { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("subscriptionLevel")]
        public int SubscriptionLevel { get; set; }

        [BsonElement("displayOrder")]
        public int DisplayOrder { get; set; }

        [BsonElement("interval")]
        public string Interval { get; set; }
    }



}
