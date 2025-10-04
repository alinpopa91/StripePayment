using StripePayment.Domain.Entities;

namespace StripePayment.Domain.Interfaces.Repositories.Files
{
    public interface IPaidFileDownloadRepository
    {
        Task AddAsync(PaidFileDownload download);
        Task<bool> HasDownloadedAsync(string userId, string fileId);
    }
}
