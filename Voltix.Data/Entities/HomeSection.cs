namespace Voltix.Data.Entities;

/// <summary>New arrivals, Best sellers, Week's pick: shelves the shop curates.</summary>
public class HomeSection
{
    public int SectionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? LinkText { get; set; }
    public int SortOrder { get; set; } = 1;

    public ICollection<HomeSectionItem> Items { get; set; } = new List<HomeSectionItem>();
}
