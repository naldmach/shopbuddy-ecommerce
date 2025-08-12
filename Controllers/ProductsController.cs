using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopBuddy.Data;
using ShopBuddy.Models;
using ShopBuddy.Models.ViewModels;

namespace ShopBuddy.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ShopBuddyContext _context;

        public ProductsController(ShopBuddyContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index(string searchTerm, string category, int page = 1)
        {
            var query = _context.Products.Where(p => p.IsActive);

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm));
            }

            // Apply category filter
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(p => p.Category == category);
            }

            // Get total count for pagination
            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalItems / 12);

            // Apply pagination
            var products = await query
                .OrderBy(p => p.Name)
                .Skip((page - 1) * 12)
                .Take(12)
                .ToListAsync();

            // Get unique categories
            var categories = await _context.Products
                .Where(p => p.IsActive)
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            var viewModel = new ProductViewModel
            {
                Products = products,
                SearchTerm = searchTerm,
                Category = category,
                CurrentPage = page,
                TotalPages = totalPages,
                Categories = categories
            };

            return View(viewModel);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id && m.IsActive);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
