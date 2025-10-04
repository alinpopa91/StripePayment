using StripePayment.Domain.Models.External.SmartBill;

namespace StripePaymentAPI.Interfaces
{
    public interface IBillingService
    {
        /// <summary>
        /// Creates a proforma invoice (estimate) in SmartBill
        /// </summary>
        Task<SmartBillDocumentResponse> CreateEstimateAsync(SmartBillEstimateRequest request);

        /// <summary>
        /// Creates a regular invoice in SmartBill
        /// </summary>
        Task<SmartBillDocumentResponse> CreateInvoiceAsync(SmartBillInvoiceRequest request);

        // New email methods
        Task<SmartBillEmailResponse> SendInvoiceByEmailAsync(string seriesName, string number, string toEmail);
        Task<SmartBillEmailResponse> SendProformaByEmailAsync(string seriesName, string number, string toEmail);
    }

}
