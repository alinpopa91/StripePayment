using StripePaymentAPI.Models;

namespace StripePaymentAPI.Domain.Interfaces.Repositories
{
    public interface IActivityLogRepository
    {
        Task AddAsync(ActivityLog log);
        Task<List<ActivityLog>> GetByUserAsync(string userId);
    }

}
