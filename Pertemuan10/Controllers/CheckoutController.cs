using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Services;

namespace ShopEase.Controllers;

[Authorize(Policy = "CustomerOnly")]
public class CheckoutController(AppDbContext db) : Controller
{
    [HttpGet("/checkout")]
    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId()!.Value;
        var cart = await db.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .ThenInclude(p => p!.Category)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart is null || cart.Items.Count == 0)
        {
            TempData["Error"] = "Keranjang Anda masih kosong.";
            return Redirect("/cart");
        }

        var itemStatuses = cart.Items.Select(i =>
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
        }).ToList();

        if (itemStatuses.Any(x => x.PriceChanged || x.IsUnavailable || x.ExceedsStock))
        {
            TempData["Error"] = "Terdapat perubahan harga atau ketersediaan produk di keranjang. Silakan tinjau dan perbarui keranjang terlebih dahulu.";
            return Redirect("/cart");
        }

        var settings = await db.Settings.FirstOrDefaultAsync();
        var addresses = await db.Addresses
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsPrimary)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync();

        var vm = new CheckoutViewModel
        {
            Items = itemStatuses,
            Addresses = addresses,
            SelectedAddressId = addresses.FirstOrDefault(a => a.IsPrimary)?.Id ?? addresses.FirstOrDefault()?.Id,
            Subtotal = itemStatuses.Sum(x => x.LineSubtotal),
            ShippingCost = settings?.ShippingCost ?? 0m,
            IsCheckoutReady = settings?.IsCheckoutReady ?? false,
            PaymentInstructions = settings?.PaymentInstructions ?? string.Empty
        };

        return View(vm);
    }

    [HttpPost("/checkout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(int addressId)
    {
        var userId = User.GetUserId()!.Value;
        var settings = await db.Settings.FirstOrDefaultAsync();
        if (settings is null || !settings.IsCheckoutReady || string.IsNullOrWhiteSpace(settings.PaymentInstructions))
        {
            TempData["Error"] = "Checkout belum tersedia karena admin belum mengisi instruksi pembayaran di Store Settings.";
            return Redirect("/checkout");
        }

        var address = await db.Addresses.FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
        if (address is null)
        {
            TempData["Error"] = "Silakan pilih alamat pengiriman yang valid.";
            return Redirect("/checkout");
        }

        await using var tx = await db.Database.BeginTransactionAsync();

        var cart = await db.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .ThenInclude(p => p!.Category)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart is null || cart.Items.Count == 0)
        {
            TempData["Error"] = "Keranjang Anda kosong.";
            return Redirect("/cart");
        }

        foreach (var item in cart.Items)
        {
            var p = item.Product;
            if (p is null || !p.IsActive || p.Category is null || !p.Category.IsActive)
            {
                TempData["Error"] = $"Produk \"{p?.Name ?? "tidak dikenal"}\" sudah tidak tersedia. Silakan perbarui keranjang.";
                return Redirect("/cart");
            }
            if (p.Price != item.UnitPriceSnapshot)
            {
                TempData["Error"] = $"Harga produk \"{p.Name}\" telah berubah. Silakan tinjau dan perbarui keranjang.";
                return Redirect("/cart");
            }
            if (item.Quantity > p.Stock)
            {
                TempData["Error"] = $"Stok produk \"{p.Name}\" tidak mencukupi (tersisa {p.Stock}).";
                return Redirect("/cart");
            }
        }

        var subtotal = cart.Items.Sum(i => i.UnitPriceSnapshot * i.Quantity);
        var shipping = settings.ShippingCost;
        var now = DateTime.UtcNow;

        var orderNumber = $"SE-{now:yyyyMMdd}-{Random.Shared.Next(100000, 999999)}";
        while (await db.Orders.AnyAsync(o => o.OrderNumber == orderNumber))
        {
            orderNumber = $"SE-{now:yyyyMMdd}-{Random.Shared.Next(100000, 999999)}";
        }

        var order = new Order
        {
            OrderNumber = orderNumber,
            UserId = userId,
            Status = OrderStatuses.PendingPayment,
            ShippingLabel = address.Label,
            ShippingRecipientName = address.RecipientName,
            ShippingPhone = address.Phone,
            ShippingAddressLine = address.AddressLine,
            ShippingCity = address.City,
            ShippingProvince = address.Province,
            ShippingPostalCode = address.PostalCode,
            Subtotal = subtotal,
            ShippingCost = shipping,
            Total = subtotal + shipping,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        foreach (var item in cart.Items)
        {
            var product = item.Product!;
            product.Stock -= item.Quantity;
            product.UpdatedAt = now;

            db.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                ProductNameSnapshot = product.Name,
                UnitPriceSnapshot = item.UnitPriceSnapshot,
                Quantity = item.Quantity,
                LineTotal = item.UnitPriceSnapshot * item.Quantity
            });
        }

        db.Payments.Add(new Payment
        {
            OrderId = order.Id,
            Status = PaymentStatuses.Pending,
            CreatedAt = now,
            UpdatedAt = now
        });

        db.Shipments.Add(new Shipment
        {
            OrderId = order.Id,
            CreatedAt = now,
            UpdatedAt = now
        });

        db.OrderStatusEvents.Add(new OrderStatusEvent
        {
            OrderId = order.Id,
            FromStatus = null,
            ToStatus = OrderStatuses.PendingPayment,
            ChangedByUserId = userId,
            Note = "Pesanan dibuat oleh customer.",
            CreatedAt = now
        });

        db.CartItems.RemoveRange(cart.Items);
        cart.UpdatedAt = now;

        await db.SaveChangesAsync();
        await tx.CommitAsync();

        TempData["Success"] = $"Pesanan {order.OrderNumber} berhasil dibuat! Silakan lakukan pembayaran dan unggah bukti pembayaran.";
        return Redirect($"/orders/{order.Id}");
    }
}
