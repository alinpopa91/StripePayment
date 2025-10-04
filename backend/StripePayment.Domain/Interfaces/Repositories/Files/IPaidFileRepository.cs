using StripePayment.Domain.Entities;

namespace StripePayment.Domain.Interfaces.Repositories.Files
{
    public interface IPaidFileRepository
    {
        Task AddAsync(PaidFile file);
        Task<PaidFile?> GetByIdAsync(string id);
        Task<List<PaidFile>> GetAllAsync();
    }
}
