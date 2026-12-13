namespace Voltix.Data.Entities;

/// <summary>Pending, Paid, Shipped, Delivered, Cancelled.</summary>
public class OrderStatus
{
    public int StatusId { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Delivered and Cancelled are the ends of the line.</summary>
    public bool IsFinal { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<OrderStatusHistory> History { get; set; } = new List<OrderStatusHistory>();
}
