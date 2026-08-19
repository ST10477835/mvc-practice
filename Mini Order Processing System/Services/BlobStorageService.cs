using Azure.Storage.Blobs;

namespace Mini_Order_Processing_System.Services
{
    public class BlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;

        public BlobStorageService()
        {
            _blobServiceClient = new BlobServiceClient(
                "UseDevelopmentStorage=true"
            );
        }

        public async Task CreateContainerAsync()
        {
            BlobContainerClient container =
                _blobServiceClient.GetBlobContainerClient("orders");
            
            await container.CreateIfNotExistsAsync();
        }
    }
}
