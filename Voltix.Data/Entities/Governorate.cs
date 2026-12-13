namespace Voltix.Data.Entities;

public class Governorate
{
    public int GovernorateId { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
