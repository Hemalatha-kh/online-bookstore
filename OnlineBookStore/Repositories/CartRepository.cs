using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data;
using OnlineBookStore.Interfaces;
using OnlineBookStore.Models;

namespace OnlineBookStore.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly ApplicationDbContext _context;

        public CartRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddToCart(CartItem cartItem)
        {
            await _context.CartItems.AddAsync(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CartItem>> GetCartItems(int userId)
        {
            return await _context.CartItems
                .Include(c => c.Book)
                .Include(c => c.Cart)
                .Where(c => c.Cart!.UserId == userId)
                .ToListAsync();
        }

        public async Task<CartItem?> GetCartItemById(int id)
        {
            return await _context.CartItems.FindAsync(id);
        }

        public async Task RemoveFromCart(CartItem cartItem)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }
    }
}