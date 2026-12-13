using Microsoft.AspNetCore.Identity;

namespace Voltix.Data.Entities;

/// <summary>
/// The shop's user. Everything ASP.NET Identity needs comes from the base class
/// (Id, UserName, Email, PhoneNumber, PasswordHash, SecurityStamp and so on).
/// The fields below are the shop's own, kept on the user entity so no parallel
/// profile table is needed.
/// </summary>
public class ApplicationUser : IdentityUser<int>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();

    public Cart? Cart { get; set; }
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    public ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
}
