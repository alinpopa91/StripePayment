using StripePayment.Domain.Entities;

namespace StripePayment.Domain.Interfaces
{
    public interface IFilePurchaseService
    {
        /// <summary>
        /// Retrieves a list of all available files that can be purchased and downloaded.
        /// </summary>
        /// <returns>List of available <see cref="PaidFile"/> items.</returns>
        Task<List<PaidFile>> GetAvailableFilesAsync();

        /// <summary>
        /// Creates a Stripe Checkout session to initiate a payment for file download.
        /// </summary>
        /// <param name="userId">The user ID if available (null for guests).</param>
        /// <param name="fileId">The ID of the file being purchased.</param>
        /// <returns>Stripe Checkout URL or null if the file/user was not found.</returns>
        Task<string?> CreatePurchaseSessionAsync(string? userId, string fileId);

        /// <summary>
        /// Verifies the validity and payment status of a Stripe Checkout session, then retrieves the file content.
        /// </summary>
        /// <param name="sessionId">The ID of the Stripe Checkout session.</param>
        /// <returns>Tuple containing success flag, file content, and file name if successful.</returns>
        Task<(bool Success, byte[] FileContent, string FileName)> VerifyAndDownloadAsync(string sessionId);
    }

}
