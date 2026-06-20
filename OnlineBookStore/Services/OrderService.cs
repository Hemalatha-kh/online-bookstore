using OnlineBookStore.Interfaces;
using OnlineBookStore.Models;

namespace OnlineBookStore.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task PlaceOrder(int userId)
        {
            Order order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalAmount = 0
            };

            await _orderRepository.AddOrder(order);
        }

        public async Task<IEnumerable<Order>> GetOrders(int userId)
        {
            return await _orderRepository.GetOrdersByUserId(userId);
        }
    }
}