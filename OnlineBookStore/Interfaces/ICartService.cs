using OnlineBookStore.Models;

namespace OnlineBookStore.Interfaces
{
    public interface ICartService
    {
        Task AddToCart(CartItem cartItem);
        Task<IEnumerable<CartItem>> GetCart(int userId);
        Task RemoveFromCart(int cartItemId);
    }
}