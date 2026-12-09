using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Services;

namespace ShopEase.Controllers;

[Authorize(Policy = "CustomerOnly")]
public class OrdersController(AppDbContext db, FileUploadService uploadService) : Controller
{
    [HttpGet("/orders")]
    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId()!.Value;
        var orders = await db.Orders
            .Include(o => o.Payment)
            .Include(o => o.Shipment)
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(orders);
    }

    [HttpGet("/orders/{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var userId = User.GetUserId()!.Value;
        var order = await db.Orders
            .Include(o => o.Items)
            .Include(o => o.Payment)
            .Include(o => o.Shipment)
            .Include(o => o.StatusEvents.OrderByDescending(e => e.CreatedAt))
            .ThenInclude(e => e.ChangedByUser)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order is null) return NotFound();

        var settings = await db.Settings.FirstOrDefaultAsync();
        ViewBag.PaymentInstructions = settings?.PaymentInstructions ?? string.Empty;

        return View(order);
    }

    [HttpPost("/orders/{id:int}/upload-proof")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadProof(int id, IFormFile? proofFile)
    {
        var userId = User.GetUserId()!.Value;
        var order = await db.Orders
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order is null) return NotFound();

        if (order.Status != OrderStatuses.PendingPayment)
        {
            TempData["Error"] = "Bukti pembayaran hanya dapat diunggah saat pesanan berstatus Menunggu Pembayaran.";
            return Redirect($"/orders/{id}");
        }

        var (ok, path, error) = await uploadService.SaveImageAsync(proofFile, "payments");
        if (!ok || path is null)
        {
            TempData["Error"] = error ?? "Gagal mengunggah bukti pembayaran.";
            return Redirect($"/orders/{id}");
        }

        var now = DateTime.UtcNow;
        var payment = order.Payment ?? new Payment { OrderId = order.Id, CreatedAt = now };
        if (order.Payment is null) db.Payments.Add(payment);

        uploadService.DeleteIfUploaded(payment.ProofImagePath);

        payment.ProofImagePath = path;
        payment.Status = PaymentStatuses.Submitted;
        payment.RejectionReason = null;
        payment.VerifiedByUserId = null;
        payment.VerifiedAt = null;
        payment.SubmittedAt = now;
        payment.UpdatedAt = now;

        var oldStatus = order.Status;
        order.Status = OrderStatuses.WaitingVerification;
        order.UpdatedAt = now;

        db.OrderStatusEvents.Add(new OrderStatusEvent
        {
            OrderId = order.Id,
            FromStatus = oldStatus,
            ToStatus = OrderStatuses.WaitingVerification,
            ChangedByUserId = userId,
            Note = "Customer mengunggah bukti pembayaran.",
            CreatedAt = now
        });

        await db.SaveChangesAsync();

        TempData["Success"] = "Bukti pembayaran berhasil diunggah. Menunggu verifikasi admin.";
        return Redirect($"/orders/{id}");
    }
}
