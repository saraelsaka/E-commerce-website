namespace Voltix.Data.Entities;

/// <summary>
/// A label and a value, because the attributes differ by category: a laptop has
/// a processor, a monitor has a panel. Keyed on (ProductId, Label).
/// </summary>
public class ProductSpecification
{
    public int ProductId { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int SortOrder { get; set; } = 1;

    public Product Product { get; set; } = null!;
}
