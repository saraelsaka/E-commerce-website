namespace Voltix.Data.Entities;

public class ProductImage
{
    public int ProductImageId { get; set; }
    public int ProductId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int SortOrder { get; set; } = 1;

    /// <summary>One main photo per product; the database enforces the "one".</summary>
    public bool IsPrimary { get; set; }

    public Product Product { get; set; } = null!;
}
