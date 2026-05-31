using ConstructionCommerce.Domain.Common;
using ConstructionCommerce.Domain.Enums;
namespace ConstructionCommerce.Domain.Entities;
public class ApplicationUser : AuditableEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public ICollection<UserRoleMap> Roles { get; set; } = new List<UserRoleMap>();
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
}
public class Role : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public ICollection<UserRoleMap> Users { get; set; } = new List<UserRoleMap>();
}
public class UserRoleMap
{
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = default!;
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = default!;
}
public class RefreshToken : AuditableEntity
{
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = default!;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool Revoked { get; set; }
}
public class Address : AuditableEntity
{
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = default!;
    public string Line1 { get; set; } = string.Empty;
    public string? Line2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = "India";
    public bool IsDefault { get; set; }
}
public class Category : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
public class Product : AuditableEntity
{
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = default!;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal GstRate { get; set; } = 18;
    public string Unit { get; set; } = string.Empty;
    public string SpecificationsJson { get; set; } = "{}";
    public bool IsFeatured { get; set; }
    public bool IsTopSelling { get; set; }
    public bool IsNewArrival { get; set; }
    public Inventory? Inventory { get; set; }
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
public class ProductImage : AuditableEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsPrimary { get; set; }
}
public class Inventory : AuditableEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public int QuantityAvailable { get; set; }
    public int ReorderLevel { get; set; }
}
public class Cart : AuditableEntity
{
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public string? GuestKey { get; set; }
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}
public class CartItem : AuditableEntity
{
    public Guid CartId { get; set; }
    public Cart Cart { get; set; } = default!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
public class Wishlist : AuditableEntity
{
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = default!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
}
public class Order : AuditableEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public Guid ShippingAddressId { get; set; }
    public Address ShippingAddress { get; set; } = default!;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public PaymentMethod PaymentMethod { get; set; }
    public decimal SubTotal { get; set; }
    public decimal GstAmount { get; set; }
    public decimal ShippingCharge { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
}
public class OrderItem : AuditableEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = default!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal GstRate { get; set; }
}
public class OrderStatusHistory : AuditableEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = default!;
    public OrderStatus Status { get; set; }
    public string? Note { get; set; }
}
public class Coupon : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public DiscountType DiscountType { get; set; }
    public decimal Value { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsActive { get; set; } = true;
}
public class Review : AuditableEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = default!;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
}
public class Notification : AuditableEntity
{
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
}
