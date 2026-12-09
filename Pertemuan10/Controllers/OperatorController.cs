using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Services;

namespace ShopEase.Controllers;

[Authorize(Policy = "OperatorOnly")]
public class OperatorController(AppDbContext db) : Controller
{
    [HttpGet("/operator/orders")]
    public async Task<IActionResult> Orders(string? q, string? status)
    {
        var query = db.Orders
            .Include(o => o.User)
            .Include(o => o.Shipment)
            .Where(o => OrderStatuses.OperatorVisible.Contains(o.Status));

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(o =>
                o.OrderNumber.ToLower().Contains(term) ||
                (o.User != null && o.User.Name.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(status) && OrderStatuses.OperatorVisible.Contains(status))
        {
            query = query.Where(o => o.Status == status);
        }

        ViewBag.Query = q;
        ViewBag.Status = status;

        var orders = await query.OrderByDescending(o => o.UpdatedAt).ToListAsync();
        return View(orders);
    }

    [HttpGet("/operator/orders/{id:int}")]
    public async Task<IActionResult> OrderDetail(int id)
    {
        var order = await db.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .Include(o => o.Shipment).ThenInclude(s => s!.UpdatedByUser)
            .Include(o => o.StatusEvents.OrderByDescending(e => e.CreatedAt)).ThenInclude(e => e.ChangedByUser)
            .FirstOrDefaultAsync(o => o.Id == id && OrderStatuses.OperatorVisible.Contains(o.Status));

        if (order is null) return NotFound();
        return View(order);
    }

    [HttpPost("/operator/orders/{id:int}/ship")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ShipOrder(int id, string? courier, string? trackingNumber)
    {
        var order = await db.Orders
            .Include(o => o.Shipment)
            .FirstOrDefaultAsync(o => o.Id == id && OrderStatuses.OperatorVisible.Contains(o.Status));

        if (order is null) return NotFound();

        if (order.Status != OrderStatuses.Processing)
        {
            TempData["Error"] = "Pengiriman hanya dapat diinput saat pesanan berstatus Diproses.";
            return Redirect($"/operator/orders/{id}");
        }

        if (string.IsNullOrWhiteSpace(courier) || string.IsNullOrWhiteSpace(trackingNumber))
        {
            TempData["Error"] = "Kurir dan nomor resi wajib diisi.";
            return Redirect($"/operator/orders/{id}");
        }

        var opId = User.GetUserId()!.Value;
        var now = DateTime.UtcNow;

        var shipment = order.Shipment ?? new Shipment { OrderId = order.Id, CreatedAt = now };
        if (order.Shipment is null) db.Shipments.Add(shipment);

        shipment.Courier = courier.Trim();
        shipment.TrackingNumber = trackingNumber.Trim();
        shipment.ShippedAt = now;
        shipment.UpdatedByUserId = opId;
        shipment.UpdatedAt = now;

        order.Status = OrderStatuses.Shipped;
        order.UpdatedAt = now;

        db.OrderStatusEvents.Add(new OrderStatusEvent
        {
            OrderId = order.Id,
            FromStatus = OrderStatuses.Processing,
            ToStatus = OrderStatuses.Shipped,
            ChangedByUserId = opId,
            Note = $"Dikirim via {shipment.Courier} (Resi: {shipment.TrackingNumber}) oleh operator.",
            CreatedAt = now
        });

        await db.SaveChangesAsync();
        TempData["Success"] = "Pengiriman berhasil dicatat. Status pesanan berubah menjadi Dikirim.";
        return Redirect($"/operator/orders/{id}");
    }

    [HttpPost("/operator/orders/{id:int}/complete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteOrder(int id)
    {
        var order = await db.Orders
            .Include(o => o.Shipment)
            .FirstOrDefaultAsync(o => o.Id == id && OrderStatuses.OperatorVisible.Contains(o.Status));

        if (order is null) return NotFound();

        if (order.Status != OrderStatuses.Shipped)
        {
            TempData["Error"] = "Pesanan hanya dapat diselesaikan saat berstatus Dikirim.";
            return Redirect($"/operator/orders/{id}");
        }

        var opId = User.GetUserId()!.Value;
        var now = DateTime.UtcNow;

        if (order.Shipment is not null)
        {
            order.Shipment.CompletedAt = now;
            order.Shipment.UpdatedByUserId = opId;
            order.Shipment.UpdatedAt = now;
        }

        order.Status = OrderStatuses.Completed;
        order.UpdatedAt = now;

        db.OrderStatusEvents.Add(new OrderStatusEvent
        {
            OrderId = order.Id,
            FromStatus = OrderStatuses.Shipped,
            ToStatus = OrderStatuses.Completed,
            ChangedByUserId = opId,
            Note = "Pesanan ditandai selesai oleh operator.",
            CreatedAt = now
        });

        await db.SaveChangesAsync();
        TempData["Success"] = "Pesanan ditandai selesai.";
        return Redirect($"/operator/orders/{id}");
    }
}
