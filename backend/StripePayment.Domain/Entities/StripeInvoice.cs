namespace StripePayment.Domain.Entities
{
    public class StripeInvoice
    {
        public string Id { get; set; }  // MongoDB ID
        public string InvoiceId { get; set; }  // Stripe ID
        public string CustomerId { get; set; }
        public string SubscriptionId { get; set; }
        public long AmountDue { get; set; }
        public long AmountPaid { get; set; }
        public long AmountRemaining { get; set; }
        public string Currency { get; set; }
        public bool Paid { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
        public string HostedInvoiceUrl { get; set; }
        public string InvoicePdf { get; set; }
    }

}
