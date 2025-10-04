// Go4Projects.Domain/Models/External/SmartBill/SmartBillContracts.cs
using System.Text.Json.Serialization;

namespace StripePayment.Domain.Models.External.SmartBill
{
    /// <summary>
    /// Base class for all SmartBill document requests
    /// </summary>
    public abstract class SmartBillDocumentRequest
    {
        [JsonPropertyName("companyVatCode")]
        public string CompanyVatCode { get; set; }

        [JsonPropertyName("client")]
        public ClientInfo Client { get; set; }

        [JsonPropertyName("issueDate")]
        public string IssueDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

        [JsonPropertyName("dueDate")]
        public string DueDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

        [JsonPropertyName("seriesName")]
        public string SeriesName { get; set; }

        [JsonPropertyName("products")]
        public List<ProductItem> Products { get; set; } = new();

        public class ClientInfo
        {
            [JsonPropertyName("name")]
            public string Name { get; set; }

            [JsonPropertyName("vatCode")]
            public string VatCode { get; set; }

            [JsonPropertyName("isTaxPayer")]
            public bool IsTaxPayer { get; set; } = true;

            [JsonPropertyName("address")]
            public string Address { get; set; }

            [JsonPropertyName("city")]
            public string City { get; set; }

            [JsonPropertyName("county")]
            public string County { get; set; }

            [JsonPropertyName("country")]
            public string Country { get; set; } = "Romania";

            [JsonPropertyName("email")]
            public string Email { get; set; }

            [JsonPropertyName("saveToDb")]
            public bool SaveToDb { get; set; } = false;
        }

        public class ProductItem
        {
            [JsonPropertyName("name")]
            public string Name { get; set; }

            [JsonPropertyName("code")]
            public string Code { get; set; }

            [JsonPropertyName("isDiscount")]
            public bool IsDiscount { get; set; } = false;

            [JsonPropertyName("measuringUnitName")]
            public string MeasuringUnitName { get; set; } = "buc";

            [JsonPropertyName("currency")]
            public string Currency { get; set; } = "RON";

            [JsonPropertyName("quantity")]
            public decimal Quantity { get; set; } = 1;

            [JsonPropertyName("price")]
            public decimal Price { get; set; }

            [JsonPropertyName("isTaxIncluded")]
            public bool IsTaxIncluded { get; set; } = true;

            [JsonPropertyName("taxName")]
            public string TaxName { get; set; } = "Normala";

            [JsonPropertyName("taxPercentage")]
            public decimal TaxPercentage { get; set; } = 19;

            [JsonPropertyName("saveToDb")]
            public bool SaveToDb { get; set; } = false;

            [JsonPropertyName("isService")]
            public bool IsService { get; set; } = false;
        }
    }

}