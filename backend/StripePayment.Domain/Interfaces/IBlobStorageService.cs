namespace StripePayment.Domain.Interfaces
{
    public interface IBlobStorageService
    {
        /// <summary>
        /// Uploads a stream to Azure Blob Storage with the specified file name.
        /// </summary>
        /// <param name="fileName">The name (or path) of the blob to be created or overwritten.</param>
        /// <param name="stream">The data stream to upload.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task UploadAsync(string fileName, Stream stream);

        /// <summary>
        /// Downloads a file from Azure Blob Storage by its name.
        /// </summary>
        /// <param name="fileName">The name of the blob to download.</param>
        /// <returns>A stream containing the file content.</returns>
        Task<Stream> DownloadAsync(string fileName);

        /// <summary>
        /// Retrieves a direct public URI to a blob (only works for publicly accessible containers).
        /// </summary>
        /// <param name="fileName">The name of the blob.</param>
        /// <returns>The URI of the blob.</returns>
        Uri GetFileUrl(string fileName);

        /// <summary>
        /// Retrieves a blob's content as a stream. Throws if the file does not exist.
        /// </summary>
        /// <param name="blobPath">The path or name of the blob inside the container.</param>
        /// <returns>Stream containing the blob content.</returns>
        Task<Stream> GetFileAsStreamAsync(string blobPath);

        /// <summary>
        /// Generates a time-limited SAS URL for secure, temporary access to a blob.
        /// </summary>
        /// <param name="blobPath">The path or name of the blob inside the container.</param>
        /// <param name="validFor">The duration for which the SAS token will remain valid.</param>
        /// <returns>The full URL including the SAS token for accessing the blob.</returns>
        Task<string> GetFileSasUrlAsync(string blobPath, TimeSpan validFor);
    }

}
