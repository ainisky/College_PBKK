using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopEase.Models;

namespace ShopEase.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext db, IWebHostEnvironment env)
    {
        await db.Database.EnsureCreatedAsync();

        EnsurePlaceholderProductImages(env.WebRootPath);

        if (!await db.Settings.AnyAsync())
        {
            db.Settings.Add(new Setting
            {
                Id = 1,
                ShippingCost = 0m,
                PaymentInstructions = string.Empty,
                IsCheckoutReady = false,
                UpdatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync())
        {
            var hasher = new PasswordHasher<User>();

            var admin = new User
            {
                Name = "Admin ShopEase",
                Email = "admin@shopease.local",
                Role = UserRoles.Admin,
                IsActive = true
            };
            admin.PasswordHash = hasher.HashPassword(admin, "admin123");

            var op = new User
            {
                Name = "Operator Pengiriman",
                Email = "operator@shopease.local",
                Role = UserRoles.Operator,
                IsActive = true
            };
            op.PasswordHash = hasher.HashPassword(op, "operator123");

            var customer = new User
            {
                Name = "Budi Santoso",
                Email = "customer@shopease.local",
                Role = UserRoles.Customer,
                IsActive = true
            };
            customer.PasswordHash = hasher.HashPassword(customer, "customer123");

            db.Users.AddRange(admin, op, customer);
            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Name = "Elektronik", Slug = "elektronik", Description = "Perangkat elektronik dan aksesori modern untuk aktivitas harian.", IsActive = true },
                new() { Name = "Fashion", Slug = "fashion", Description = "Pakaian, tas, dan aksesoris kasual berkualitas tinggi.", IsActive = true },
                new() { Name = "Rumah Tangga", Slug = "rumah-tangga", Description = "Perlengkapan rumah tangga minimalis dan fungsional.", IsActive = true },
                new() { Name = "Olahraga", Slug = "olahraga", Description = "Perlengkapan kebugaran dan aktivitas luar ruang.", IsActive = true }
            };
            db.Categories.AddRange(categories);
            await db.SaveChangesAsync();

            var elektronik = categories[0].Id;
            var fashion = categories[1].Id;
            var rumah = categories[2].Id;
            var olahraga = categories[3].Id;

            var products = new List<Product>
            {
                new()
                {
                    CategoryId = elektronik,
                    Name = "Headphone Wireless Studio Pro",
                    Slug = "headphone-wireless-studio-pro",
                    Description = "Headphone nirkabel dengan peredam bising aktif, baterai hingga 40 jam, dan bantalan telinga ergonomis untuk kerja maupun musik.",
                    Price = 849000m,
                    Stock = 18,
                    ImagePath = "/images/products/headphone.svg",
                    PhotoCreditAuthor = "ShopEase Studio",
                    PhotoCreditSource = "ShopEase Local Vector Collection",
                    PhotoCreditLicense = "CC0 1.0 Universal",
                    IsFeatured = true,
                    IsActive = true
                },
                new()
                {
                    CategoryId = elektronik,
                    Name = "Keyboard Mekanikal Compact 75%",
                    Slug = "keyboard-mekanikal-compact-75",
                    Description = "Keyboard mekanikal tata letak 75% dengan switch taktil halus, keycaps PBT, dan konektivitas USB-C lepas pasang.",
                    Price = 695000m,
                    Stock = 12,
                    ImagePath = "/images/products/keyboard.svg",
                    PhotoCreditAuthor = "ShopEase Studio",
                    PhotoCreditSource = "ShopEase Local Vector Collection",
                    PhotoCreditLicense = "CC0 1.0 Universal",
                    IsFeatured = true,
                    IsActive = true
                },
                new()
                {
                    CategoryId = fashion,
                    Name = "Ransel Komuter Anti Air 22L",
                    Slug = "ransel-komuter-anti-air-22l",
                    Description = "Ransel harian berbahan kanvas tahan air dengan kompartemen laptop hingga 15,6 inci dan kantong botol samping.",
                    Price = 375000m,
                    Stock = 25,
                    ImagePath = "/images/products/backpack.svg",
                    PhotoCreditAuthor = "ShopEase Studio",
                    PhotoCreditSource = "ShopEase Local Vector Collection",
                    PhotoCreditLicense = "CC0 1.0 Universal",
                    IsFeatured = true,
                    IsActive = true
                },
                new()
                {
                    CategoryId = fashion,
                    Name = "Jaket Windbreaker Urban",
                    Slug = "jaket-windbreaker-urban",
                    Description = "Jaket ringan tahan angin dengan lapisan dalam breathable, cocok untuk perjalanan harian maupun akhir pekan.",
                    Price = 329000m,
                    Stock = 20,
                    ImagePath = "/images/products/jacket.svg",
                    PhotoCreditAuthor = "ShopEase Studio",
                    PhotoCreditSource = "ShopEase Local Vector Collection",
                    PhotoCreditLicense = "CC0 1.0 Universal",
                    IsFeatured = false,
                    IsActive = true
                },
                new()
                {
                    CategoryId = rumah,
                    Name = "Ketel Listrik Leher Angsa 0.8L",
                    Slug = "ketel-listrik-leher-angsa-08l",
                    Description = "Ketel listrik stainless steel dengan kontrol suhu presisi dan desain leher angsa ideal untuk seduh manual kopi atau teh.",
                    Price = 459000m,
                    Stock = 14,
                    ImagePath = "/images/products/kettle.svg",
                    PhotoCreditAuthor = "ShopEase Studio",
                    PhotoCreditSource = "ShopEase Local Vector Collection",
                    PhotoCreditLicense = "CC0 1.0 Universal",
                    IsFeatured = false,
                    IsActive = true
                },
                new()
                {
                    CategoryId = rumah,
                    Name = "Lampu Meja LED Minimalis",
                    Slug = "lampu-meja-led-minimalis",
                    Description = "Lampu meja LED dengan 3 mode temperatur warna, peredup sentuh, dan leher fleksibel ramah mata.",
                    Price = 215000m,
                    Stock = 30,
                    ImagePath = "/images/products/lamp.svg",
                    PhotoCreditAuthor = "ShopEase Studio",
                    PhotoCreditSource = "ShopEase Local Vector Collection",
                    PhotoCreditLicense = "CC0 1.0 Universal",
                    IsFeatured = false,
                    IsActive = true
                },
                new()
                {
                    CategoryId = olahraga,
                    Name = "Matras Yoga Anti Slip 6mm",
                    Slug = "matras-yoga-anti-slip-6mm",
                    Description = "Matras TPE ramah lingkungan dengan tekstur anti slip dua sisi dan tali pembawa praktis.",
                    Price = 189000m,
                    Stock = 22,
                    ImagePath = "/images/products/yogamat.svg",
                    PhotoCreditAuthor = "ShopEase Studio",
                    PhotoCreditSource = "ShopEase Local Vector Collection",
                    PhotoCreditLicense = "CC0 1.0 Universal",
                    IsFeatured = false,
                    IsActive = true
                },
                new()
                {
                    CategoryId = olahraga,
                    Name = "Tumbler Vacuum Insulated 750ml",
                    Slug = "tumbler-vacuum-insulated-750ml",
                    Description = "Botol minum stainless steel dinding ganda menjaga minuman dingin hingga 24 jam dan panas hingga 12 jam.",
                    Price = 165000m,
                    Stock = 35,
                    ImagePath = "/images/products/tumbler.svg",
                    PhotoCreditAuthor = "ShopEase Studio",
                    PhotoCreditSource = "ShopEase Local Vector Collection",
                    PhotoCreditLicense = "CC0 1.0 Universal",
                    IsFeatured = false,
                    IsActive = true
                }
            };

            db.Products.AddRange(products);
            await db.SaveChangesAsync();
        }
    }

    private static void EnsurePlaceholderProductImages(string webRootPath)
    {
        var dir = Path.Combine(webRootPath, "images", "products");
        Directory.CreateDirectory(dir);

        var items = new (string File, string Title, string Subtitle, string Bg1, string Bg2, string Icon)[]
        {
            ("headphone.svg", "Studio Pro", "Wireless Audio", "#1e3a8a", "#3b82f6", "🎧"),
            ("keyboard.svg", "Compact 75%", "Mechanical Keyboard", "#0f172a", "#475569", "⌨️"),
            ("backpack.svg", "Commuter 22L", "Water-Resistant Pack", "#065f46", "#10b981", "🎒"),
            ("jacket.svg", "Urban Shell", "Windbreaker Jacket", "#7c2d12", "#ea580c", "🧥"),
            ("kettle.svg", "Gooseneck 0.8L", "Precision Electric Kettle", "#3f3f46", "#71717a", "☕"),
            ("lamp.svg", "Desk LED", "Minimalist Lighting", "#78350f", "#d97706", "💡"),
            ("yogamat.svg", "Yoga Mat 6mm", "Anti-Slip TPE", "#4c1d95", "#8b5cf6", "🧘"),
            ("tumbler.svg", "Insulated 750ml", "Vacuum Tumbler", "#134e4a", "#14b8a6", "🥤")
        };

        foreach (var item in items)
        {
            var path = Path.Combine(dir, item.File);
            if (File.Exists(path)) continue;

            var svg = $@"<svg xmlns=""http://www.w3.org/2000/svg"" width=""800"" height=""600"" viewBox=""0 0 800 600"">
  <defs>
    <linearGradient id=""g"" x1=""0%"" y1=""0%"" x2=""100%"" y2=""100%"">
      <stop offset=""0%"" stop-color=""{item.Bg1}"" />
      <stop offset=""100%"" stop-color=""{item.Bg2}"" />
    </linearGradient>
  </defs>
  <rect width=""800"" height=""600"" fill=""url(#g)"" rx=""24"" />
  <circle cx=""650"" cy=""120"" r=""140"" fill=""rgba(255,255,255,0.08)"" />
  <circle cx=""150"" cy=""480"" r=""180"" fill=""rgba(255,255,255,0.06)"" />
  <text x=""400"" y=""270"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""110"" text-anchor=""middle"" fill=""#ffffff"">{item.Icon}</text>
  <text x=""400"" y=""375"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""42"" font-weight=""700"" text-anchor=""middle"" fill=""#ffffff"">{item.Title}</text>
  <text x=""400"" y=""425"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""24"" text-anchor=""middle"" fill=""rgba(255,255,255,0.85)"">{item.Subtitle}</text>
</svg>";
            File.WriteAllText(path, svg);
        }
    }
}
