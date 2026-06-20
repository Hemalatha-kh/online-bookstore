using OnlineBookStore.Models;

namespace OnlineBookStore.Interfaces
{
    public interface IOrderService
    {
        Task PlaceOrder(int userId);
        Task<IEnumerable<Order>> GetOrders(int userId);
    }
}