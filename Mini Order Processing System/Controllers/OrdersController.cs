using Microsoft.AspNetCore.Mvc;
using Mini_Order_Processing_System.Services;
using Mini_Order_Processing_System.Models;

namespace Mini_Order_Processing_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : Controller
    {
        [HttpGet("queue")]
        public async Task<IActionResult> ReadQueue()
        {
            QueueStorageService queue = new QueueStorageService();
            string? message = await queue.ReceiveMessageAsync();

            if(message == null)
            {
                return NotFound("No messages in the queue");
            }

            return Ok(message);
        }
        [HttpGet("test")]
        public async Task<IActionResult> TestBlobStorage()
        {
            BlobStorageService blobStorage = new BlobStorageService();
            await blobStorage.CreateContainerAsync();
            return Ok("Blob container created");
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            return Ok("The Orders API is working!");
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder(Order order)
        {
            QueueStorageService queue = new QueueStorageService();

            await queue.CreateQueueAsync();

            await queue.SendMessageAsync("Process order 123");

            /*
             * OR 
             * var orderMessage = new 
             * {
             *      orderId = 123,
             *      userId = 3,
             *      amount = 500
             * };
             * 
             * string json = JsonSerializer.Serialize(orderMessage);
             * 
             * await queueClient.SendMessageAsync(json);
             */

            Console.WriteLine($"Received order for user {order.UserId}");
            return Ok(order);
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
