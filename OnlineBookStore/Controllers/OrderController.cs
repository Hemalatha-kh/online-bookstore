using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Interfaces;

namespace OnlineBookStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("place/{userId}")]
        public async Task<IActionResult> PlaceOrder(int userId)
        {
            await _orderService.PlaceOrder(userId);

            return Ok("Order Placed Successfully");
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetOrders(int userId)
        {
            return Ok(await _orderService.GetOrders(userId));
        }
    }
}