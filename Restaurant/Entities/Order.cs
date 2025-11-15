using ECommerce.Enums;

namespace ECommerce.Entities;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public string? CheckOutSessionId { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public PaymentMethod PaymentMethod { get; set; }
    public ShippingAddress Address { get; set; } = default!;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public bool IsPaid => PaymentStatus == PaymentStatus.PaymentReceived;
    public bool IsCancellable => (PaymentMethod == PaymentMethod.Cash && (OrderStatus == OrderStatus.Pending || OrderStatus == OrderStatus.Processing))
        || (PaymentMethod == PaymentMethod.Online && OrderStatus == OrderStatus.Pending && (PaymentStatus == PaymentStatus.Pending || PaymentStatus == PaymentStatus.AwaitingPayment));
    public ApplicationUser User { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = [];
}
