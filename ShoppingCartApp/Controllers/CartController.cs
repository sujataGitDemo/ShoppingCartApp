using Microsoft.AspNetCore.Mvc;
using ShoppingCartApp.Data;
using ShoppingCartApp.Models;

namespace ShoppingCartApp.Controllers
{
    [ApiController]
    [Route("cart")]
    public class CartController:ControllerBase
    {
        private readonly AppDbContext _context;
        public CartController(AppDbContext context)
        {
            _context = context;
        }

        //create cart
        [HttpPost]
        public IActionResult CreateCart([FromBody] Cart cart)
        {
            _context.Carts.Add(cart);
            _context.SaveChanges();
            return Ok(cart);

        }

        [HttpGet("{userId}")]
        public IActionResult GetCart(int userId)
        {
            var cart = _context.Carts.FirstOrDefault(x => x.UserId == userId);
            if (cart == null)
                return NotFound("Cart not found");

            var items = _context.CartItems
             .Where(i => i.CartId == cart.Id)
             .ToList();

            return Ok(new
            {
                cart.Id,
                cart.UserId,
                Items = items
            });
        }
        // ADD ITEM TO CART
        [HttpPost("{cartId}/items")]
        public IActionResult AddItem(int cartId, [FromBody] CartItem item)
        {
            var cart = _context.Carts.FirstOrDefault(c => c.Id == cartId);

            if (cart == null)
                return NotFound("Cart not found");

            item.CartId = cartId;

            _context.CartItems.Add(item);
            _context.SaveChanges();

            return Ok(item);
        }
        // UPDATE CART
        [HttpPut("{userId}")]
        public IActionResult UpdateCart(int userId, [FromBody] Cart updatedCart)
        {
            var cart = _context.Carts
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
                return NotFound("Cart not found");

            cart.Items = updatedCart.Items;

            _context.SaveChanges();

            return Ok(cart);
        }

        // DELETE CART
        [HttpDelete("{cartId}")]
        public IActionResult DeleteCart(int cartId)
        {
            var cart = _context.Carts.FirstOrDefault(c => c.Id == cartId);

            if (cart == null)
                return NotFound();

            var items = _context.CartItems.Where(i => i.CartId == cartId).ToList();
            _context.CartItems.RemoveRange(items);

            _context.Carts.Remove(cart);
            _context.SaveChanges();

            return Ok("Deleted");
        }
    }
}
