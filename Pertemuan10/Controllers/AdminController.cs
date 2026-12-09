using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Services;

namespace ShopEase.Controllers;

[Authorize(Policy = "AdminOnly")]
public class AdminController(AppDbContext db, FileUploadService uploadService) : Controller
{
    [HttpGet("/admin")]
    public async Task<IActionResult> Dashboard()
    {
        var settings = await db.Settings.FirstOrDefaultAsync();
        var reportableOrders = await db.Orders
            .Where(o => OrderStatuses.Reportable.Contains(o.Status))
            .ToListAsync();

        var paymentsToVerify = await db.Orders
            .Include(o => o.User)
            .Include(o => o.Payment)
            .Where(o => o.Status == OrderStatuses.WaitingVerification)
            .OrderBy(o => o.UpdatedAt)
            .Take(10)
            .ToListAsync();

        var recentOrders = await db.Orders
            .Include(o => o.User)
            .OrderByDescending(o => o.CreatedAt)
            .Take(8)
            .ToListAsync();

        var vm = new AdminDashboardViewModel
        {
            TotalProducts = await db.Products.CountAsync(),
            ActiveProducts = await db.Products.CountAsync(p => p.IsActive),
            TotalCustomers = await db.Users.CountAsync(u => u.Role == UserRoles.Customer),
            TotalOrders = await db.Orders.CountAsync(),
            WaitingVerificationCount = await db.Orders.CountAsync(o => o.Status == OrderStatuses.WaitingVerification),
            TotalSales = reportableOrders.Sum(o => o.Total),
            IsCheckoutReady = settings?.IsCheckoutReady ?? false,
            PaymentsToVerify = paymentsToVerify,
            RecentOrders = recentOrders
        };

        return View(vm);
    }

    // ==================== ORDERS ====================
    [HttpGet("/admin/orders")]
    public async Task<IActionResult> Orders(string? q, string? status)
    {
        var query = db.Orders
            .Include(o => o.User)
            .Include(o => o.Payment)
            .Include(o => o.Shipment)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(o =>
                o.OrderNumber.ToLower().Contains(term) ||
                (o.User != null && (o.User.Name.ToLower().Contains(term) || o.User.Email.ToLower().Contains(term))));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(o => o.Status == status);
        }

        var orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        ViewBag.Query = q;
        ViewBag.Status = status;
        return View(orders);
    }

    [HttpGet("/admin/orders/{id:int}")]
    public async Task<IActionResult> OrderDetail(int id)
    {
        var order = await db.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .Include(o => o.Payment).ThenInclude(p => p!.VerifiedByUser)
            .Include(o => o.Shipment).ThenInclude(s => s!.UpdatedByUser)
            .Include(o => o.StatusEvents.OrderByDescending(e => e.CreatedAt)).ThenInclude(e => e.ChangedByUser)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return NotFound();
        return View(order);
    }

    [HttpPost("/admin/orders/{id:int}/approve-payment")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApprovePayment(int id)
    {
        var order = await db.Orders.Include(o => o.Payment).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        if (order.Status != OrderStatuses.WaitingVerification)
        {
            TempData["Error"] = "Hanya pesanan berstatus Menunggu Verifikasi yang dapat disetujui.";
            return Redirect($"/admin/orders/{id}");
        }

        var adminId = User.GetUserId()!.Value;
        var now = DateTime.UtcNow;

        if (order.Payment is not null)
        {
            order.Payment.Status = PaymentStatuses.Approved;
            order.Payment.RejectionReason = null;
            order.Payment.VerifiedByUserId = adminId;
            order.Payment.VerifiedAt = now;
            order.Payment.UpdatedAt = now;
        }

        order.Status = OrderStatuses.Processing;
        order.UpdatedAt = now;

        db.OrderStatusEvents.Add(new OrderStatusEvent
        {
            OrderId = order.Id,
            FromStatus = OrderStatuses.WaitingVerification,
            ToStatus = OrderStatuses.Processing,
            ChangedByUserId = adminId,
            Note = "Pembayaran diverifikasi dan disetujui oleh admin.",
            CreatedAt = now
        });

        await db.SaveChangesAsync();
        TempData["Success"] = "Pembayaran disetujui. Status pesanan berubah menjadi Diproses.";
        return Redirect($"/admin/orders/{id}");
    }

    [HttpPost("/admin/orders/{id:int}/reject-payment")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectPayment(int id, string? rejectionReason)
    {
        var order = await db.Orders.Include(o => o.Payment).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        if (order.Status != OrderStatuses.WaitingVerification)
        {
            TempData["Error"] = "Hanya pesanan berstatus Menunggu Verifikasi yang dapat ditolak pembayarannya.";
            return Redirect($"/admin/orders/{id}");
        }

        if (string.IsNullOrWhiteSpace(rejectionReason))
        {
            TempData["Error"] = "Alasan penolakan wajib diisi.";
            return Redirect($"/admin/orders/{id}");
        }

        var adminId = User.GetUserId()!.Value;
        var now = DateTime.UtcNow;

        if (order.Payment is not null)
        {
            order.Payment.Status = PaymentStatuses.Rejected;
            order.Payment.RejectionReason = rejectionReason.Trim();
            order.Payment.VerifiedByUserId = adminId;
            order.Payment.VerifiedAt = now;
            order.Payment.UpdatedAt = now;
        }

        order.Status = OrderStatuses.PendingPayment;
        order.UpdatedAt = now;

        db.OrderStatusEvents.Add(new OrderStatusEvent
        {
            OrderId = order.Id,
            FromStatus = OrderStatuses.WaitingVerification,
            ToStatus = OrderStatuses.PendingPayment,
            ChangedByUserId = adminId,
            Note = $"Pembayaran ditolak: {rejectionReason.Trim()}",
            CreatedAt = now
        });

        await db.SaveChangesAsync();
        TempData["Success"] = "Pembayaran ditolak. Pesanan dikembalikan ke Menunggu Pembayaran agar customer dapat mengunggah ulang bukti.";
        return Redirect($"/admin/orders/{id}");
    }

    [HttpPost("/admin/orders/{id:int}/cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelOrder(int id, string? note)
    {
        var order = await db.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return NotFound();

        if (!OrderStatuses.Cancellable.Contains(order.Status))
        {
            TempData["Error"] = "Pesanan tidak dapat dibatalkan setelah pembayaran diverifikasi.";
            return Redirect($"/admin/orders/{id}");
        }

        var adminId = User.GetUserId()!.Value;
        var now = DateTime.UtcNow;
        var oldStatus = order.Status;

        foreach (var item in order.Items)
        {
            if (item.Product is not null)
            {
                item.Product.Stock += item.Quantity;
                item.Product.UpdatedAt = now;
            }
        }

        order.Status = OrderStatuses.Cancelled;
        order.UpdatedAt = now;

        db.OrderStatusEvents.Add(new OrderStatusEvent
        {
            OrderId = order.Id,
            FromStatus = oldStatus,
            ToStatus = OrderStatuses.Cancelled,
            ChangedByUserId = adminId,
            Note = string.IsNullOrWhiteSpace(note)
                ? "Pesanan dibatalkan oleh admin dan stok dikembalikan."
                : $"Pesanan dibatalkan oleh admin: {note.Trim()}",
            CreatedAt = now
        });

        await db.SaveChangesAsync();
        TempData["Success"] = "Pesanan dibatalkan dan stok produk telah dikembalikan.";
        return Redirect($"/admin/orders/{id}");
    }

    [HttpPost("/admin/orders/{id:int}/ship")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ShipOrder(int id, string? courier, string? trackingNumber)
    {
        var order = await db.Orders.Include(o => o.Shipment).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        if (order.Status != OrderStatuses.Processing)
        {
            TempData["Error"] = "Pengiriman hanya dapat diatur saat pesanan berstatus Diproses.";
            return Redirect($"/admin/orders/{id}");
        }

        if (string.IsNullOrWhiteSpace(courier) || string.IsNullOrWhiteSpace(trackingNumber))
        {
            TempData["Error"] = "Nama kurir dan nomor resi wajib diisi.";
            return Redirect($"/admin/orders/{id}");
        }

        var adminId = User.GetUserId()!.Value;
        var now = DateTime.UtcNow;

        var shipment = order.Shipment ?? new Shipment { OrderId = order.Id, CreatedAt = now };
        if (order.Shipment is null) db.Shipments.Add(shipment);

        shipment.Courier = courier.Trim();
        shipment.TrackingNumber = trackingNumber.Trim();
        shipment.ShippedAt = now;
        shipment.UpdatedByUserId = adminId;
        shipment.UpdatedAt = now;

        order.Status = OrderStatuses.Shipped;
        order.UpdatedAt = now;

        db.OrderStatusEvents.Add(new OrderStatusEvent
        {
            OrderId = order.Id,
            FromStatus = OrderStatuses.Processing,
            ToStatus = OrderStatuses.Shipped,
            ChangedByUserId = adminId,
            Note = $"Dikirim via {shipment.Courier} (Resi: {shipment.TrackingNumber}).",
            CreatedAt = now
        });

        await db.SaveChangesAsync();
        TempData["Success"] = "Informasi pengiriman disimpan. Status pesanan berubah menjadi Dikirim.";
        return Redirect($"/admin/orders/{id}");
    }

    [HttpPost("/admin/orders/{id:int}/complete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteOrder(int id)
    {
        var order = await db.Orders.Include(o => o.Shipment).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        if (order.Status != OrderStatuses.Shipped)
        {
            TempData["Error"] = "Pesanan hanya dapat diselesaikan saat berstatus Dikirim.";
            return Redirect($"/admin/orders/{id}");
        }

        var adminId = User.GetUserId()!.Value;
        var now = DateTime.UtcNow;

        if (order.Shipment is not null)
        {
            order.Shipment.CompletedAt = now;
            order.Shipment.UpdatedByUserId = adminId;
            order.Shipment.UpdatedAt = now;
        }

        order.Status = OrderStatuses.Completed;
        order.UpdatedAt = now;

        db.OrderStatusEvents.Add(new OrderStatusEvent
        {
            OrderId = order.Id,
            FromStatus = OrderStatuses.Shipped,
            ToStatus = OrderStatuses.Completed,
            ChangedByUserId = adminId,
            Note = "Pesanan ditandai selesai oleh admin.",
            CreatedAt = now
        });

        await db.SaveChangesAsync();
        TempData["Success"] = "Pesanan ditandai selesai.";
        return Redirect($"/admin/orders/{id}");
    }

    // ==================== PRODUCTS ====================
    [HttpGet("/admin/products")]
    public async Task<IActionResult> Products(string? q, int? categoryId, string? active)
    {
        var query = db.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term));
        }

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (active == "true") query = query.Where(p => p.IsActive);
        else if (active == "false") query = query.Where(p => !p.IsActive);

        ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.Query = q;
        ViewBag.CategoryId = categoryId;
        ViewBag.Active = active;

        var products = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return View(products);
    }

    [HttpGet("/admin/products/create")]
    public async Task<IActionResult> CreateProduct()
    {
        ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
        return View("ProductForm", new ProductFormViewModel());
    }

    [HttpPost("/admin/products/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
            return View("ProductForm", model);
        }

        string? imagePath = null;
        if (model.ImageFile is not null && model.ImageFile.Length > 0)
        {
            var (ok, path, error) = await uploadService.SaveImageAsync(model.ImageFile, "products");
            if (!ok)
            {
                ModelState.AddModelError(nameof(model.ImageFile), error ?? "Gagal mengunggah gambar.");
                ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
                return View("ProductForm", model);
            }
            imagePath = path;
        }

        var baseSlug = FormatHelper.Slugify(model.Name);
        var slug = baseSlug;
        var suffix = 2;
        while (await db.Products.AnyAsync(p => p.Slug == slug))
        {
            slug = $"{baseSlug}-{suffix++}";
        }

        db.Products.Add(new Product
        {
            CategoryId = model.CategoryId,
            Name = model.Name.Trim(),
            Slug = slug,
            Description = model.Description.Trim(),
            Price = model.Price,
            Stock = model.Stock,
            ImagePath = imagePath,
            PhotoCreditAuthor = model.PhotoCreditAuthor?.Trim(),
            PhotoCreditSource = model.PhotoCreditSource?.Trim(),
            PhotoCreditLicense = model.PhotoCreditLicense?.Trim(),
            IsFeatured = model.IsFeatured,
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        TempData["Success"] = "Produk baru berhasil ditambahkan.";
        return Redirect("/admin/products");
    }

    [HttpGet("/admin/products/{id:int}/edit")]
    public async Task<IActionResult> EditProduct(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();

        ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
        return View("ProductForm", new ProductFormViewModel
        {
            Id = p.Id,
            CategoryId = p.CategoryId,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            ExistingImagePath = p.ImagePath,
            PhotoCreditAuthor = p.PhotoCreditAuthor,
            PhotoCreditSource = p.PhotoCreditSource,
            PhotoCreditLicense = p.PhotoCreditLicense,
            IsFeatured = p.IsFeatured,
            IsActive = p.IsActive
        });
    }

    [HttpPost("/admin/products/{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(int id, ProductFormViewModel model)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();

        if (!ModelState.IsValid)
        {
            model.Id = id;
            model.ExistingImagePath = p.ImagePath;
            ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
            return View("ProductForm", model);
        }

        if (model.ImageFile is not null && model.ImageFile.Length > 0)
        {
            var (ok, path, error) = await uploadService.SaveImageAsync(model.ImageFile, "products");
            if (!ok)
            {
                ModelState.AddModelError(nameof(model.ImageFile), error ?? "Gagal mengunggah gambar.");
                model.Id = id;
                model.ExistingImagePath = p.ImagePath;
                ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
                return View("ProductForm", model);
            }
            uploadService.DeleteIfUploaded(p.ImagePath);
            p.ImagePath = path;
        }

        p.CategoryId = model.CategoryId;
        p.Name = model.Name.Trim();
        p.Description = model.Description.Trim();
        p.Price = model.Price;
        p.Stock = model.Stock;
        p.PhotoCreditAuthor = model.PhotoCreditAuthor?.Trim();
        p.PhotoCreditSource = model.PhotoCreditSource?.Trim();
        p.PhotoCreditLicense = model.PhotoCreditLicense?.Trim();
        p.IsFeatured = model.IsFeatured;
        p.IsActive = model.IsActive;
        p.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        TempData["Success"] = "Produk berhasil diperbarui.";
        return Redirect("/admin/products");
    }

    [HttpPost("/admin/products/{id:int}/toggle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleProduct(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();

        p.IsActive = !p.IsActive;
        p.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        TempData["Success"] = $"Produk \"{p.Name}\" kini {(p.IsActive ? "aktif" : "nonaktif")}.";
        return Redirect("/admin/products");
    }

    // ==================== CATEGORIES ====================
    [HttpGet("/admin/categories")]
    public async Task<IActionResult> Categories(string? q)
    {
        var query = db.Categories.Include(c => c.Products).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(term));
        }

        ViewBag.Query = q;
        var categories = await query.OrderBy(c => c.Name).ToListAsync();
        return View(categories);
    }

    [HttpGet("/admin/categories/create")]
    public IActionResult CreateCategory() => View("CategoryForm", new CategoryFormViewModel());

    [HttpPost("/admin/categories/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View("CategoryForm", model);

        var baseSlug = FormatHelper.Slugify(model.Name);
        var slug = baseSlug;
        var suffix = 2;
        while (await db.Categories.AnyAsync(c => c.Slug == slug))
        {
            slug = $"{baseSlug}-{suffix++}";
        }

        db.Categories.Add(new Category
        {
            Name = model.Name.Trim(),
            Slug = slug,
            Description = model.Description?.Trim(),
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        TempData["Success"] = "Kategori berhasil ditambahkan.";
        return Redirect("/admin/categories");
    }

    [HttpGet("/admin/categories/{id:int}/edit")]
    public async Task<IActionResult> EditCategory(int id)
    {
        var c = await db.Categories.FindAsync(id);
        if (c is null) return NotFound();

        return View("CategoryForm", new CategoryFormViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            IsActive = c.IsActive
        });
    }

    [HttpPost("/admin/categories/{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(int id, CategoryFormViewModel model)
    {
        var c = await db.Categories.FindAsync(id);
        if (c is null) return NotFound();

        if (!ModelState.IsValid)
        {
            model.Id = id;
            return View("CategoryForm", model);
        }

        c.Name = model.Name.Trim();
        c.Description = model.Description?.Trim();
        c.IsActive = model.IsActive;
        c.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        TempData["Success"] = "Kategori berhasil diperbarui.";
        return Redirect("/admin/categories");
    }

    [HttpPost("/admin/categories/{id:int}/toggle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleCategory(int id)
    {
        var c = await db.Categories.FindAsync(id);
        if (c is null) return NotFound();

        c.IsActive = !c.IsActive;
        c.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        TempData["Success"] = $"Kategori \"{c.Name}\" kini {(c.IsActive ? "aktif" : "nonaktif")}.";
        return Redirect("/admin/categories");
    }

    // ==================== CUSTOMERS ====================
    [HttpGet("/admin/customers")]
    public async Task<IActionResult> Customers(string? q)
    {
        var query = db.Users
            .Include(u => u.Orders)
            .Where(u => u.Role == UserRoles.Customer);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(u => u.Name.ToLower().Contains(term) || u.Email.ToLower().Contains(term));
        }

        ViewBag.Query = q;
        var customers = await query.OrderByDescending(u => u.CreatedAt).ToListAsync();
        return View(customers);
    }

    // ==================== REPORTS ====================
    [HttpGet("/admin/reports")]
    public async Task<IActionResult> Reports(DateTime? startDate, DateTime? endDate)
    {
        var end = (endDate ?? DateTime.UtcNow.AddHours(7)).Date;
        var start = (startDate ?? end.AddDays(-30)).Date;
        if (start > end) (start, end) = (end, start);

        var startUtc = start.AddHours(-7);
        var endUtcExclusive = end.AddDays(1).AddHours(-7);

        var orders = await db.Orders
            .Include(o => o.User)
            .Where(o => OrderStatuses.Reportable.Contains(o.Status)
                        && o.CreatedAt >= startUtc
                        && o.CreatedAt < endUtcExclusive)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(new AdminReportViewModel
        {
            StartDate = start,
            EndDate = end,
            OrderCount = orders.Count,
            TotalSales = orders.Sum(o => o.Total),
            TotalSubtotal = orders.Sum(o => o.Subtotal),
            TotalShipping = orders.Sum(o => o.ShippingCost),
            Orders = orders
        });
    }

    // ==================== SETTINGS ====================
    [HttpGet("/admin/settings")]
    public async Task<IActionResult> Settings()
    {
        var s = await db.Settings.FirstOrDefaultAsync();
        return View(new StoreSettingsViewModel
        {
            ShippingCost = s?.ShippingCost ?? 0m,
            PaymentInstructions = s?.PaymentInstructions ?? string.Empty,
            IsCheckoutReady = s?.IsCheckoutReady ?? false
        });
    }

    [HttpPost("/admin/settings")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Settings(StoreSettingsViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var s = await db.Settings.FirstOrDefaultAsync();
        if (s is null)
        {
            s = new Setting { Id = 1 };
            db.Settings.Add(s);
        }

        s.ShippingCost = model.ShippingCost;
        s.PaymentInstructions = (model.PaymentInstructions ?? string.Empty).Trim();
        s.IsCheckoutReady = !string.IsNullOrWhiteSpace(s.PaymentInstructions);
        s.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        TempData["Success"] = s.IsCheckoutReady
            ? "Pengaturan toko disimpan. Checkout kini AKTIF untuk customer."
            : "Pengaturan toko disimpan. Checkout masih NONAKTIF karena instruksi pembayaran kosong.";
        return Redirect("/admin/settings");
    }
}
