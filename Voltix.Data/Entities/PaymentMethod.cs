namespace Voltix.Data.Entities;

/// <summary>How an order is paid. The shop takes cash on delivery only.</summary>
public class PaymentMethod
{
    public int PaymentMethodId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Note { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
