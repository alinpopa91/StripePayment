using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using StripePayment.Domain.Interfaces;

namespace StripePayment.Core.Services
{
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _container;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;

        public BlobStorageService(IAppSettings settings)
        {
            var connectionString = settings.BlobStorage.ConnectionString;
            _containerName = settings.BlobStorage.ContainerName;

            _blobServiceClient = new BlobServiceClient(connectionString);
            _container = _blobServiceClient.GetBlobContainerClient(_containerName);
        }

        public async Task UploadAsync(string fileName, Stream stream)
        {
            await _container.CreateIfNotExistsAsync();
            var blob = _container.GetBlobClient(fileName);
            await blob.UploadAsync(stream, overwrite: true);
        }

        public async Task<Stream> DownloadAsync(string fileName)
        {
            var blob = _container.GetBlobClient(fileName);
            var response = await blob.DownloadAsync();
            return response.Value.Content;
        }

        public Uri GetFileUrl(string fileName)
        {
            return _container.GetBlobClient(fileName).Uri;
        }

        public async Task<Stream> GetFileAsStreamAsync(string blobPath)
        {
            var blobClient = _container.GetBlobClient(blobPath);

            if (!await blobClient.ExistsAsync())
                throw new FileNotFoundException($"Fișierul '{blobPath}' nu există în blob storage.");

            var response = await blobClient.DownloadAsync();
            return response.Value.Content;
        }

        public async Task<string> GetFileSasUrlAsync(string blobPath, TimeSpan validFor)
        {
            var blobClient = _container.GetBlobClient(blobPath);

            if (!await blobClient.ExistsAsync())
                throw new FileNotFoundException($"Fișierul '{blobPath}' nu există în blob storage.");

            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = _containerName,
                BlobName = blobPath,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.Add(validFor)
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            // ⚠️ Acest SAS necesită ca _blobServiceClient să aibă drepturi de semnare (Account Key)
            var sasUri = blobClient.GenerateSasUri(sasBuilder);
            return sasUri.ToString();
        }
    }
}
