using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Services;

namespace ShopEase.Controllers;

[Authorize]
public class AccountController(AppDbContext db) : Controller
{
    [HttpGet("/account")]
    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId()!.Value;
        var user = await db.Users.FindAsync(userId);
        if (user is null) return Redirect("/login");

        return View(new AccountViewModel { User = user });
    }

    [HttpPost("/account/change-password")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel passwordForm)
    {
        var userId = User.GetUserId()!.Value;
        var user = await db.Users.FindAsync(userId);
        if (user is null) return Redirect("/login");

        if (!ModelState.IsValid)
        {
            return View("Index", new AccountViewModel { User = user, PasswordForm = passwordForm });
        }

        var hasher = new PasswordHasher<User>();
        var verify = hasher.VerifyHashedPassword(user, user.PasswordHash, passwordForm.CurrentPassword);
        if (verify == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(nameof(passwordForm.CurrentPassword), "Password saat ini tidak sesuai.");
            return View("Index", new AccountViewModel { User = user, PasswordForm = passwordForm });
        }

        user.PasswordHash = hasher.HashPassword(user, passwordForm.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        TempData["Success"] = "Password berhasil diperbarui.";
        return Redirect("/account");
    }

    [Authorize(Policy = "CustomerOnly")]
    [HttpGet("/account/addresses")]
    public async Task<IActionResult> Addresses()
    {
        var userId = User.GetUserId()!.Value;
        var addresses = await db.Addresses
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsPrimary)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync();

        return View(addresses);
    }

    [Authorize(Policy = "CustomerOnly")]
    [HttpGet("/account/addresses/create")]
    public IActionResult CreateAddress() => View("AddressForm", new AddressFormViewModel());

    [Authorize(Policy = "CustomerOnly")]
    [HttpPost("/account/addresses/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAddress(AddressFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View("AddressForm", model);

        var userId = User.GetUserId()!.Value;
        var existing = await db.Addresses.Where(a => a.UserId == userId).ToListAsync();
        var makePrimary = model.IsPrimary || existing.Count == 0;

        if (makePrimary)
        {
            foreach (var a in existing) a.IsPrimary = false;
        }

        db.Addresses.Add(new Address
        {
            UserId = userId,
            Label = model.Label.Trim(),
            RecipientName = model.RecipientName.Trim(),
            Phone = model.Phone.Trim(),
            AddressLine = model.AddressLine.Trim(),
            City = model.City.Trim(),
            Province = model.Province.Trim(),
            PostalCode = model.PostalCode.Trim(),
            IsPrimary = makePrimary,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        TempData["Success"] = "Alamat berhasil ditambahkan.";
        return Redirect("/account/addresses");
    }

    [Authorize(Policy = "CustomerOnly")]
    [HttpGet("/account/addresses/{id:int}/edit")]
    public async Task<IActionResult> EditAddress(int id)
    {
        var userId = User.GetUserId()!.Value;
        var addr = await db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
        if (addr is null) return NotFound();

        return View("AddressForm", new AddressFormViewModel
        {
            Id = addr.Id,
            Label = addr.Label,
            RecipientName = addr.RecipientName,
            Phone = addr.Phone,
            AddressLine = addr.AddressLine,
            City = addr.City,
            Province = addr.Province,
            PostalCode = addr.PostalCode,
            IsPrimary = addr.IsPrimary
        });
    }

    [Authorize(Policy = "CustomerOnly")]
    [HttpPost("/account/addresses/{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAddress(int id, AddressFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Id = id;
            return View("AddressForm", model);
        }

        var userId = User.GetUserId()!.Value;
        var addr = await db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
        if (addr is null) return NotFound();

        if (model.IsPrimary && !addr.IsPrimary)
        {
            var others = await db.Addresses.Where(a => a.UserId == userId && a.Id != id).ToListAsync();
            foreach (var o in others) o.IsPrimary = false;
            addr.IsPrimary = true;
        }

        addr.Label = model.Label.Trim();
        addr.RecipientName = model.RecipientName.Trim();
        addr.Phone = model.Phone.Trim();
        addr.AddressLine = model.AddressLine.Trim();
        addr.City = model.City.Trim();
        addr.Province = model.Province.Trim();
        addr.PostalCode = model.PostalCode.Trim();
        addr.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        TempData["Success"] = "Alamat berhasil diperbarui.";
        return Redirect("/account/addresses");
    }

    [Authorize(Policy = "CustomerOnly")]
    [HttpPost("/account/addresses/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var userId = User.GetUserId()!.Value;
        var addr = await db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
        if (addr is null) return NotFound();

        var wasPrimary = addr.IsPrimary;
        db.Addresses.Remove(addr);
        await db.SaveChangesAsync();

        if (wasPrimary)
        {
            var next = await db.Addresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefaultAsync();
            if (next is not null)
            {
                next.IsPrimary = true;
                await db.SaveChangesAsync();
            }
        }

        TempData["Success"] = "Alamat berhasil dihapus.";
        return Redirect("/account/addresses");
    }

    [Authorize(Policy = "CustomerOnly")]
    [HttpPost("/account/addresses/{id:int}/set-primary")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPrimaryAddress(int id)
    {
        var userId = User.GetUserId()!.Value;
        var addresses = await db.Addresses.Where(a => a.UserId == userId).ToListAsync();
        var target = addresses.FirstOrDefault(a => a.Id == id);
        if (target is null) return NotFound();

        foreach (var a in addresses)
        {
            a.IsPrimary = a.Id == id;
            a.UpdatedAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        TempData["Success"] = $"Alamat \"{target.Label}\" ditetapkan sebagai alamat utama.";
        return Redirect("/account/addresses");
    }
}
