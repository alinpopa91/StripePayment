using StripePayment.Domain.Entities;

namespace StripePayment.Domain.Interfaces.Repositories
{
    public interface ISubscriptionPlanRepository
    {
        Task<SubscriptionPlan> GetByPriceIdAsync(string priceId);
        Task<List<SubscriptionPlan>> GetAllAsync();
    }

}
