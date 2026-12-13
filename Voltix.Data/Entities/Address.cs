namespace Voltix.Data.Entities;

public class Address
{
    public int AddressId { get; set; }
    public int UserId { get; set; }

    /// <summary>"Home", "Work": the short label the address cards show.</summary>
    public string Label { get; set; } = string.Empty;

    public string RecipientName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int GovernorateId { get; set; }

    /// <summary>One default per customer, enforced by a filtered unique index.</summary>
    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public Governorate Governorate { get; set; } = null!;
}
