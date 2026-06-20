using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineBookStore.Models
{
    public class Cart
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public ICollection<CartItem>? CartItems { get; set; }
    }
}