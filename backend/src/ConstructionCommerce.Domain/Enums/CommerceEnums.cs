namespace ConstructionCommerce.Domain.Enums;
public enum UserRole { Admin = 1, Customer = 2 }
public enum OrderStatus { Pending, Confirmed, Processing, Packed, Shipped, OutForDelivery, Delivered, Cancelled }
public enum PaymentMethod { CashOnDelivery, OnAccount }
public enum DiscountType { Percentage, Fixed }
public enum ReviewStatus { Pending, Approved, Rejected }
