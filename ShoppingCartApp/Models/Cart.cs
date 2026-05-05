using System.ComponentModel.DataAnnotations;

namespace ShoppingCartApp.Models
{
    public class Cart
    {
        //cart Id
        [Key]

        public int Id { get; set; }
        // which user owns cart
        public int UserId { get; set; }

        // list of products in cart
        public List<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
