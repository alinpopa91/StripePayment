using MongoDB.Bson.Serialization.Attributes;
using StripePaymentAPI.Models;

namespace StripePayment.Domain.Entities
{
    public class AppUser
    {
        [BsonId]
        public string Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public List<string> Roles { get; set; }
        public string StripeCustomerId { get; set; }
        public string StripeSubscriptionId { get; set; }
        public string StripePriceId { get; set; }
        public BillingDetails BillingDetails { get; set; }
        public int Tokens { get; set; } = 0;
    }

}
