namespace StripePaymentAPI.Domain.Entities
{
    public class StripeSessionDto
    {
        public string SessionId { get; set; }
        public string Type { get; set; } // "one-time" sau "subscription"
        public DateTime CreatedAt { get; set; }
    }
}
