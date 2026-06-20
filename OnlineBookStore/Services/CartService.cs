using OnlineBookStore.Interfaces;
using OnlineBookStore.Models;

namespace OnlineBookStore.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;

        public CartService(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task AddToCart(CartItem cartItem)
        {
            await _cartRepository.AddToCart(cartItem);
        }

        public async Task<IEnumerable<CartItem>> GetCart(int userId)
        {
            return await _cartRepository.GetCartItems(userId);
        }

        public async Task RemoveFromCart(int cartItemId)
        {
            var item = await _cartRepository.GetCartItemById(cartItemId);

            if (item == null)
            {
                throw new Exception("Cart Item Not Found");
            }

            await _cartRepository.RemoveFromCart(item);
        }
    }
}