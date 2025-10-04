using System.Text.Json.Serialization;

namespace StripePayment.Domain.Models.External.SmartBill
{
    /// <summary>
    /// Request for creating a regular invoice
    /// </summary>
    public class SmartBillInvoiceRequest : SmartBillDocumentRequest
    {
        [JsonPropertyName("isDraft")]
        public bool IsDraft { get; set; } = false;

        // Additional invoice-specific properties can be added here
    }
}
