using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;
using StripePaymentAPI.Interfaces;
using StripePayment.Domain.Models.External.SmartBill;
using StripePayment.Domain.Interfaces;
using StripePayment.Domain.Exceptions;

namespace StripePaymentAPI.Services
{
    public class SmartBillService : IBillingService
    {
        private readonly HttpClient _httpClient;
        private readonly string _email;
        private readonly string _token;
        //private readonly string _apiUrl;

        public SmartBillService(HttpClient httpClient, IAppSettings settings)
        {
            _httpClient = httpClient;
            _email = settings.SmartBillSettings.SmartBillEmail;
            _token = settings.SmartBillSettings.SmartBillApiToken;
            //_apiUrl = settings.SmartBillSettings.SmartBillApiUrl;
            ConfigureHttpClient();
        }

        private void ConfigureHttpClient()
        {
            _httpClient.BaseAddress = new Uri("https://ws.smartbill.ro/SBORO/api/");
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            var authString = $"{_email}:{_token}";
            var base64AuthString = Convert.ToBase64String(Encoding.UTF8.GetBytes(authString));
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", base64AuthString);
        }

        public async Task<SmartBillDocumentResponse> CreateEstimateAsync(SmartBillEstimateRequest request)
        {
            return await CreateDocumentAsync(request, "estimate");
        }

        public async Task<SmartBillDocumentResponse> CreateInvoiceAsync(SmartBillInvoiceRequest request)
        {
            return await CreateDocumentAsync(request, "invoice");
        }

        // Add these methods to Go4Projects.Infrastructure/External/SmartBillService.cs
        public async Task<SmartBillEmailResponse> SendInvoiceByEmailAsync(string seriesName, string number, string toEmail)
        {
            return await SendDocumentByEmailAsync(seriesName, number, toEmail, "factura");
        }

        public async Task<SmartBillEmailResponse> SendProformaByEmailAsync(string seriesName, string number, string toEmail)
        {
            return await SendDocumentByEmailAsync(seriesName, number, toEmail, "proforma");
        }

        private async Task<SmartBillEmailResponse> SendDocumentByEmailAsync(
            string seriesName,
            string number,
            string toEmail,
            string documentType)
        {
            try
            {
                var request = new SmartBillEmailRequest
                {
                    CompanyVatCode = "RO33581368", // Your company VAT
                    SeriesName = seriesName,
                    Number = number,
                    DocumentType = documentType,
                    ToEmail = toEmail,
                    Subject = Base64Encode($"Document {documentType} #{seriesName}{number}"),
                    BodyText = Base64Encode(@$"
                Bună ziua, <br><br>
                Atașat vă transmitem <b><i>document {documentType} #{seriesName}{number}</i></b> 
                emis în data de <i>{DateTime.Now:dd.MM.yyyy}</i>.<br><br>
                Mulțumim pentru colaborare!
            ")
                };

                var jsonContent = JsonSerializer.Serialize(request, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = false
                });

                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("document/send", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new SmartBillApiException(
                        $"SmartBill email API error: {response.StatusCode} - {ExtractErrorMessage(errorContent)}");
                }

                return await response.Content.ReadFromJsonAsync<SmartBillEmailResponse>();
            }
            catch (Exception ex)
            {
                throw new SmartBillApiException($"Failed to send {documentType} by email", ex);
            }
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        private async Task<SmartBillDocumentResponse> CreateDocumentAsync(
            SmartBillDocumentRequest request,
            string endpoint)
        {
            try
            {
                ValidateRequest(request);

                var jsonContent = JsonSerializer.Serialize(request, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = false,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                });

                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(endpoint, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new SmartBillApiException(
                        $"SmartBill API error ({endpoint}): {response.StatusCode} - {ExtractErrorMessage(errorContent)}");
                }

                return await ParseResponse(response);
            }
            catch (Exception ex)
            {
                throw new SmartBillApiException($"Failed to create {endpoint}: {ex.Message}", ex);
            }
        }

        private void ValidateRequest(SmartBillDocumentRequest request)
        {
            if (string.IsNullOrEmpty(request.CompanyVatCode))
                throw new ArgumentException("Company VAT code is required");

            if (request.Products == null || !request.Products.Any())
                throw new ArgumentException("At least one product is required");

            if (string.IsNullOrEmpty(request.SeriesName))
                throw new ArgumentException("Series name is required");
        }

        private string ExtractErrorMessage(string errorContent)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(errorContent);
                if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    return errorProp.GetString();
                return errorContent;
            }
            catch
            {
                return errorContent;
            }
        }

        private async Task<SmartBillDocumentResponse> ParseResponse(HttpResponseMessage response)
        {
            var responseJson = await response.Content.ReadAsStringAsync();

            try
            {
                return JsonSerializer.Deserialize<SmartBillDocumentResponse>(responseJson,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            }
            catch (Exception ex)
            {
                throw new SmartBillApiException(
                    $"Failed to parse SmartBill response: {ex.Message}\nResponse: {responseJson}", ex);
            }
        }
    }

}
