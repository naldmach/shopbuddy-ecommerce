using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopBuddy.Data;
using ShopBuddy.Models;
using ShopBuddy.Models.ViewModels;

namespace ShopBuddy.Controllers
{
    public class CartController : Controller
    {
        private readonly ShopBuddyContext _context;

        public CartController(ShopBuddyContext context)
        {
            _context = context;
        }

        // GET: Cart
        public async Task<IActionResult> Index()
        {
            var sessionId = GetSessionId();
            var cartItems = await _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.SessionId == sessionId)
                .ToListAsync();

            var viewModel = CalculateCartTotals(cartItems);
            return View(viewModel);
        }

        // POST: Cart/AddToCart
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var sessionId = GetSessionId();
            var product = await _context.Products.FindAsync(productId);

            if (product == null)
            {
                return NotFound();
            }

            if (product.Stock < quantity)
            {
                TempData["ErrorMessage"] = "Not enough stock available.";
                return RedirectToAction("Details", "Products", new { id = productId });
            }

            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.SessionId == sessionId && ci.ProductId == productId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    SessionId = sessionId,
                    ProductId = productId,
                    Quantity = quantity
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Product added to cart successfully!";

            return RedirectToAction("Index");
        }

        // POST: Cart/UpdateQuantity
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId);

            if (cartItem == null)
            {
                return NotFound();
            }

            if (quantity <= 0)
            {
                _context.CartItems.Remove(cartItem);
            }
            else if (quantity > cartItem.Product.Stock)
            {
                TempData["ErrorMessage"] = "Not enough stock available.";
            }
            else
            {
                cartItem.Quantity = quantity;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // POST: Cart/RemoveFromCart
        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        // POST: Cart/ClearCart
        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            var sessionId = GetSessionId();
            var cartItems = await _context.CartItems
                .Where(ci => ci.SessionId == sessionId)
                .ToListAsync();

            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        private string GetSessionId()
        {
            var sessionId = HttpContext.Session.GetString("CartSessionId");
            if (string.IsNullOrEmpty(sessionId))
            {
                sessionId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString("CartSessionId", sessionId);
            }
            return sessionId;
        }

        private CartViewModel CalculateCartTotals(IEnumerable<CartItem> cartItems)
        {
            var subtotal = cartItems.Sum(ci => ci.Product.Price * ci.Quantity);
            var tax = subtotal * 0.08m; // 8% tax
            var shipping = subtotal > 50 ? 0 : 5.99m; // Free shipping over $50
            var total = subtotal + tax + shipping;

            return new CartViewModel
            {
                CartItems = cartItems,
                Subtotal = subtotal,
                Tax = tax,
                Shipping = shipping,
                Total = total,
                ItemCount = cartItems.Sum(ci => ci.Quantity)
            };
        }
    }
}
