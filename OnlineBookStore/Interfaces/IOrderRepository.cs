using OnlineBookStore.Models;

namespace OnlineBookStore.Interfaces
{
    public interface IOrderRepository
    {
        Task AddOrder(Order order);
        Task<IEnumerable<Order>> GetOrdersByUserId(int userId);
    }
}