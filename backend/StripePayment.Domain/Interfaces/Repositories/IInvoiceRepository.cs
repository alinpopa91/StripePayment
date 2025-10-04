using StripePayment.Domain.Entities;
using StripePaymentAPI.Domain.Entities;
using StripePaymentAPI.Models;

namespace StripePaymentAPI.Domain.Interfaces.Repositories
{
    public interface IInvoiceRepository
    {
        Task AddAsync(StripeInvoice invoice);
        Task<List<StripeInvoice>> GetByCustomerIdAsync(string customerId);
        Task AddRawSessionAsync(StripeSessionRaw session);
        Task<List<StripeSessionDto>> GetSessionsByUserAsync(string userId);
    }
}
