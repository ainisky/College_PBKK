using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Data;
using ShopEase.Models;

namespace ShopEase.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        var activeCategories = await db.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

        var activeProductsQuery = db.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.Category != null && p.Category.IsActive);

        var featured = await activeProductsQuery
            .Where(p => p.IsFeatured)
            .OrderByDescending(p => p.CreatedAt)
            .Take(5)
            .ToListAsync();

        if (featured.Count == 0)
        {
            featured = await activeProductsQuery
                .OrderByDescending(p => p.CreatedAt)
                .Take(3)
                .ToListAsync();
        }

        var latest = await activeProductsQuery
            .OrderByDescending(p => p.CreatedAt)
            .Take(8)
            .ToListAsync();

        return View(new HomeViewModel
        {
            FeaturedProducts = featured,
            Categories = activeCategories,
            LatestProducts = latest
        });
    }

    [HttpGet("/catalog")]
    public async Task<IActionResult> Catalog(string? q, int? categoryId, string? sort, int page = 1)
    {
        const int pageSize = 8;
        if (page < 1) page = 1;

        var categories = await db.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

        var query = db.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.Category != null && p.Category.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        query = sort switch
        {
            "price_asc" => query.OrderBy(p => (double)p.Price),
            "price_desc" => query.OrderByDescending(p => (double)p.Price),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        if (page > totalPages) page = totalPages;

        var products = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return View(new CatalogViewModel
        {
            Products = products,
            Categories = categories,
            Query = q,
            CategoryId = categoryId,
            Sort = sort,
            Page = page,
            TotalPages = totalPages,
            TotalCount = totalCount
        });
    }

    [HttpGet("/product/{slug}")]
    public async Task<IActionResult> ProductDetail(string slug)
    {
        var product = await db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsActive && p.Category != null && p.Category.IsActive);

        if (product is null)
            return NotFound();

        return View(product);
    }

    [HttpGet("/about")]
    public IActionResult About() => View();

    [HttpGet("/contact")]
    public IActionResult Contact() => View();

    [HttpGet("/photo-credits")]
    public async Task<IActionResult> PhotoCredits()
    {
        var products = await db.Products
            .Include(p => p.Category)
            .Where(p => !string.IsNullOrEmpty(p.ImagePath))
            .OrderBy(p => p.Name)
            .ToListAsync();

        return View(products);
    }

    [HttpGet("/access-denied")]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
