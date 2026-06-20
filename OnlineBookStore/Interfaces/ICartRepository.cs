using OnlineBookStore.Models;

namespace OnlineBookStore.Interfaces
{
    public interface ICartRepository
    {
        Task AddToCart(CartItem cartItem);
        Task<IEnumerable<CartItem>> GetCartItems(int userId);
        Task<CartItem?> GetCartItemById(int id);
        Task RemoveFromCart(CartItem cartItem);
    }
}