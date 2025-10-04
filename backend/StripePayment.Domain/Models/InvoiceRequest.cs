namespace StripePaymentAPI.Models
{
    public class InvoiceRequest
    {
        public BillingDetails Billing { get; set; }
        public string ProductName { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "RON";
    }

}
