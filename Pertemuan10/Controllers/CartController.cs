using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Services;

namespace ShopEase.Controllers;

[Authorize(Policy = "CustomerOnly")]
public class CartController(AppDbContext db) : Controller
{
    [HttpGet("/cart")]
    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId()!.Value;
        var cart = await db.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .ThenInclude(p => p!.Category)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        var settings = await db.Settings.FirstOrDefaultAsync();

        var vm = new CartViewModel
        {
            IsCheckoutReady = settings?.IsCheckoutReady ?? false,
            Items = (cart?.Items ?? [])
                .OrderBy(i => i.CreatedAt)
                .Select(i =>
                {
                    var p = i.Product;
                    var unavailable = p is null || !p.IsActive || p.Category is null || !p.Category.IsActive || p.Stock <= 0;
                    var exceeds = !unavailable && i.Quantity > p!.Stock;
                    var priceChanged = !unavailable && i.UnitPriceSnapshot != p!.Price;
                    return new CartItemStatusViewModel
                    {
                        Item = i,
                        IsUnavailable = unavailable,
                        ExceedsStock = exceeds,
                        PriceChanged = priceChanged
                    };
                })
                .ToList()
        };

        return View(vm);
    }

    [HttpPost("/cart/add")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null)
    {
        if (quantity < 1) quantity = 1;

        var product = await db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive && p.Category != null && p.Category.IsActive);

        if (product is null)
        {
            TempData["Error"] = "Produk tidak ditemukan atau sedang tidak aktif.";
            return Redirect("/catalog");
        }

        if (product.Stock < quantity)
        {
            TempData["Error"] = $"Stok produk \"{product.Name}\" tidak mencukupi (tersisa {product.Stock}).";
            return Redirect($"/product/{product.Slug}");
        }

        var userId = User.GetUserId()!.Value;
        var cart = await db.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart is null)
        {
            cart = new Cart { UserId = userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
            db.Carts.Add(cart);
            await db.SaveChangesAsync();
        }

        var item = cart.Items.FirstOrDefault(i => i.ProductId == product.Id);
        if (item is null)
        {
            db.CartItems.Add(new CartItem
            {
                CartId = cart.Id,
                ProductId = product.Id,
                Quantity = quantity,
                UnitPriceSnapshot = product.Price,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }
        else
        {
            var newQty = item.Quantity + quantity;
            if (newQty > product.Stock)
            {
                TempData["Error"] = $"Total jumlah melebihi stok tersedia ({product.Stock}).";
                return Redirect($"/product/{product.Slug}");
            }
            item.Quantity = newQty;
            item.UpdatedAt = DateTime.UtcNow;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        TempData["Success"] = $"\"{product.Name}\" ditambahkan ke keranjang.";
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return Redirect("/cart");
    }

    [HttpPost("/cart/update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int itemId, int quantity)
    {
        var userId = User.GetUserId()!.Value;
        var item = await db.CartItems
            .Include(i => i.Cart)
            .Include(i => i.Product)
            .ThenInclude(p => p!.Category)
            .FirstOrDefaultAsync(i => i.Id == itemId && i.Cart != null && i.Cart.UserId == userId);

        if (item is null) return NotFound();

        if (quantity <= 0)
        {
            db.CartItems.Remove(item);
            await db.SaveChangesAsync();
            TempData["Success"] = "Produk dihapus dari keranjang.";
            return Redirect("/cart");
        }

        var p = item.Product;
        if (p is null || !p.IsActive || p.Category is null || !p.Category.IsActive)
        {
            TempData["Error"] = "Produk sudah tidak tersedia. Silakan hapus dari keranjang.";
            return Redirect("/cart");
        }

        if (quantity > p.Stock)
        {
            TempData["Error"] = $"Jumlah melebihi stok tersedia ({p.Stock}).";
            return Redirect("/cart");
        }

        item.Quantity = quantity;
        item.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        TempData["Success"] = "Jumlah produk di keranjang diperbarui.";
        return Redirect("/cart");
    }

    [HttpPost("/cart/remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int itemId)
    {
        var userId = User.GetUserId()!.Value;
        var item = await db.CartItems
            .Include(i => i.Cart)
            .FirstOrDefaultAsync(i => i.Id == itemId && i.Cart != null && i.Cart.UserId == userId);

        if (item is null) return NotFound();

        db.CartItems.Remove(item);
        await db.SaveChangesAsync();

        TempData["Success"] = "Produk dihapus dari keranjang.";
        return Redirect("/cart");
    }

    [HttpPost("/cart/sync-prices")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncPrices()
    {
        var userId = User.GetUserId()!.Value;
        var cart = await db.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart is not null)
        {
            foreach (var item in cart.Items)
            {
                if (item.Product is not null)
                {
                    item.UnitPriceSnapshot = item.Product.Price;
                    item.UpdatedAt = DateTime.UtcNow;
                }
            }
            cart.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            TempData["Success"] = "Harga keranjang telah diperbarui sesuai harga produk terbaru.";
        }

        return Redirect("/cart");
    }
}
