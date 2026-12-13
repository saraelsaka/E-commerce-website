namespace Voltix.Data.Entities;

/// <summary>One row per status change, so the order detail page can show the path.</summary>
public class OrderStatusHistory
{
    public int OrderStatusHistoryId { get; set; }
    public int OrderId { get; set; }
    public int StatusId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Null when the customer did it (placing the order), set when the admin did.</summary>
    public int? ChangedByUserId { get; set; }

    public Order Order { get; set; } = null!;
    public OrderStatus Status { get; set; } = null!;
    public ApplicationUser? ChangedByUser { get; set; }
}
