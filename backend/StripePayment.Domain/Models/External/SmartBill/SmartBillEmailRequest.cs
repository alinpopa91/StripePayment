using System.Text.Json.Serialization;

namespace StripePayment.Domain.Models.External.SmartBill
{
    /// <summary>
    /// Request contract for sending documents via email through SmartBill API
    /// </summary>
    public class SmartBillEmailRequest
    {
        /// <summary>
        /// Company VAT code (CIF)
        /// </summary>
        [JsonPropertyName("companyVatCode")]
        public string CompanyVatCode { get; set; }

        /// <summary>
        /// Document series name (e.g., "FV" for invoices)
        /// </summary>
        [JsonPropertyName("seriesName")]
        public string SeriesName { get; set; }

        /// <summary>
        /// Document number (without series)
        /// </summary>
        [JsonPropertyName("number")]
        public string Number { get; set; }

        /// <summary>
        /// Document type ("factura" or "proforma")
        /// </summary>
        [JsonPropertyName("type")]
        public string DocumentType { get; set; }

        /// <summary>
        /// Email subject (Base64 encoded)
        /// </summary>
        [JsonPropertyName("subject")]
        public string Subject { get; set; }

        /// <summary>
        /// Recipient email address
        /// </summary>
        [JsonPropertyName("to")]
        public string ToEmail { get; set; }

        /// <summary>
        /// Email body content (Base64 encoded HTML)
        /// </summary>
        [JsonPropertyName("bodyText")]
        public string BodyText { get; set; }

        /// <summary>
        /// CC recipient (optional)
        /// </summary>
        [JsonPropertyName("cc")]
        public string CcEmail { get; set; }

        /// <summary>
        /// BCC recipient (optional)
        /// </summary>
        [JsonPropertyName("bcc")]
        public string BccEmail { get; set; }

        /// <summary>
        /// Language ("RO" or "EN") - optional
        /// </summary>
        [JsonPropertyName("language")]
        public string Language { get; set; } = "RO";
    }
}
