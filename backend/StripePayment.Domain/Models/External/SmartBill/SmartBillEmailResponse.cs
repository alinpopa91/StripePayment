using System.Text.Json.Serialization;

namespace StripePayment.Domain.Models.External.SmartBill
{
    /// <summary>
    /// Response contract for email sending operations
    /// </summary>
    public class SmartBillEmailResponse
    {
        /// <summary>
        /// Operation status ("success" or "error")
        /// </summary>
        [JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// Detailed message from SmartBill
        /// </summary>
        [JsonPropertyName("message")]
        public string Message { get; set; }

        /// <summary>
        /// Additional error details (when status is "error")
        /// </summary>
        [JsonPropertyName("error")]
        public string ErrorDetails { get; set; }

        /// <summary>
        /// Timestamp of the operation
        /// </summary>
        [JsonPropertyName("timestamp")]
        public string Timestamp { get; set; }
    }
}
