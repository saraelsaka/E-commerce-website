namespace Voltix.Data.Entities;

/// <summary>A saved product. No quantity: the heart is a yes or a no.</summary>
public class WishlistItem
{
    public int WishlistItemId { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
