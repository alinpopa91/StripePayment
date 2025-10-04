using System.Text.Json.Serialization;

namespace StripePayment.Domain.Models.External.SmartBill
{
    /// <summary>
    /// Response from SmartBill for document creation
    /// </summary>
    public class SmartBillDocumentResponse
    {
        [JsonPropertyName("number")]
        public string Number { get; set; }

        [JsonPropertyName("series")]
        public string Series { get; set; }

        [JsonPropertyName("url")]
        public string PdfUrl { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }
    }
}
