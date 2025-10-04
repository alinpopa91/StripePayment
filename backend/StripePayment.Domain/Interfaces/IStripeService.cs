using Stripe;
using Stripe.Checkout;
using StripePayment.Domain.Entities;

namespace StripePaymentAPI.Interfaces
{
    public interface IStripeService
    {
        /// <summary>
        /// Creates a one-time Stripe payment session for a user, typically used for token purchases.
        /// </summary>
        /// <param name="userId">The ID of the user initiating the payment.</param>
        /// <param name="amount">The amount to be paid.</param>
        /// <param name="currency">The currency in which the payment is made.</param>
        /// <param name="tokens">Optional: Number of tokens associated with the payment.</param>
        /// <returns>Stripe Checkout session URL for completing the payment.</returns>
        Task<string> CreateOneTimePaymentAsync(string userId, decimal amount, string currency, int tokens = 0);

        /// <summary>
        /// Verifies a Stripe Checkout session to confirm successful payment.
        /// </summary>
        /// <param name="sessionId">The Stripe session ID to be verified.</param>
        /// <returns>True if the session is valid and payment was successful; otherwise, false.</returns>
        Task<bool> VerifyCheckoutSessionAsync(string sessionId);

        /// <summary>
        /// Retrieves the active Stripe subscription details for a specific user.
        /// </summary>
        /// <param name="userId">The user ID whose subscription is being requested.</param>
        /// <returns>Stripe Subscription object or null if no active subscription exists.</returns>
        Task<object> GetSubscriptionAsync(string userId);

        /// <summary>
        /// Creates a recurring Stripe subscription for the given user using a specific price ID.
        /// </summary>
        /// <param name="userId">The user ID for whom the subscription is created.</param>
        /// <param name="priceId">The Stripe price ID associated with the plan.</param>
        /// <returns>The Stripe Checkout session URL for completing the subscription process.</returns>
        Task<string> CreateSubscriptionAsync(string userId, string priceId);

        /// <summary>
        /// Creates a recurring Stripe subscription with trial for the given user using a specific price ID.
        /// </summary>
        /// <param name="userId">The user ID for whom the subscription is created.</param>
        /// <param name="priceId">The Stripe price ID associated with the plan.</param>
        /// <returns></returns>
        Task<string> CreateSubscriptionWithTrialAsync(string userId, string priceId);

        /// <summary>
        /// Retrieves all invoices issued to a specific Stripe customer.
        /// </summary>
        /// <param name="stripeCustomerId">The Stripe customer ID.</param>
        /// <returns>List of Stripe invoices associated with the customer.</returns>
        Task<List<Invoice>> GetUserInvoicesAsync(string stripeCustomerId);

        /// <summary>
        /// Retrieves all one-time payment intents for a specific Stripe customer.
        /// </summary>
        /// <param name="stripeCustomerId">The Stripe customer ID.</param>
        /// <returns>List of one-time Stripe PaymentIntent records.</returns>
        Task<List<PaymentIntent>> GetOneTimePaymentsAsync(string stripeCustomerId);

        /// <summary>
        /// Creates a Stripe Checkout session specifically for downloading a digital file.
        /// </summary>
        /// <param name="userId">The user ID initiating the download (can be null for guest users).</param>
        /// <param name="customerId">The Stripe customer ID (may be auto-created if not supplied).</param>
        /// <returns>The Stripe Checkout session URL for file payment.</returns>
        Task<string> CreateDownloadPaymentSessionAsync(string userId, string customerId);

        /// <summary>
        /// Cancels an active Stripe subscription for a user.
        /// </summary>
        /// <param name="subscriptionId">The ID of the Stripe subscription to cancel.</param>
        /// <param name="userId">The user ID associated with the subscription.</param>
        /// <param name="reason">Optional: Reason for cancellation (default: "user_cancel").</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task CancelSubscriptionAsync(string subscriptionId, string userId, string reason = "user_cancel");

        /// <summary>
        /// Retrieves a specific Stripe Checkout session by ID.
        /// </summary>
        /// <param name="sessionId">The ID of the Stripe session.</param>
        /// <param name="userId">The ID of the user making the request.</param>
        /// <returns>The Stripe session object.</returns>
        Task<Session> GetCheckoutSessionAsync(string sessionId, string userId);

        /// <summary>
        /// Retrieves a Stripe subscription object by its ID.
        /// </summary>
        /// <param name="subscriptionId">The Stripe subscription ID.</param>
        /// <returns>The Stripe Subscription object if found; otherwise, null.</returns>
        Task<Subscription?> GetSubscriptionByIdAsync(string subscriptionId);

        /// <summary>
        /// Creates a payment session in Stripe for downloading a file. Associates metadata to identify the file.
        /// </summary>
        /// <param name="user">The AppUser object (can be null for guest users).</param>
        /// <param name="file">The file to be downloaded upon successful payment.</param>
        /// <returns>The Stripe Checkout session URL.</returns>
        Task<string> CreateFileDownloadPaymentAsync(AppUser? user, PaidFile file);

        /// <summary>
        /// Verifies a file download Stripe Checkout session and returns the file contents.
        /// </summary>
        /// <param name="sessionId">The Stripe Checkout session ID used for file download payment.</param>
        /// <returns>Tuple containing success flag, file content as byte array, and file name.</returns>
        Task<(bool Success, byte[] FileContent, string FileName)> VerifyFileDownloadSessionAsync(string sessionId);
    }


}
