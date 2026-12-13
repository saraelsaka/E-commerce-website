namespace Voltix.Data.Entities;

public class Order
{
    public int OrderId { get; set; }

    /// <summary>VTX-2481: the number the customer reads out.</summary>
    public string OrderNumber { get; set; } = string.Empty;

    public int UserId { get; set; }
    public int StatusId { get; set; }
    public int PaymentMethodId { get; set; }

    /// <summary>The InstaPay transfer reference, when that is how it was paid.</summary>
    public string? PaymentReference { get; set; }

    /// <summary>The Stripe PaymentIntent id, when the order was paid by card.</summary>
    public string? StripePaymentIntentId { get; set; }

    // the delivery address as it was when the order was placed
    public string RecipientName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int GovernorateId { get; set; }

    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }

    /// <summary>The discount code used on this order, when there was one.</summary>
    public int? PromoCodeId { get; set; }

    /// <summary>The money the code took off the subtotal.</summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>Calculated by the database: Subtotal + DeliveryFee - DiscountAmount.</summary>
    public decimal Total { get; private set; }

    public DateTime PlacedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
    public string? Notes { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public OrderStatus Status { get; set; } = null!;
    public PromoCode? PromoCode { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = null!;
    public Governorate Governorate { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
