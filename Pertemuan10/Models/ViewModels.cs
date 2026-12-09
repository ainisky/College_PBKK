using System.ComponentModel.DataAnnotations;

namespace ShopEase.Models;

public class HomeViewModel
{
    public List<Product> FeaturedProducts { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
    public List<Product> LatestProducts { get; set; } = [];
}

public class CatalogViewModel
{
    public List<Product> Products { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
    public string? Query { get; set; }
    public int? CategoryId { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Email wajib diisi."), EmailAddress(ErrorMessage = "Format email tidak valid.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Nama lengkap wajib diisi."), MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email wajib diisi."), EmailAddress(ErrorMessage = "Format email tidak valid."), MaxLength(180)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi."), MinLength(6, ErrorMessage = "Password minimal 6 karakter.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmasi password wajib diisi."), Compare(nameof(Password), ErrorMessage = "Konfirmasi password tidak cocok.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Password saat ini wajib diisi.")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password baru wajib diisi."), MinLength(6, ErrorMessage = "Password baru minimal 6 karakter.")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmasi password baru wajib diisi."), Compare(nameof(NewPassword), ErrorMessage = "Konfirmasi password tidak cocok.")]
    [DataType(DataType.Password)]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public class AccountViewModel
{
    public User User { get; set; } = null!;
    public ChangePasswordViewModel PasswordForm { get; set; } = new();
}

public class AddressFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Label alamat wajib diisi."), MaxLength(80)]
    public string Label { get; set; } = "Rumah";

    [Required(ErrorMessage = "Nama penerima wajib diisi."), MaxLength(120)]
    public string RecipientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nomor telepon wajib diisi."), MaxLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alamat lengkap wajib diisi."), MaxLength(400)]
    public string AddressLine { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kota wajib diisi."), MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Provinsi wajib diisi."), MaxLength(100)]
    public string Province { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kode pos wajib diisi."), MaxLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }
}

public class CartItemStatusViewModel
{
    public CartItem Item { get; set; } = null!;
    public bool IsUnavailable { get; set; }
    public bool ExceedsStock { get; set; }
    public bool PriceChanged { get; set; }
    public decimal LineSubtotal => Item.UnitPriceSnapshot * Item.Quantity;
    public decimal CurrentLineSubtotal => (Item.Product?.Price ?? Item.UnitPriceSnapshot) * Item.Quantity;
}

public class CartViewModel
{
    public List<CartItemStatusViewModel> Items { get; set; } = [];
    public bool HasPriceChanges => Items.Any(i => i.PriceChanged);
    public bool HasAvailabilityIssues => Items.Any(i => i.IsUnavailable || i.ExceedsStock);
    public decimal Subtotal => Items.Sum(i => i.LineSubtotal);
    public bool IsCheckoutReady { get; set; }
}

public class CheckoutViewModel
{
    public List<CartItemStatusViewModel> Items { get; set; } = [];
    public List<Address> Addresses { get; set; } = [];
    public int? SelectedAddressId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal Total => Subtotal + ShippingCost;
    public bool IsCheckoutReady { get; set; }
    public string PaymentInstructions { get; set; } = string.Empty;
}

public class AdminDashboardViewModel
{
    public int TotalProducts { get; set; }
    public int ActiveProducts { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalOrders { get; set; }
    public int WaitingVerificationCount { get; set; }
    public decimal TotalSales { get; set; }
    public bool IsCheckoutReady { get; set; }
    public List<Order> PaymentsToVerify { get; set; } = [];
    public List<Order> RecentOrders { get; set; } = [];
}

public class AdminReportViewModel
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalSales { get; set; }
    public decimal TotalSubtotal { get; set; }
    public decimal TotalShipping { get; set; }
    public List<Order> Orders { get; set; } = [];
}

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori wajib dipilih.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Nama produk wajib diisi."), MaxLength(180)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    public string Description { get; set; } = string.Empty;

    [Range(0, 999999999, ErrorMessage = "Harga tidak valid.")]
    public decimal Price { get; set; }

    [Range(0, 999999, ErrorMessage = "Stok tidak valid.")]
    public int Stock { get; set; }

    public string? ExistingImagePath { get; set; }
    public IFormFile? ImageFile { get; set; }

    [MaxLength(150)]
    public string? PhotoCreditAuthor { get; set; }

    [MaxLength(250)]
    public string? PhotoCreditSource { get; set; }

    [MaxLength(150)]
    public string? PhotoCreditLicense { get; set; }

    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nama kategori wajib diisi."), MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public class StoreSettingsViewModel
{
    [Range(0, 999999999, ErrorMessage = "Ongkir harus 0 atau lebih.")]
    public decimal ShippingCost { get; set; }

    public string PaymentInstructions { get; set; } = string.Empty;

    public bool IsCheckoutReady { get; set; }
}
