using StripePayment.Domain.Entities;
using StripePayment.Domain.Interfaces;
using StripePayment.Domain.Interfaces.Repositories.Files;
using StripePaymentAPI.Domain.Interfaces.Repositories;
using StripePaymentAPI.Interfaces;

namespace StripePayment.Core.Services
{
    public class FilePurchaseService : IFilePurchaseService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPaidFileRepository _fileRepo;
        private readonly IPaidFileDownloadRepository _downloadRepo;
        private readonly IStripeService _stripeService;

        public FilePurchaseService(
            IUserRepository userRepository,
            IPaidFileRepository fileRepo,
            IPaidFileDownloadRepository downloadRepo,
            IStripeService stripeService)
        {
            _userRepository = userRepository;
            _fileRepo = fileRepo;
            _downloadRepo = downloadRepo;
            _stripeService = stripeService;
        }

        public async Task<List<PaidFile>> GetAvailableFilesAsync()
        {
            return await _fileRepo.GetAllAsync();
        }

        public async Task<string?> CreatePurchaseSessionAsync(string? userId, string fileId)
        {
            var file = await _fileRepo.GetByIdAsync(fileId);
            if (file == null) return null;

            AppUser? user = null;

            if (!string.IsNullOrWhiteSpace(userId))
                user = await _userRepository.GetByIdAsync(userId);

            var sessionUrl = await _stripeService.CreateFileDownloadPaymentAsync(user, file); // schimbăm aici
            return sessionUrl;
        }


        public async Task<(bool Success, byte[] FileContent, string FileName)> VerifyAndDownloadAsync(string sessionId)
        {
            return await _stripeService.VerifyFileDownloadSessionAsync(sessionId);
        }


    }
}
