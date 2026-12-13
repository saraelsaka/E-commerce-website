namespace Voltix.Data.Entities;

public enum StockMovementReason
{
    Order,
    Restock,
    Cancellation,
    Adjustment
}

/// <summary>
/// Every change to a product's stock, in or out, with the reason. The admin's
/// "Add stock" action and every order write one of these.
/// </summary>
public class StockMovement
{
    public int StockMovementId { get; set; }
    public int ProductId { get; set; }

    /// <summary>Positive when stock comes in, negative when it leaves.</summary>
    public int Delta { get; set; }

    public StockMovementReason Reason { get; set; }
    public int? OrderId { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? CreatedByUserId { get; set; }

    public Product Product { get; set; } = null!;
    public Order? Order { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }
}
