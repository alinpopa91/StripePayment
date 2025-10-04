using StripePayment.Domain.Entities;

namespace StripePaymentAPI.Domain.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<AppUser?> GetByIdAsync(string id);
        Task<List<AppUser>> GetAllAsync();
        Task UpdateAsync(AppUser user);
        Task AddAsync(AppUser user);
    }
}
