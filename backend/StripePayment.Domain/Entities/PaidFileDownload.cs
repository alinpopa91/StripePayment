using MongoDB.Bson.Serialization.Attributes;

namespace StripePayment.Domain.Entities
{
    public class PaidFileDownload
    {
        [BsonId]
        public string Id { get; set; }
        public string UserId { get; set; }
        public string FileId { get; set; }
        public string SessionId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
