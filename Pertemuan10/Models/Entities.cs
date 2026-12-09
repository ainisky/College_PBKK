using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopEase.Models;

public static class UserRoles
{
    public const string Customer = "customer";
    public const string Admin = "admin";
    public const string Operator = "operator";
}

public static class OrderStatuses
{
    public const string PendingPayment = "pending_payment";
    public const string WaitingVerification = "waiting_verification";
    public const string Processing = "processing";
    public const string Shipped = "shipped";
    public const string Completed = "completed";
    public const string Cancelled = "cancelled";

    public static readonly string[] OperatorVisible = [Processing, Shipped, Completed];
    public static readonly string[] Reportable = [Processing, Shipped, Completed];
    public static readonly string[] Cancellable = [PendingPayment, WaitingVerification];

    public static string Label(string status) => status switch
    {
        PendingPayment => "Menunggu Pembayaran",
        WaitingVerification => "Menunggu Verifikasi",
        Processing => "Diproses",
        Shipped => "Dikirim",
        Completed => "Selesai",
        Cancelled => "Dibatalkan",
        _ => status
    };

    public static string BadgeClass(string status) => status switch
    {
        PendingPayment => "bg-warning text-dark",
        WaitingVerification => "bg-info text-dark",
        Processing => "bg-primary",
        Shipped => "bg-secondary",
        Completed => "bg-success",
        Cancelled => "bg-danger",
        _ => "bg-light text-dark"
    };
}

public static class PaymentStatuses
{
    public const string Pending = "pending";
    public const string Submitted = "submitted";
    public const string Approved = "approved";
    public const string Rejected = "rejected";

    public static string Label(string status) => status switch
    {
        Pending => "Belum Diunggah",
        Submitted => "Menunggu Verifikasi",
        Approved => "Disetujui",
        Rejected => "Ditolak",
        _ => status
    };
}

[Table("users")]
public class User
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(180)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Role { get; set; } = UserRoles.Customer;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Cart? Cart { get; set; }
    public List<Address> Addresses { get; set; } = [];
    public List<Order> Orders { get; set; } = [];
}

[Table("categories")]
public class Category
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(140)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<Product> Products { get; set; } = [];
}

[Table("products")]
public class Product
{
    public int Id { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Required, MaxLength(180)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Slug { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int Stock { get; set; }

    [MaxLength(300)]
    public string? ImagePath { get; set; }

    [MaxLength(150)]
    public string? PhotoCreditAuthor { get; set; }

    [MaxLength(250)]
    public string? PhotoCreditSource { get; set; }

    [MaxLength(150)]
    public string? PhotoCreditLicense { get; set; }

    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

[Table("carts")]
public class Cart
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<CartItem> Items { get; set; } = [];
}

[Table("cart_items")]
public class CartItem
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public Cart? Cart { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPriceSnapshot { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

[Table("addresses")]
public class Address
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    [Required, MaxLength(80)]
    public string Label { get; set; } = "Rumah";

    [Required, MaxLength(120)]
    public string RecipientName { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required, MaxLength(400)]
    public string AddressLine { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Province { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

[Table("orders")]
public class Order
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string OrderNumber { get; set; } = string.Empty;

    public int UserId { get; set; }
    public User? User { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = OrderStatuses.PendingPayment;

    [Required, MaxLength(80)]
    public string ShippingLabel { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string ShippingRecipientName { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string ShippingPhone { get; set; } = string.Empty;

    [Required, MaxLength(400)]
    public string ShippingAddressLine { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string ShippingCity { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string ShippingProvince { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string ShippingPostalCode { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ShippingCost { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<OrderItem> Items { get; set; } = [];
    public Payment? Payment { get; set; }
    public Shipment? Shipment { get; set; }
    public List<OrderStatusEvent> StatusEvents { get; set; } = [];
}

[Table("order_items")]
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Required, MaxLength(180)]
    public string ProductNameSnapshot { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPriceSnapshot { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; set; }
}

[Table("payments")]
public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = PaymentStatuses.Pending;

    [MaxLength(300)]
    public string? ProofImagePath { get; set; }

    [MaxLength(500)]
    public string? RejectionReason { get; set; }

    public int? VerifiedByUserId { get; set; }
    public User? VerifiedByUser { get; set; }

    public DateTime? SubmittedAt { get; set; }
    public DateTime? VerifiedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

[Table("shipments")]
public class Shipment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    [MaxLength(80)]
    public string? Courier { get; set; }

    [MaxLength(120)]
    public string? TrackingNumber { get; set; }

    public DateTime? ShippedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public int? UpdatedByUserId { get; set; }
    public User? UpdatedByUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

[Table("order_status_events")]
public class OrderStatusEvent
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    [MaxLength(30)]
    public string? FromStatus { get; set; }

    [Required, MaxLength(30)]
    public string ToStatus { get; set; } = string.Empty;

    public int? ChangedByUserId { get; set; }
    public User? ChangedByUser { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

[Table("settings")]
public class Setting
{
    public int Id { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ShippingCost { get; set; } = 0m;

    public string PaymentInstructions { get; set; } = string.Empty;

    public bool IsCheckoutReady { get; set; } = false;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
