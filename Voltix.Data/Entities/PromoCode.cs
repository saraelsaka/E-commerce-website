namespace Voltix.Data.Entities;

/// <summary>
/// A discount code the customer types at checkout. PercentOff is the share taken
/// off the subtotal, so 10 means ten percent. The admin adds and turns these on
/// and off from the dashboard.
/// </summary>
public class PromoCode
{
    public int PromoCodeId { get; set; }

    /// <summary>WELCOME10: what the customer types, always saved in capitals.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>1 to 90.</summary>
    public int PercentOff { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>Null means the code never expires.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>How many orders used it so far.</summary>
    public int UsedCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
