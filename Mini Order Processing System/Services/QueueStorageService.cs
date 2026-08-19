using Azure.Storage.Queues;
using Azure.Storage.Queues.Specialized;

namespace Mini_Order_Processing_System.Services
{
    public class QueueStorageService
    {
        private readonly QueueServiceClient _queueServiceClient;
        private readonly QueueClient _queueClient;

        public QueueStorageService()
        {
            _queueServiceClient = new QueueServiceClient(
                "UseDevelopmentStorage=true"
            );
            _queueClient = _queueServiceClient.GetQueueClient("order-processing");
        }

        public async Task CreateQueueAsync()
        {
            await _queueClient.CreateIfNotExistsAsync();
        }

        public async Task SendMessageAsync(string message)
        {
            await _queueClient.SendMessageAsync(message);
        }
        
        public async Task<string?> ReceiveMessageAsync()
        {
            var response = await _queueClient.ReceiveMessageAsync();

            if(response.Value == null)
            {
                return null;
            }

            await _queueClient.DeleteMessageAsync(
                response.Value.MessageId,
                response.Value.PopReceipt);

            return response.Value.MessageText;
        }
    }
}
