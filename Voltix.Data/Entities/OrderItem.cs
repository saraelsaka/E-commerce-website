namespace Voltix.Data.Entities;

public class OrderItem
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }

    /// <summary>The product name at the time of the order, kept as it was.</summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>The price charged, kept as it was.</summary>
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    /// <summary>Calculated by the database: UnitPrice * Quantity.</summary>
    public decimal LineTotal { get; private set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
