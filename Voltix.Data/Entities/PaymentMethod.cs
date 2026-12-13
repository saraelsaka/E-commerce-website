namespace Voltix.Data.Entities;

/// <summary>Cash on delivery, InstaPay, VISA (the card route through Stripe).</summary>
public class PaymentMethod
{
    public int PaymentMethodId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Note { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
