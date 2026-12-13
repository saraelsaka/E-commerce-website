namespace Voltix.Data.Entities;

public class HomeSectionItem
{
    public int SectionId { get; set; }
    public int ProductId { get; set; }
    public int SortOrder { get; set; }

    public HomeSection HomeSection { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
